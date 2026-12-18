using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 진행 데이터 저장소와 서버에서 받은 업그레이드 기획 값을 씬이 바뀌어도 들고 있으며, 불러오기 재시도와 자동 저장 시점을 맡는 싱글톤 클래스.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    [Header("저장")]
    [Tooltip("마지막 변경 후 이만큼(초) 지나면 저장한다.")]
    [SerializeField] private float _debounceSeconds = 3f;

    [Tooltip("저장하지 않은 첫 변경 후 이만큼(초) 지나면, 계속 바뀌고 있어도 저장한다.")]
    [SerializeField] private float _maxWaitSeconds = 3f;

    [Tooltip("저장에 실패하면 이만큼(초) 뒤에 다시 저장한다.")]
    [SerializeField] private float _saveRetryDelaySeconds = 3f;

    [Header("불러오기")]
    [Tooltip("불러오기에 실패했을 때 다시 해 보기 전에 기다릴 시간(초). 칸 수가 재시도 횟수다.")]
    [SerializeField] private float[] _loadRetryDelaySeconds = { 1f, 2f, 4f };

    private ServerPlayerDataRepository _repository;
    private PlayerDataSaveScheduler _saveScheduler;

    // 진행 데이터와 업그레이드 기획 값을 모두 불러왔는지. 불러오기 전에는 두 저장소가 null이다.
    public bool IsLoaded => _repository != null && UpgradeSpecs != null;

    // 서버(Supabase upgrade_specs)에서 받은 업그레이드 기획 값. 불러오기 전에는 null이다.
    public IReadOnlyList<UpgradeSpec> UpgradeSpecs { get; private set; }

    public ICurrencyRepository CurrencyRepository => _repository;

    public IUpgradeRepository UpgradeRepository => _repository;

    // 불러오기 재시도 횟수.
    public int MaxLoadRetryCount => _loadRetryDelaySeconds.Length;

    protected override void OnAwake()
    {
        // 진행 데이터는 LoginScene에서 받고 GameScene에서 쓰므로 씬이 바뀌어도 남긴다.
        DontDestroyOnLoad(gameObject);
    }

    // 서버에서 업그레이드 기획 값과 진행 데이터를 차례로 받는다. 서버에 닿지 못하면 정한 시간만큼 기다리며 다시 해 본다.
    // onRetry(몇 번째 재시도, 최대 재시도 횟수, 기다릴 초)는 다시 해 보기 전에 불린다. 끝내 받지 못하면 false를 돌려준다.
    public async UniTask<bool> TryLoadAsync(Action<int, int, float> onRetry)
    {
        // 로그인하지 않았으면 누구의 진행 데이터인지 알 수 없다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인하지 않아 진행 데이터를 불러올 수 없습니다.");
            return false;
        }

        CancellationToken cancellationToken = destroyCancellationToken;
        ServerUpgradeSpecSource specSource = new ServerUpgradeSpecSource();
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(account.AccessToken);

        for (int retry = 0; ; retry++)
        {
            // 1. 업그레이드 기획 값을 받는다. 앞 시도에서 받았으면 다시 받지 않는다.
            PlayerDataLoadStatus status = specSource.Specs != null
                ? PlayerDataLoadStatus.Success
                : await specSource.LoadAsync(cancellationToken);

            // 2. 진행 데이터를 받는다. 둘 다 받았으면 바꿔 끼우고 끝낸다.
            if (status == PlayerDataLoadStatus.Success)
            {
                status = await repository.LoadAsync(cancellationToken);
            }

            if (status == PlayerDataLoadStatus.Success)
            {
                UpgradeSpecs = specSource.Specs;
                UseRepository(repository);
                return true;
            }

            // 다시 해도 같은 실패이거나 재시도를 다 했으면 실패로 끝낸다.
            if (status != PlayerDataLoadStatus.RetryableFailure || retry >= _loadRetryDelaySeconds.Length)
            {
                return false;
            }

            // 재시도할 때마다 정한 시간만큼 기다린다. 게임 시간이 멈춰도 실제 시간으로 기다린다.
            float delay = _loadRetryDelaySeconds[retry];
            onRetry?.Invoke(retry + 1, _loadRetryDelaySeconds.Length, delay);
            await UniTask.Delay(TimeSpan.FromSeconds(delay), ignoreTimeScale: true, cancellationToken: cancellationToken);
        }
    }

    private void UseRepository(ServerPlayerDataRepository repository)
    {
        // 앞 저장소의 구독을 끊고 새 저장소로 바꾼다. 저장 시점도 새로 센다.
        if (_repository != null)
        {
            _repository.OnChanged -= OnDataChanged;
        }

        _repository = repository;
        _repository.OnChanged += OnDataChanged;
        _saveScheduler = new PlayerDataSaveScheduler(_debounceSeconds, _maxWaitSeconds, _saveRetryDelaySeconds);
    }

    private void OnDataChanged(bool isImportant)
    {
        // 바뀐 시각을 적고, 중요한 변경이면 이번 프레임에 바로 저장한다.
        _saveScheduler.MarkChanged(Time.realtimeSinceStartup, isImportant);
        if (isImportant)
        {
            TrySave();
        }
    }

    private void Update()
    {
        // 매 프레임 저장할 때가 됐는지 본다.
        TrySave();
    }

    private void TrySave()
    {
        if (_repository != null && _saveScheduler.ShouldSave(Time.realtimeSinceStartup))
        {
            SaveAsync(destroyCancellationToken).Forget();
        }
    }

    private async UniTaskVoid SaveAsync(CancellationToken cancellationToken)
    {
        // 보내는 동안 바뀐 값은 다음 저장에 실린다.
        _saveScheduler.BeginSave();
        bool isSuccess = await _repository.SaveAsync(cancellationToken);
        _saveScheduler.EndSave(isSuccess, Time.realtimeSinceStartup);
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 모바일에서 앱이 뒤로 가면 꺼질 수 있으므로 남은 변경을 바로 보낸다.
        if (isPaused)
        {
            SaveRemainingChanges();
        }
    }

    private void OnApplicationQuit()
    {
        // 게임을 끄기 전에 남은 변경을 보낸다. 답을 다 받기 전에 꺼질 수 있다.
        SaveRemainingChanges();
    }

    private void SaveRemainingChanges()
    {
        // 바뀐 값이 있고 보내는 중이 아니면, 오브젝트가 사라져도 멈추지 않게 보낸다.
        if (_repository != null && _saveScheduler.IsDirty && !_saveScheduler.IsSaving)
        {
            SaveAsync(CancellationToken.None).Forget();
        }
    }
}

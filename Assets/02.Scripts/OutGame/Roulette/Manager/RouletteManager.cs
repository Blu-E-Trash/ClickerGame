using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 룰렛 횟수를 들고, 돌릴 때 칸을 정해 기록하며, 바뀔 때마다 알리는 싱글톤 클래스.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteTableSO _table;

    private Roulette _roulette;

    private IRouletteRepository _repository;

    // 오늘 날짜를 알려 주는 곳. 날짜는 여기서만 읽는다.
    private IDateProvider _dateProvider;

    // 굴린 값(0 이상 1 미만)을 만드는 곳.
    private System.Random _random;

    // 마지막으로 알린 남은 횟수. 앱 복귀 때 달라졌는지 비교한다.
    private int _lastRemainingCount;

    // 횟수가 바뀌거나 날짜가 바뀌어 남은 횟수가 달라질 때 한 번 호출되는 이벤트.
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    public IReadOnlyRoulette Current => _roulette;

    // 아래 값은 읽을 때마다 오늘 날짜로 계산한다.
    public int RemainingCount => _roulette.GetRemainingCount(_dateProvider.Today);

    public bool CanSpin => _roulette.CanSpin(_dateProvider.Today);

    protected override void OnAwake()
    {
        // 룰렛 표가 틀렸으면 틀린 점을 모두 적어 시작할 때 알린다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(_table);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException("룰렛 표가 잘못되었습니다.\n" + string.Join("\n", errors));
        }

        // 날짜와 무작위 값을 만들 곳을 준비한다.
        _dateProvider = new DeviceDateProvider();
        _random = new System.Random();

        // 로그인한 계정이 없으면(GameScene을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 다른 컴포넌트가 읽을 수 있게 처음 상태로 둔다. 저장소가 없어 저장하지 않는다.
            _roulette = new Roulette();
            _lastRemainingCount = RemainingCount;
            return;
        }

        // 로그인한 계정의 이메일로 저장소를 만들고 상태를 불러온다.
        _repository = new PlayerPrefsRouletteRepository(account.Email);
        _roulette = _repository.Load();
        _lastRemainingCount = RemainingCount;
    }

    public Currency GetReward(int slot)
    {
        // 룰렛 표에서 그 칸의 보상을 읽는다.
        return _table.GetReward(slot);
    }

    public bool TrySpin(out int slot)
    {
        // 남은 횟수가 없으면 칸을 정하지 않는다.
        slot = -1;
        DateTime today = _dateProvider.Today;
        if (!_roulette.CanSpin(today))
        {
            return false;
        }

        // 굴린 값으로 칸을 정하고 한 번 쓴 것으로 기록한다.
        slot = _table.PickSlot(_random.NextDouble());
        _roulette.TrySpin(today);

        // 저장하고 바뀐 상태를 한 번 알린다.
        _repository?.Save(_roulette);
        NotifyChanged();
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱이 앞으로 돌아왔을 때만 본다. 아직 불러오기 전이면 볼 것이 없다.
        if (!hasFocus || _roulette == null)
        {
            return;
        }

        // 날짜가 바뀌어 남은 횟수가 달라졌으면 한 번 알린다.
        if (RemainingCount != _lastRemainingCount)
        {
            NotifyChanged();
        }
    }

    private void NotifyChanged()
    {
        // 지금 남은 횟수를 기억하고 구독자에게 알린다.
        _lastRemainingCount = RemainingCount;
        OnRouletteChanged?.Invoke(_roulette);
    }
}

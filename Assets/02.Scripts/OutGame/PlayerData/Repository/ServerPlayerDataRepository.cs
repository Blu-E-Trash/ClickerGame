using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 진행 데이터를 서버의 /player에서 한 번에 받아 들고, 재화와 업그레이드 저장소 역할을 함께 하는 클래스.
// 값을 읽고 쓰는 것은 메모리에서 바로 하고, 서버에 보내는 시점은 PlayerDataManager가 정한다.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private const string PlayerPath = "/player";

    // 로그인한 계정의 토큰. 서버는 이 토큰으로 계정을 찾아 그 계정의 데이터만 읽고 쓴다.
    private readonly string _accessToken;

    private PlayerData _data = new PlayerData();

    // 값이 바뀔 때마다 호출된다. 인자가 true면 바로 저장해야 하는 중요한 변경(젬, 업그레이드)이다.
    public event Action<bool> OnChanged;

    public ServerPlayerDataRepository(string accessToken)
    {
        // 토큰이 없으면 서버가 누구의 데이터인지 알 수 없다.
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new ArgumentException("로그인 토큰이 없습니다.", nameof(accessToken));
        }

        _accessToken = accessToken;
    }

    // 서버에 저장한 진행 데이터를 받아 메모리에 담는다.
    public async UniTask<PlayerDataLoadStatus> LoadAsync(CancellationToken cancellationToken)
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync(PlayerPath, cancellationToken, _accessToken);

        // 실패했으면 다시 해 볼 수 있는 실패인지 함께 돌려준다.
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
            return response.IsRetryable ? PlayerDataLoadStatus.RetryableFailure : PlayerDataLoadStatus.Failure;
        }

        // 받은 JSON을 읽는다. 모르는 재화 이름 같은 잘못된 데이터면 실패한다.
        // 빈 데이터로 시작하면 다음 저장 때 서버의 진행 데이터를 덮어쓰므로 게임을 시작하지 않는다.
        try
        {
            PlayerData data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? new PlayerData();
            data.currencies ??= new Dictionary<CurrencyType, double>();
            data.upgrades ??= new Dictionary<UpgradeType, int>();
            _data = data;
            return PlayerDataLoadStatus.Success;
        }
        catch (JsonException exception)
        {
            Debug.LogWarning($"진행 데이터를 읽지 못했습니다: {exception.Message}");
            return PlayerDataLoadStatus.Failure;
        }
    }

    // 메모리의 진행 데이터 전체를 서버에 보낸다. 저장했으면 true를 돌려준다.
    public async UniTask<bool> SaveAsync(CancellationToken cancellationToken)
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync(PlayerPath, json, cancellationToken, _accessToken);
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
        }

        return response.IsSuccess;
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없거나 재화로 만들 수 없는 값(음수·NaN·무한대)이면 0부터 시작한다.
        double amount = _data.currencies.GetValueOrDefault(type);
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            amount = 0;
        }

        return new Currency(type, amount);
    }

    public void Save(Currency currency)
    {
        // 같은 값이면 바뀐 것이 없으므로 알리지 않는다.
        if (_data.currencies.TryGetValue(currency.Type, out double saved) && saved == currency.Amount)
        {
            return;
        }

        // 메모리에 쓰고, 젬 같은 하드 재화면 바로 저장하라고 알린다.
        _data.currencies[currency.Type] = currency.Amount;
        OnChanged?.Invoke(currency.Type == CurrencyType.Gem);
    }

    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 같은 레벨이면 바뀐 것이 없으므로 알리지 않는다.
        if (_data.upgrades.TryGetValue(type, out int saved) && saved == level)
        {
            return;
        }

        // 메모리에 쓰고, 산 업그레이드는 잃으면 안 되므로 바로 저장하라고 알린다.
        _data.upgrades[type] = level;
        OnChanged?.Invoke(true);
    }
}

using System;

// 골드와 젬 잔액을 들고 더하기와 빼기를 맡는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private double _gold;
    private double _gem;

    // 골드가 바뀔 때마다 한 번 호출되는 이벤트.
    public event Action OnGoldChanged;

    // 젬이 바뀔 때마다 한 번 호출되는 이벤트.
    public event Action OnGemChanged;

    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다.
        _gold += amount;

        // 골드가 바뀌었음을 구독자에게 알린다.
        OnGoldChanged?.Invoke();
    }

    public bool TrySpendGold(double amount)
    {
        // 0 이하면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        if (_gold < amount)
        {
            return false;
        }

        // 골드를 뺀다.
        _gold -= amount;

        // 골드가 바뀌었음을 구독자에게 알린다.
        OnGoldChanged?.Invoke();

        return true;
    }

    public void AddGem(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 젬을 더한다.
        _gem += amount;

        // 젬이 바뀌었음을 구독자에게 알린다.
        OnGemChanged?.Invoke();
    }

    public bool TrySpendGem(double amount)
    {
        // 0 이하면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        if (_gem < amount)
        {
            return false;
        }

        // 젬을 뺀다.
        _gem -= amount;

        // 젬이 바뀌었음을 구독자에게 알린다.
        OnGemChanged?.Invoke();

        return true;
    }
}

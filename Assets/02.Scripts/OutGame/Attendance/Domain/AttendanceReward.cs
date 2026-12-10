// 출석 보상 한 줄(몇 일차에 어떤 재화를 얼마나 주는지). 서버가 준 표에서 읽어 만든다.
public class AttendanceReward
{
    public AttendanceReward(int day, CurrencyType type, double amount)
    {
        // 받은 값을 그대로 기억한다. 검사는 AttendanceRewardTable.Validate가 한다.
        Day = day;
        Type = type;
        Amount = amount;
    }

    public int Day { get; }

    public CurrencyType Type { get; }

    public double Amount { get; }
}

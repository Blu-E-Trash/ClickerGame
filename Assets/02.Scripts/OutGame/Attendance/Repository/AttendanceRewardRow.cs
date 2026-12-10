// 출석 보상 CSV의 한 줄(day,type,amount)을 그대로 담는 그릇. CsvHelper가 채운다.
public class AttendanceRewardRow
{
    public int Day { get; set; }

    public CurrencyType Type { get; set; }

    public double Amount { get; set; }
}

using CsvHelper.Configuration;

// 출석 보상 CSV의 머리글(day, type, amount)을 AttendanceRewardRow의 속성에 잇는 CsvHelper 매핑.
public sealed class AttendanceRewardRowMap : ClassMap<AttendanceRewardRow>
{
    public AttendanceRewardRowMap()
    {
        // 머리글 이름으로 열을 찾는다. 열 순서가 바뀌어도 읽힌다.
        Map(row => row.Day).Name("day");
        Map(row => row.Type).Name("type");
        Map(row => row.Amount).Name("amount");
    }
}

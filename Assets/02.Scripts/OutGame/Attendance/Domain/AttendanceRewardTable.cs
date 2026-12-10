using System;
using System.Collections.Generic;

// 7일 출석 보상 표. 일차로 보상을 찾고, 표가 규칙에 맞는지 검사한다.
public class AttendanceRewardTable
{
    // 일차 순서로 정렬해 둔 보상 목록.
    private readonly List<AttendanceReward> _rewards;

    public AttendanceRewardTable(IEnumerable<AttendanceReward> rewards)
    {
        // 받은 보상을 일차 순서로 정렬해 보관한다. 서버 표의 줄 순서와 상관없게 한다.
        _rewards = new List<AttendanceReward>(rewards ?? throw new ArgumentNullException(nameof(rewards)));
        _rewards.Sort((left, right) => left.Day.CompareTo(right.Day));
    }

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public Currency GetReward(int day)
    {
        // 일차가 1부터 한 바퀴의 칸 수(7)까지가 아니면 알린다.
        if (day < 1 || day > Attendance.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DayCount}이어야 합니다.");
        }

        // 그 일차의 보상을 찾아 재화 값으로 바꾼다.
        foreach (AttendanceReward reward in _rewards)
        {
            if (reward.Day == day)
            {
                return new Currency(reward.Type, reward.Amount);
            }
        }

        // 표에 그 일차가 없다.
        throw new ArgumentOutOfRangeException(nameof(day), day, $"보상 표에 {day}일차가 없습니다.");
    }

    public static IReadOnlyList<string> Validate(AttendanceRewardTable table)
    {
        // 틀린 점을 모아 둘 목록을 만든다.
        List<string> errors = new List<string>();

        // 표가 없으면 더 볼 것이 없다.
        if (table == null)
        {
            errors.Add("출석 보상 표가 없습니다.");
            return errors;
        }

        // 항목 수가 한 바퀴의 칸 수(7)가 아니면 알린다.
        List<AttendanceReward> rewards = table._rewards;
        if (rewards.Count != Attendance.DayCount)
        {
            errors.Add($"항목 수가 {Attendance.DayCount}이어야 합니다(현재 {rewards.Count}개).");
        }

        // 항목마다 일차, 수량, 종류를 검사하며 나온 일차를 센다.
        int[] dayCounts = new int[Attendance.DayCount + 1];
        foreach (AttendanceReward reward in rewards)
        {
            AddRewardErrors(errors, reward, dayCounts);
        }

        // 1~7일차가 정확히 한 번씩 있어야 한다.
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            if (dayCounts[day] == 0)
            {
                errors.Add($"{day}일차 보상이 없습니다.");
            }
            else if (dayCounts[day] > 1)
            {
                errors.Add($"{day}일차 보상이 {dayCounts[day]}번 있습니다.");
            }
        }

        // 모은 목록을 돌려준다. 비어 있으면 통과다.
        return errors;
    }

    private static void AddRewardErrors(List<string> errors, AttendanceReward reward, int[] dayCounts)
    {
        // 일차가 1~7 밖이면 알리고, 안이면 센다.
        if (reward.Day < 1 || reward.Day > Attendance.DayCount)
        {
            errors.Add($"{reward.Day}일차: 일차는 1~{Attendance.DayCount}이어야 합니다.");
        }
        else
        {
            dayCounts[reward.Day]++;
        }

        // 수량은 0보다 큰 유한한 수여야 한다. NaN은 비교가 모두 거짓이라 여기서 걸린다.
        if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
        {
            errors.Add($"{reward.Day}일차: 수량은 0보다 큰 유한한 수여야 합니다(현재 {reward.Amount}).");
        }

        // 종류는 골드나 젬이어야 한다.
        if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
        {
            errors.Add($"{reward.Day}일차: 보상 종류는 골드나 젬이어야 합니다(현재 {reward.Type}).");
        }
    }
}

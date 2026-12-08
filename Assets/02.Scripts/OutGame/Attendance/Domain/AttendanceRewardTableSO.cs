using System;
using System.Collections.Generic;
using UnityEngine;

// 7칸 출석 보상 목록을 들고 있는 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public Currency GetReward(int day)
    {
        // 일차가 1부터 한 바퀴의 칸 수(7)까지가 아니거나 표에 그 칸이 없으면 알린다.
        if (day < 1 || day > Attendance.DayCount || day > _rewards.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DayCount}이어야 하고 표에 있어야 합니다(표 항목 {_rewards.Count}개).");
        }

        // 그 일차의 보상 줄을 재화 값으로 바꾼다.
        AttendanceReward reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }

    public static IReadOnlyList<string> Validate(AttendanceRewardTableSO table)
    {
        // 틀린 점을 모아 둘 목록을 만든다.
        List<string> errors = new List<string>();

        // 표가 연결되지 않았으면 더 볼 것이 없다.
        if (table == null)
        {
            errors.Add("출석 보상 표(AttendanceRewardTableSO)가 연결되지 않았습니다.");
            return errors;
        }

        // 항목 수가 한 바퀴의 칸 수(7)가 아니면 알린다.
        List<AttendanceReward> rewards = table._rewards;
        if (rewards.Count != Attendance.DayCount)
        {
            errors.Add($"항목 수가 {Attendance.DayCount}이어야 합니다(현재 {rewards.Count}개).");
        }

        // 칸마다 수량과 종류를 검사한다.
        for (int i = 0; i < rewards.Count; i++)
        {
            AddRewardErrors(errors, i + 1, rewards[i]);
        }

        // 모은 목록을 돌려준다. 비어 있으면 통과다.
        return errors;
    }

    private static void AddRewardErrors(List<string> errors, int day, AttendanceReward reward)
    {
        // 수량은 0보다 큰 유한한 수여야 한다. NaN은 비교가 모두 거짓이라 여기서 걸린다.
        if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
        {
            errors.Add($"{day}일차: 수량은 0보다 큰 유한한 수여야 합니다(현재 {reward.Amount}).");
        }

        // 종류는 골드나 젬이어야 한다.
        if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
        {
            errors.Add($"{day}일차: 보상 종류는 골드나 젬이어야 합니다(현재 {reward.Type}).");
        }
    }
}

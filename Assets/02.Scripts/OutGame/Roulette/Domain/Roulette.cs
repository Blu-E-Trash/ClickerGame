using System;

// 하루 돌리기 횟수(쓴 횟수, 마지막으로 돌린 날짜)와 그 규칙을 가진 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Roulette : IReadOnlyRoulette
{
    // 하루에 돌릴 수 있는 횟수.
    public const int DailySpinCount = 3;

    public int UsedCount { get; private set; }

    public DateTime? LastSpinDate { get; private set; }

    public Roulette(int usedCount = 0, DateTime? lastSpinDate = null)
    {
        // 쓴 횟수는 0부터 하루 횟수(3)까지여야 한다.
        if (usedCount < 0 || usedCount > DailySpinCount)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, $"쓴 횟수는 0부터 {DailySpinCount}까지여야 합니다.");
        }

        // 쓴 횟수와 마지막으로 돌린 날짜(시각은 버린다)를 기억한다.
        UsedCount = usedCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    public int GetRemainingCount(DateTime today)
    {
        // 오늘 돌린 적이 있으면 오늘 쓴 만큼 빼고, 아니면 날짜가 바뀌어 다시 하루 횟수다.
        return LastSpinDate == today.Date ? DailySpinCount - UsedCount : DailySpinCount;
    }

    public bool CanSpin(DateTime today)
    {
        // 남은 횟수가 있으면 돌릴 수 있다.
        return GetRemainingCount(today) > 0;
    }

    public bool TrySpin(DateTime today)
    {
        // 남은 횟수가 없으면 거부하고 상태를 그대로 둔다.
        if (!CanSpin(today))
        {
            return false;
        }

        // 오늘 처음 돌리면 0번부터 세고, 한 번을 쓴 것으로 기록한다.
        int usedToday = LastSpinDate == today.Date ? UsedCount : 0;
        UsedCount = usedToday + 1;
        LastSpinDate = today.Date;
        return true;
    }
}

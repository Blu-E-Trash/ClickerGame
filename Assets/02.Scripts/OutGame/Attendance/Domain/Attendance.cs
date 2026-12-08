using System;

// 연속 출석 상태(받은 칸 수, 마지막 수령 날짜)와 읽기 규칙을 가진 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수.
    public const int DayCount = 7;

    public int ClaimedCount { get; private set; }

    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)
    {
        // 받은 칸 수는 0부터 한 바퀴의 칸 수(7)까지여야 한다.
        if (claimedCount < 0 || claimedCount > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {DayCount}까지여야 합니다.");
        }

        // 받은 칸 수와 마지막 수령 날짜(시각은 버린다)를 기억한다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 마지막 수령 날짜가 오늘이 아니면 받을 수 있다. 날짜가 없거나 과거·미래여도 받을 수 있다.
        return LastClaimDate != today.Date;
    }

    public int? GetClaimableDay(DateTime today)
    {
        // 오늘 이미 받았으면 받을 칸이 없다.
        if (!CanClaim(today))
        {
            return null;
        }

        // 이어지는 진행 다음 칸이 오늘 받을 칸이다.
        return GetContinuedCount(today) + 1;
    }

    public int GetCheckedCount(DateTime today)
    {
        // 오늘 받았으면 받은 칸 수가 그대로 체크로 보인다(7일차를 받은 날은 7).
        if (!CanClaim(today))
        {
            return ClaimedCount;
        }

        // 아직 안 받았으면 이어지는 진행만큼 체크로 보인다.
        return GetContinuedCount(today);
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 이미 받았으면 거부하고 상태를 그대로 둔다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 이어지는 진행 다음 칸을 받은 것으로 기록한다. 끊겼거나 새 바퀴면 1칸이 된다.
        ClaimedCount = GetContinuedCount(today) + 1;
        LastClaimDate = today.Date;
        return true;
    }

    // 오늘 아직 받지 않았을 때 이어지는 칸 수. 어제 받았고 한 바퀴가 끝나지 않았을 때만 이어진다.
    private int GetContinuedCount(DateTime today)
    {
        // 어제 받지 않았으면(날짜 없음, 이틀 이상 전, 미래) 연속 출석이 끊겼다.
        bool isContinued = LastClaimDate == today.Date.AddDays(-1);
        if (!isContinued)
        {
            return 0;
        }

        // 어제 7일차를 받았으면 새 바퀴라 0이다.
        return ClaimedCount == DayCount ? 0 : ClaimedCount;
    }
}

using System;

// 출석을 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyAttendance
{
    // 현재 바퀴에서 받은 칸 수(0~7).
    int ClaimedCount { get; }

    // 마지막 수령 날짜(시각 없음). 한 번도 받지 않았으면 null이다.
    DateTime? LastClaimDate { get; }

    bool CanClaim(DateTime today);

    // 오늘 받을 칸(1~7). 오늘 이미 받았으면 null이다.
    int? GetClaimableDay(DateTime today);

    // 체크로 보일 칸 수(0~7).
    int GetCheckedCount(DateTime today);
}

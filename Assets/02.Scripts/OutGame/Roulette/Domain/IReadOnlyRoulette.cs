using System;

// 룰렛 횟수 상태를 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyRoulette
{
    // 마지막으로 돌린 날에 쓴 횟수(0~3).
    int UsedCount { get; }

    // 마지막으로 돌린 날짜(시각 없음). 한 번도 돌리지 않았으면 null이다.
    DateTime? LastSpinDate { get; }

    // 오늘 남은 횟수(0~3).
    int GetRemainingCount(DateTime today);

    bool CanSpin(DateTime today);
}

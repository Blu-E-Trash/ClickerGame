using System;

// 오늘 날짜를 알려 주는 약속. 나중에 서버가 날짜를 판정하게 바꿀 자리다.
public interface IDateProvider
{
    // 시각 없는 오늘 날짜.
    DateTime Today { get; }
}

using System;

// 기기 시계로 오늘 날짜를 알려 주는 구현. 서버 판정으로 바꿀 때 이 구현만 갈아 끼운다.
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Today;
}

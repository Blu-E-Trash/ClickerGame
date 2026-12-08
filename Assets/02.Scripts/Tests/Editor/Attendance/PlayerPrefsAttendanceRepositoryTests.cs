using System;
using NUnit.Framework;

// 출석 저장소를 만들 때 이메일을 검사하는지 확인하는 테스트. PlayerPrefs를 건드리는 Load는 Play로 확인한다.
public class PlayerPrefsAttendanceRepositoryTests
{
    [Test]
    public void 이메일이_null이면_예외다()
    {
        // 실행 · 확인: 계정을 나눌 수 없다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 이메일이_비었으면_예외다()
    {
        // 실행 · 확인: 계정을 나눌 수 없다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));
    }
}

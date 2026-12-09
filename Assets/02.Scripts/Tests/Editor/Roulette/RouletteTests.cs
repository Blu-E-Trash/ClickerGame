using System;
using NUnit.Framework;

// 룰렛 엔티티의 하루 횟수 규칙(남은 횟수, 돌릴 수 있는가, 돌리기)을 확인하는 테스트.
public class RouletteTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 10);
    private static readonly DateTime Yesterday = Today.AddDays(-1);

    [Test]
    public void 처음이면_남은_횟수는_3이고_돌릴_수_있다()
    {
        // 준비: 한 번도 돌리지 않았다.
        Roulette roulette = new Roulette();

        // 실행 · 확인: 3번 남았고 돌릴 수 있다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 오늘_1번_썼으면_남은_횟수는_2다()
    {
        // 준비: 오늘 1번 썼다.
        Roulette roulette = new Roulette(1, Today);

        // 실행 · 확인: 2번 남았다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(2));
    }

    [Test]
    public void 오늘_3번_썼으면_남은_횟수는_0이고_돌릴_수_없다()
    {
        // 준비: 오늘 3번 썼다.
        Roulette roulette = new Roulette(3, Today);

        // 실행 · 확인: 0번 남았고 돌릴 수 없다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);
    }

    [Test]
    public void 어제_3번_썼으면_오늘은_다시_3번이다()
    {
        // 준비: 어제 3번 썼다.
        Roulette roulette = new Roulette(3, Yesterday);

        // 실행 · 확인: 날짜가 바뀌어 3번이다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 처음에_돌리면_1번_쓴_것이고_날짜는_오늘이다()
    {
        // 준비: 한 번도 돌리지 않았다.
        Roulette roulette = new Roulette();

        // 실행: 오늘 14시에 돌린다.
        bool spun = roulette.TrySpin(Today.AddHours(14));

        // 확인: 1번, 오늘(시각은 버린다), 남은 2.
        Assert.That(spun, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(2));
    }

    [Test]
    public void 어제_3번_쓴_상태에서_오늘_돌리면_1번이_된다()
    {
        // 준비: 어제 3번 썼다.
        Roulette roulette = new Roulette(3, Yesterday);

        // 실행: 오늘 돌린다.
        roulette.TrySpin(Today);

        // 확인: 오늘 1번이다.
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_3번_쓴_뒤_돌리면_거부되고_그대로다()
    {
        // 준비: 오늘 3번 썼다.
        Roulette roulette = new Roulette(3, Today);

        // 실행: 한 번 더 돌린다.
        bool spun = roulette.TrySpin(Today);

        // 확인: 거부되고 그대로다.
        Assert.That(spun, Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
    }

    [Test]
    public void 하루에_세_번까지만_돌린다()
    {
        // 준비: 처음.
        Roulette roulette = new Roulette();

        // 실행: 네 번 돌린다.
        bool first = roulette.TrySpin(Today);
        bool second = roulette.TrySpin(Today);
        bool third = roulette.TrySpin(Today);
        bool fourth = roulette.TrySpin(Today);

        // 확인: 세 번만 된다.
        Assert.That(new[] { first, second, third, fourth }, Is.EqualTo(new[] { true, true, true, false }));
    }

    [Test]
    public void 자정_직전에는_0이고_자정이_지나면_3이다()
    {
        // 준비: 오늘 3번 썼다.
        Roulette roulette = new Roulette(3, Today);

        // 실행 · 확인: 오늘 23:59:59는 0, 다음 날 00:00은 3.
        Assert.That(roulette.GetRemainingCount(Today.AddDays(1).AddSeconds(-1)), Is.EqualTo(0));
        Assert.That(roulette.GetRemainingCount(Today.AddDays(1)), Is.EqualTo(3));
    }

    [Test]
    public void 생성자_음수_횟수면_예외다()
    {
        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(-1, Today));
    }

    [Test]
    public void 생성자_4번이면_예외다()
    {
        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(4, Today));
    }
}

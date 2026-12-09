using System;
using NUnit.Framework;

// 룰렛 저장값을 상태로 되돌리는 규칙과 날짜 형식을 확인하는 테스트.
public class RouletteSaveFormatTests
{
    [Test]
    public void 날짜는_yyyy_MM_dd로_적는다()
    {
        // 실행 · 확인: 시각은 버린다.
        Assert.That(RouletteSaveFormat.FormatDate(new DateTime(2026, 3, 9, 23, 59, 0)), Is.EqualTo("2026-03-09"));
    }

    [Test]
    public void 정상_2번과_날짜는_그대로_되돌린다()
    {
        // 실행: 2번과 날짜를 읽는다.
        bool ok = RouletteSaveFormat.TryParse(2, "2026-03-09", out Roulette roulette);

        // 확인: 그대로다.
        Assert.That(ok, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(new DateTime(2026, 3, 9)));
    }

    [Test]
    public void 빈_횟수와_날짜_없음은_처음이다()
    {
        // 실행 · 확인: 정상이고 처음이다.
        Assert.That(RouletteSaveFormat.TryParse(0, string.Empty, out Roulette roulette), Is.True);
        Assert.That(roulette.LastSpinDate, Is.Null);
    }

    [TestCase(-1)]
    [TestCase(4)]
    [TestCase(9)]
    public void 횟수가_범위_밖이면_깨진_값이고_처음으로_돌린다(int usedCount)
    {
        // 실행 · 확인: 깨졌고 처음이다.
        Assert.That(RouletteSaveFormat.TryParse(usedCount, "2026-03-09", out Roulette roulette), Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.Null);
    }

    [TestCase("2026/03/09")]
    [TestCase("어제")]
    public void 날짜를_읽지_못하면_깨진_값이다(string savedDate)
    {
        // 실행 · 확인: 깨졌다.
        Assert.That(RouletteSaveFormat.TryParse(1, savedDate, out Roulette _), Is.False);
    }

    [Test]
    public void 빈_횟수인데_날짜가_있으면_깨진_값이다()
    {
        // 실행 · 확인: 「0번 ⇔ 날짜 없음」을 어긴다.
        Assert.That(RouletteSaveFormat.TryParse(0, "2026-03-09", out Roulette _), Is.False);
    }

    [Test]
    public void 쓴_횟수가_있는데_날짜가_없으면_깨진_값이다()
    {
        // 실행 · 확인: 「0번 ⇔ 날짜 없음」을 어긴다.
        Assert.That(RouletteSaveFormat.TryParse(2, null, out Roulette _), Is.False);
    }
}

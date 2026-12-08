using System;
using NUnit.Framework;

// 피버 규칙(게이지 충전, 시작, 대미지 배수, 시간 흐름, 끝)을 확인하는 테스트.
public class FeverTests
{
    private static Fever CreateFever()
    {
        // 기획 값: 30번, 10초, 2배.
        return new Fever(new FeverSpec(30, 10f, 2f));
    }

    private static Fever CreateActiveFever()
    {
        // 30번 눌러 피버를 시작한 상태를 만든다.
        Fever fever = CreateFever();
        for (int i = 0; i < 30; i++)
        {
            fever.TryCharge();
        }

        return fever;
    }

    [Test]
    public void 처음에는_게이지가_비어_있고_배수는_1이다()
    {
        // 준비 · 실행: 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 0번, 피버 아님, 배수 1, 0%.
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1f));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 한_번_누르면_게이지가_3퍼센트다()
    {
        // 준비: 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 한 번 모은다.
        bool charged = fever.TryCharge();

        // 확인: 1번, 3%.
        Assert.That(charged, Is.True);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / 30f).Within(1e-6));
    }

    [Test]
    public void 스물아홉_번_누르면_아직_피버가_아니다()
    {
        // 준비: 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 29번 모은다.
        for (int i = 0; i < 29; i++)
        {
            fever.TryCharge();
        }

        // 확인: 피버 아님, 96%.
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.PercentText, Is.EqualTo("96%"));
    }

    [Test]
    public void 서른_번_누르면_피버가_시작된다()
    {
        // 준비 · 실행: 30번 모은다.
        Fever fever = CreateActiveFever();

        // 확인: 피버, 남은 시간 10초, 배수 2, 게이지 가득, MAX!.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2f));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
        Assert.That(fever.PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void 피버_중에는_눌러도_모으지_않는다()
    {
        // 준비: 피버 중.
        Fever fever = CreateActiveFever();

        // 실행: 한 번 더 모은다.
        bool charged = fever.TryCharge();

        // 확인: 거부되고 남은 시간도 그대로다.
        Assert.That(charged, Is.False);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10f));
    }

    [Test]
    public void 피버_중_시간이_흐르면_게이지가_남은_시간만큼_줄어든다()
    {
        // 준비: 피버 중.
        Fever fever = CreateActiveFever();

        // 실행: 2.5초 흘린다.
        bool changed = fever.Tick(2.5f);

        // 확인: 남은 7.5초, 게이지 0.75, 아직 피버.
        Assert.That(changed, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(7.5f).Within(1e-5));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.75f).Within(1e-5));
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 피버_시간이_다_되면_끝나고_게이지가_빈다()
    {
        // 준비: 피버 중.
        Fever fever = CreateActiveFever();

        // 실행: 10초를 넘겨 흘린다.
        bool changed = fever.Tick(10.5f);

        // 확인: 끝나고 처음 상태로 돌아간다.
        Assert.That(changed, Is.True);
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1f));
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 정확히_10초가_흐르면_끝난다()
    {
        // 준비: 피버 중.
        Fever fever = CreateActiveFever();

        // 실행: 4초씩 두 번, 2초 한 번 흘린다.
        fever.Tick(4f);
        fever.Tick(4f);
        fever.Tick(2f);

        // 확인: 끝났다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 피버가_끝난_뒤_다시_누르면_3퍼센트부터_모은다()
    {
        // 준비: 피버를 끝낸다.
        Fever fever = CreateActiveFever();
        fever.Tick(10f);

        // 실행: 한 번 모은다.
        fever.TryCharge();

        // 확인: 3%.
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 피버가_아닐_때_시간이_흘러도_바뀌지_않는다()
    {
        // 준비: 5번 모은 상태.
        Fever fever = CreateFever();
        for (int i = 0; i < 5; i++)
        {
            fever.TryCharge();
        }

        // 실행: 3초 흘린다.
        bool changed = fever.Tick(3f);

        // 확인: 바뀌지 않는다.
        Assert.That(changed, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(5));
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(float.NaN)]
    public void 흐른_시간이_0_이하나_NaN이면_바뀌지_않는다(float seconds)
    {
        // 준비: 피버 중.
        Fever fever = CreateActiveFever();

        // 실행 · 확인: 바뀌지 않는다.
        Assert.That(fever.Tick(seconds), Is.False);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10f));
    }

    [Test]
    public void 기획_값이_없으면_예외다()
    {
        // 실행 · 확인: null이다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    [TestCase(0, 10f, 2f)]
    [TestCase(30, 0f, 2f)]
    [TestCase(30, float.PositiveInfinity, 2f)]
    [TestCase(30, 10f, 1f)]
    [TestCase(30, 10f, float.NaN)]
    public void 기획_값이_잘못되면_예외다(int requiredClicks, float durationSeconds, float damageMultiplier)
    {
        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(new FeverSpec(requiredClicks, durationSeconds, damageMultiplier)));
    }
}

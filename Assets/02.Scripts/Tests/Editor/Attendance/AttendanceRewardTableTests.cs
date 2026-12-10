using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 보상 표의 일차별 보상 읽기와 검사 규칙을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    [Test]
    public void 정상_표의_1일차는_골드_100이다()
    {
        // 실행 · 확인: 1일차 보상이다.
        Assert.That(CreateValidTable().GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 정상_표의_7일차는_젬_50이다()
    {
        // 실행 · 확인: 7일차 보상이다.
        Assert.That(CreateValidTable().GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
    }

    [Test]
    public void 일차_순서가_섞여_들어와도_일차로_찾는다()
    {
        // 준비: 7일차부터 거꾸로 넣은 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards.Reverse();
        AttendanceRewardTable table = new AttendanceRewardTable(rewards);

        // 실행 · 확인: 3일차는 젬 10이다.
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 정상_표는_검사를_통과한다()
    {
        // 실행 · 확인: 틀린 점이 없다.
        Assert.That(AttendanceRewardTable.Validate(CreateValidTable()), Is.Empty);
    }

    [TestCase(0)]
    [TestCase(8)]
    public void 일차가_범위_밖이면_예외다(int day)
    {
        // 실행 · 확인: 1~7이 아니다.
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateValidTable().GetReward(day));
    }

    [Test]
    public void 표에_없는_일차를_읽으면_예외다()
    {
        // 준비: 7일차가 빠진 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards.RemoveAt(6);
        AttendanceRewardTable table = new AttendanceRewardTable(rewards);

        // 실행 · 확인: 7일차가 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(7));
    }

    [Test]
    public void 표가_없으면_연결되지_않았다는_한_줄이다()
    {
        // 실행: null을 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(null);

        // 확인: 한 줄이다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("없습니다"));
    }

    [Test]
    public void 항목이_6개면_항목_수와_빠진_일차가_든다()
    {
        // 준비: 7일차가 빠진 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards.RemoveAt(6);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(new AttendanceRewardTable(rewards));

        // 확인: 항목 수와 7일차 이유가 든다.
        Assert.That(errors, Has.Some.Contains("항목 수"));
        Assert.That(errors, Has.Some.Contains("7일차"));
    }

    [Test]
    public void 같은_일차가_두_번이면_이유가_든다()
    {
        // 준비: 7일차 자리에 3일차를 한 번 더 넣은 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards[6] = new AttendanceReward(3, CurrencyType.Gem, 50);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(new AttendanceRewardTable(rewards));

        // 확인: 3일차가 겹치고 7일차가 빠졌다.
        Assert.That(errors, Has.Some.Contains("3일차"));
        Assert.That(errors, Has.Some.Contains("7일차"));
    }

    [Test]
    public void 수량이_0인_일차가_있으면_그_일차가_든다()
    {
        // 준비: 4일차 수량이 0인 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards[3] = new AttendanceReward(4, CurrencyType.Gold, 0);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(new AttendanceRewardTable(rewards));

        // 확인: 4일차 이유 하나다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("4일차"));
    }

    [Test]
    public void 수량이_NaN인_일차가_있으면_그_일차가_든다()
    {
        // 준비: 5일차 수량이 NaN인 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards[4] = new AttendanceReward(5, CurrencyType.Gold, double.NaN);

        // 실행 · 확인: 5일차 이유가 든다.
        Assert.That(AttendanceRewardTable.Validate(new AttendanceRewardTable(rewards)), Has.Some.Contains("5일차"));
    }

    [Test]
    public void 종류가_Count인_일차가_있으면_그_일차가_든다()
    {
        // 준비: 6일차 종류가 Count인 표.
        List<AttendanceReward> rewards = ValidRewards();
        rewards[5] = new AttendanceReward(6, CurrencyType.Count, 10);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(new AttendanceRewardTable(rewards));

        // 확인: 6일차 이유 하나다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("6일차"));
    }

    private static List<AttendanceReward> ValidRewards()
    {
        // 기획 값과 같은 7일치 보상.
        return new List<AttendanceReward>
        {
            new AttendanceReward(1, CurrencyType.Gold, 100),
            new AttendanceReward(2, CurrencyType.Gold, 100),
            new AttendanceReward(3, CurrencyType.Gem, 10),
            new AttendanceReward(4, CurrencyType.Gold, 100),
            new AttendanceReward(5, CurrencyType.Gold, 100),
            new AttendanceReward(6, CurrencyType.Gem, 10),
            new AttendanceReward(7, CurrencyType.Gem, 50),
        };
    }

    private static AttendanceRewardTable CreateValidTable()
    {
        // 기획 값과 같은 표를 만든다.
        return new AttendanceRewardTable(ValidRewards());
    }
}

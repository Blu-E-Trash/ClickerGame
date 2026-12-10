using NUnit.Framework;

// 서버가 주는 출석 보상 CSV를 CsvHelper로 읽어 보상 표로 바꾸는 규칙을 확인하는 테스트.
public class AttendanceRewardCsvParserTests
{
    // 서버의 tables/attendance_rewards.csv와 같은 내용.
    private const string ServerCsv =
        "day,type,amount\n" +
        "1,Gold,100\n" +
        "2,Gold,100\n" +
        "3,Gem,10\n" +
        "4,Gold,100\n" +
        "5,Gold,100\n" +
        "6,Gem,10\n" +
        "7,Gem,50\n";

    [Test]
    public void 서버_CSV를_읽으면_표가_만들어진다()
    {
        // 실행: 읽는다.
        bool ok = AttendanceRewardCsvParser.TryParse(ServerCsv, out AttendanceRewardTable table, out string error);

        // 확인: 성공하고 오류가 없다.
        Assert.That(ok, Is.True, error);
        Assert.That(error, Is.Null);
        Assert.That(table.Rewards, Has.Count.EqualTo(7));
    }

    [Test]
    public void 서버_CSV의_1일차는_골드_100이고_7일차는_젬_50이다()
    {
        // 준비 · 실행: 읽는다.
        AttendanceRewardCsvParser.TryParse(ServerCsv, out AttendanceRewardTable table, out string _);

        // 확인: 일차별 보상이다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
    }

    [Test]
    public void 윈도우_줄바꿈과_BOM이_있어도_읽는다()
    {
        // 준비: 엑셀에서 내보낸 것처럼 BOM과 CRLF가 든 CSV.
        string csv = "﻿" + ServerCsv.Replace("\n", "\r\n");

        // 실행 · 확인: 성공한다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable _, out string error), Is.True, error);
    }

    [Test]
    public void 열_순서가_달라도_머리글로_읽는다()
    {
        // 준비: 열 순서를 바꾼 CSV.
        string csv = "amount,day,type\n100,1,Gold\n100,2,Gold\n10,3,Gem\n100,4,Gold\n100,5,Gold\n10,6,Gem\n50,7,Gem\n";

        // 실행 · 확인: 7일차가 젬 50이다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable table, out string error), Is.True, error);
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void 비어_있으면_실패한다(string csv)
    {
        // 실행 · 확인: 실패하고 이유가 있다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable table, out string error), Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Is.Not.Empty);
    }

    [Test]
    public void 머리글만_있으면_항목_수_이유로_실패한다()
    {
        // 실행 · 확인: 항목이 0개다.
        Assert.That(AttendanceRewardCsvParser.TryParse("day,type,amount\n", out AttendanceRewardTable _, out string error), Is.False);
        Assert.That(error, Does.Contain("항목 수"));
    }

    [Test]
    public void 열이_빠지면_실패한다()
    {
        // 준비: amount 열이 없는 CSV.
        string csv = "day,type\n1,Gold\n";

        // 실행 · 확인: 실패한다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable _, out string error), Is.False);
        Assert.That(error, Is.Not.Empty);
    }

    [Test]
    public void 모르는_재화_종류면_실패한다()
    {
        // 준비: 3일차 종류가 Diamond인 CSV.
        string csv = ServerCsv.Replace("3,Gem,10", "3,Diamond,10");

        // 실행 · 확인: 실패한다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable _, out string error), Is.False);
        Assert.That(error, Is.Not.Empty);
    }

    [Test]
    public void 수량이_숫자가_아니면_실패한다()
    {
        // 준비: 1일차 수량이 글자인 CSV.
        string csv = ServerCsv.Replace("1,Gold,100", "1,Gold,백");

        // 실행 · 확인: 실패한다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable _, out string error), Is.False);
        Assert.That(error, Is.Not.Empty);
    }

    [Test]
    public void 값은_읽혔지만_규칙에_어긋나면_검사_이유로_실패한다()
    {
        // 준비: 4일차 수량이 0인 CSV.
        string csv = ServerCsv.Replace("4,Gold,100", "4,Gold,0");

        // 실행 · 확인: 4일차 이유로 실패한다.
        Assert.That(AttendanceRewardCsvParser.TryParse(csv, out AttendanceRewardTable table, out string error), Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Does.Contain("4일차"));
    }
}

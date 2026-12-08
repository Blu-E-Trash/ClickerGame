using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 출석 보상 표의 칸별 보상 읽기와 검사 규칙을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string AssetPath = "Assets/11.ScriptableObjects/AttendanceRewardTable.asset";

    private readonly List<AttendanceRewardTableSO> _created = new List<AttendanceRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 표를 모두 지운다.
        foreach (AttendanceRewardTableSO table in _created)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _created.Clear();
    }

    [Test]
    public void 에셋의_1일차는_골드_100이다()
    {
        // 준비: 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행 · 확인: 1일차 보상이다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 에셋의_3일차는_젬_10이다()
    {
        // 준비: 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행 · 확인: 3일차 보상이다.
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 에셋의_7일차는_젬_50이다()
    {
        // 준비: 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행 · 확인: 7일차 보상이다.
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
    }

    [Test]
    public void 정상_표는_검사를_통과한다()
    {
        // 준비: 7칸, 수량 양수, 골드·젬만 있는 표.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행 · 확인: 틀린 점이 없다.
        Assert.That(AttendanceRewardTableSO.Validate(table), Is.Empty);
    }

    [Test]
    public void 에셋은_검사를_통과한다()
    {
        // 준비: 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = LoadAsset();

        // 실행 · 확인: 틀린 점이 없다.
        Assert.That(AttendanceRewardTableSO.Validate(table), Is.Empty);
    }

    [TestCase(6)]
    [TestCase(8)]
    public void 항목이_7개가_아니면_항목_수_이유가_든다(int count)
    {
        // 준비: 항목 수가 다른 표.
        List<(CurrencyType, double)> rows = new List<(CurrencyType, double)>();
        for (int i = 0; i < count; i++)
        {
            rows.Add((CurrencyType.Gold, 100));
        }

        AttendanceRewardTableSO table = CreateTable(rows);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 항목 수 이유가 하나 든다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("항목 수"));
    }

    [Test]
    public void 수량이_0인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 4일차 수량이 0인 표.
        AttendanceRewardTableSO table = CreateValidTableWith(3, CurrencyType.Gold, 0);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 4일차가 적혀 있다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("4일차"));
    }

    [Test]
    public void 수량이_0_5만_있는_표는_통과한다()
    {
        // 준비: 모든 칸 수량이 0.5인 표.
        List<(CurrencyType, double)> rows = new List<(CurrencyType, double)>();
        for (int i = 0; i < Attendance.DayCount; i++)
        {
            rows.Add((CurrencyType.Gem, 0.5));
        }

        AttendanceRewardTableSO table = CreateTable(rows);

        // 실행 · 확인: 틀린 점이 없다.
        Assert.That(AttendanceRewardTableSO.Validate(table), Is.Empty);
    }

    [Test]
    public void 일차가_0이면_예외다()
    {
        // 준비: 정상 표.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
    }

    [Test]
    public void 일차가_8이면_예외다()
    {
        // 준비: 정상 표.
        AttendanceRewardTableSO table = CreateValidTable();

        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));
    }

    [Test]
    public void 항목이_6개인_표에서_7일차면_예외다()
    {
        // 준비: 6칸뿐인 표.
        List<(CurrencyType, double)> rows = new List<(CurrencyType, double)>();
        for (int i = 0; i < 6; i++)
        {
            rows.Add((CurrencyType.Gold, 100));
        }

        AttendanceRewardTableSO table = CreateTable(rows);

        // 실행 · 확인: 그 칸이 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(7));
    }

    [Test]
    public void 표가_없으면_연결되지_않았다는_한_줄이다()
    {
        // 실행: null을 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(null);

        // 확인: 한 줄이 든다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("연결되지 않았습니다"));
    }

    [Test]
    public void 수량이_음수인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 2일차 수량이 음수인 표.
        AttendanceRewardTableSO table = CreateValidTableWith(1, CurrencyType.Gold, -5);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 2일차가 적혀 있다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("2일차"));
    }

    [Test]
    public void 수량이_NaN인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 5일차 수량이 NaN인 표.
        AttendanceRewardTableSO table = CreateValidTableWith(4, CurrencyType.Gold, double.NaN);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 5일차가 적혀 있다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("5일차"));
    }

    [Test]
    public void 종류가_Count인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 6일차 종류가 Count인 표.
        AttendanceRewardTableSO table = CreateValidTableWith(5, CurrencyType.Count, 10);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 6일차가 적혀 있다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("6일차"));
    }

    [Test]
    public void 항목이_6개이고_수량_0도_있으면_두_이유가_모두_든다()
    {
        // 준비: 6칸이고 1일차 수량이 0인 표.
        List<(CurrencyType, double)> rows = new List<(CurrencyType, double)> { (CurrencyType.Gold, 0) };
        for (int i = 1; i < 6; i++)
        {
            rows.Add((CurrencyType.Gold, 100));
        }

        AttendanceRewardTableSO table = CreateTable(rows);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(table);

        // 확인: 항목 수와 1일차 수량 두 줄이다.
        Assert.That(errors, Has.Count.EqualTo(2));
        Assert.That(errors, Has.Some.Contains("항목 수"));
        Assert.That(errors, Has.Some.Contains("1일차"));
    }

    private static AttendanceRewardTableSO LoadAsset()
    {
        // 보상 표 에셋을 읽는다. 없으면 이유를 적고 실패한다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(AssetPath);
        Assert.That(table, Is.Not.Null, $"{AssetPath} 에셋이 없습니다.");
        return table;
    }

    private AttendanceRewardTableSO CreateValidTable()
    {
        // 기획 값과 같은 7칸 표를 만든다.
        return CreateTable(new List<(CurrencyType, double)>
        {
            (CurrencyType.Gold, 100),
            (CurrencyType.Gold, 100),
            (CurrencyType.Gem, 10),
            (CurrencyType.Gold, 100),
            (CurrencyType.Gold, 100),
            (CurrencyType.Gem, 10),
            (CurrencyType.Gem, 50),
        });
    }

    private AttendanceRewardTableSO CreateValidTableWith(int index, CurrencyType type, double amount)
    {
        // 정상 표에서 한 칸만 바꾼 표를 만든다.
        List<(CurrencyType, double)> rows = new List<(CurrencyType, double)>
        {
            (CurrencyType.Gold, 100),
            (CurrencyType.Gold, 100),
            (CurrencyType.Gem, 10),
            (CurrencyType.Gold, 100),
            (CurrencyType.Gold, 100),
            (CurrencyType.Gem, 10),
            (CurrencyType.Gem, 50),
        };
        rows[index] = (type, amount);
        return CreateTable(rows);
    }

    private AttendanceRewardTableSO CreateTable(List<(CurrencyType Type, double Amount)> rows)
    {
        // 표 인스턴스를 만들고 지울 목록에 넣는다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        _created.Add(table);

        // 줄마다 보상 한 줄을 만들어 private 직렬화 필드에 넣는다. Inspector에서 넣는 것과 같은 자리다.
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach ((CurrencyType type, double amount) in rows)
        {
            AttendanceReward reward = new AttendanceReward();
            SetField(reward, "_type", type);
            SetField(reward, "_amount", amount);
            rewards.Add(reward);
        }

        SetField(table, "_rewards", rewards);
        return table;
    }

    private static void SetField(object target, string name, object value)
    {
        // 이름으로 private 필드를 찾아 값을 넣는다. 없으면 이유를 적고 실패한다.
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, $"{target.GetType().Name}에 {name} 필드가 없습니다.");
        field.SetValue(target, value);
    }
}

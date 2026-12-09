using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 룰렛 표의 칸별 보상, 굴린 값으로 칸 고르기, 검사 규칙을 확인하는 테스트.
public class RouletteTableTests
{
    private const string AssetPath = "Assets/11.ScriptableObjects/RouletteTable.asset";

    private readonly List<RouletteTableSO> _created = new List<RouletteTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 표를 모두 지운다.
        foreach (RouletteTableSO table in _created)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _created.Clear();
    }

    [Test]
    public void 에셋의_칸_0은_젬_1이다()
    {
        // 실행 · 확인: 에셋을 읽어 칸 0을 본다.
        Assert.That(LoadAsset().GetReward(0), Is.EqualTo(new Currency(CurrencyType.Gem, 1)));
    }

    [Test]
    public void 에셋의_칸_5는_젬_30이다()
    {
        // 실행 · 확인: 에셋을 읽어 칸 5를 본다.
        Assert.That(LoadAsset().GetReward(5), Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }

    [Test]
    public void 에셋은_검사를_통과한다()
    {
        // 실행 · 확인: 틀린 점이 없다.
        Assert.That(RouletteTableSO.Validate(LoadAsset()), Is.Empty);
    }

    [Test]
    public void 정상_표는_검사를_통과한다()
    {
        // 실행 · 확인: 틀린 점이 없다.
        Assert.That(RouletteTableSO.Validate(CreateValidTable()), Is.Empty);
    }

    [TestCase(0.0, 0)]
    [TestCase(0.3499, 0)]
    [TestCase(0.35, 1)]
    [TestCase(0.5999, 1)]
    [TestCase(0.6, 2)]
    [TestCase(0.78, 3)]
    [TestCase(0.9, 4)]
    [TestCase(0.98, 5)]
    [TestCase(0.9999, 5)]
    public void 굴린_값에_따라_누적_확률로_칸을_고른다(double roll, int expected)
    {
        // 준비: 35·25·18·12·8·2 표.
        RouletteTableSO table = CreateValidTable();

        // 실행 · 확인: 기대한 칸이다.
        Assert.That(table.PickSlot(roll), Is.EqualTo(expected));
    }

    [Test]
    public void 확률이_0인_칸은_나오지_않는다()
    {
        // 준비: 칸 1의 확률이 0이고 칸 0이 60인 표.
        RouletteTableSO table = CreateTable(new List<(CurrencyType, double, int)>
        {
            (CurrencyType.Gem, 1, 60),
            (CurrencyType.Gem, 2, 0),
            (CurrencyType.Gem, 3, 10),
            (CurrencyType.Gem, 5, 10),
            (CurrencyType.Gem, 10, 10),
            (CurrencyType.Gem, 30, 10),
        });

        // 실행 · 확인: 경계 0.6은 칸 1이 아니라 칸 2다.
        Assert.That(table.PickSlot(0.5999), Is.EqualTo(0));
        Assert.That(table.PickSlot(0.6), Is.EqualTo(2));
    }

    [TestCase(-0.01)]
    [TestCase(1.0)]
    [TestCase(double.NaN)]
    public void 굴린_값이_범위_밖이면_예외다(double roll)
    {
        // 실행 · 확인: 0 이상 1 미만이 아니다.
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateValidTable().PickSlot(roll));
    }

    [TestCase(-1)]
    [TestCase(6)]
    public void 칸_번호가_범위_밖이면_예외다(int slot)
    {
        // 실행 · 확인: 0~5가 아니다.
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateValidTable().GetReward(slot));
    }

    [Test]
    public void 표가_없으면_연결되지_않았다는_한_줄이다()
    {
        // 실행: null을 검사한다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(null);

        // 확인: 한 줄이 든다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("연결되지 않았습니다"));
    }

    [Test]
    public void 칸이_6개가_아니면_칸_수_이유가_든다()
    {
        // 준비: 5칸에 합 100인 표.
        RouletteTableSO table = CreateTable(new List<(CurrencyType, double, int)>
        {
            (CurrencyType.Gem, 1, 40), (CurrencyType.Gem, 2, 20), (CurrencyType.Gem, 3, 20), (CurrencyType.Gem, 5, 10), (CurrencyType.Gem, 10, 10),
        });

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(table);

        // 확인: 칸 수 이유 하나다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("칸 수"));
    }

    [Test]
    public void 확률_합이_100이_아니면_합_이유가_든다()
    {
        // 준비: 칸 0 확률을 36으로 바꾼 표(합 101).
        RouletteTableSO table = CreateValidTableWith(0, CurrencyType.Gem, 1, 36);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(table);

        // 확인: 합 이유 하나다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("합"));
    }

    [Test]
    public void 확률이_음수인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 칸 5 확률이 -2인 표(합도 96으로 틀린다).
        RouletteTableSO table = CreateValidTableWith(5, CurrencyType.Gem, 30, -2);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(table);

        // 확인: 칸 5 이유가 든다.
        Assert.That(errors, Has.Some.Contains("칸 5"));
    }

    [Test]
    public void 수량이_0인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 칸 2 수량이 0인 표.
        RouletteTableSO table = CreateValidTableWith(2, CurrencyType.Gem, 0, 18);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(table);

        // 확인: 칸 2 이유 하나다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("칸 2"));
    }

    [Test]
    public void 종류가_Count인_칸이_있으면_그_칸_번호가_든다()
    {
        // 준비: 칸 3 종류가 Count인 표.
        RouletteTableSO table = CreateValidTableWith(3, CurrencyType.Count, 5, 12);

        // 실행: 검사한다.
        IReadOnlyList<string> errors = RouletteTableSO.Validate(table);

        // 확인: 칸 3 이유 하나다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("칸 3"));
    }

    private static RouletteTableSO LoadAsset()
    {
        // 룰렛 표 에셋을 읽는다. 없으면 이유를 적고 실패한다.
        RouletteTableSO table = AssetDatabase.LoadAssetAtPath<RouletteTableSO>(AssetPath);
        Assert.That(table, Is.Not.Null, $"{AssetPath} 에셋이 없습니다.");
        return table;
    }

    private static List<(CurrencyType, double, int)> ValidRows()
    {
        // 기획 값과 같은 여섯 칸.
        return new List<(CurrencyType, double, int)>
        {
            (CurrencyType.Gem, 1, 35),
            (CurrencyType.Gem, 2, 25),
            (CurrencyType.Gem, 3, 18),
            (CurrencyType.Gem, 5, 12),
            (CurrencyType.Gem, 10, 8),
            (CurrencyType.Gem, 30, 2),
        };
    }

    private RouletteTableSO CreateValidTable()
    {
        // 기획 값과 같은 표를 만든다.
        return CreateTable(ValidRows());
    }

    private RouletteTableSO CreateValidTableWith(int index, CurrencyType type, double amount, int weight)
    {
        // 정상 표에서 한 칸만 바꾼 표를 만든다.
        List<(CurrencyType, double, int)> rows = ValidRows();
        rows[index] = (type, amount, weight);
        return CreateTable(rows);
    }

    private RouletteTableSO CreateTable(List<(CurrencyType Type, double Amount, int Weight)> rows)
    {
        // 표 인스턴스를 만들고 지울 목록에 넣는다.
        RouletteTableSO table = ScriptableObject.CreateInstance<RouletteTableSO>();
        _created.Add(table);

        // 줄마다 칸 하나를 만들어 private 직렬화 필드에 넣는다. Inspector에서 넣는 것과 같은 자리다.
        List<RouletteSlot> slots = new List<RouletteSlot>();
        foreach ((CurrencyType type, double amount, int weight) in rows)
        {
            RouletteSlot slot = new RouletteSlot();
            SetField(slot, "_type", type);
            SetField(slot, "_amount", amount);
            SetField(slot, "_weight", weight);
            slots.Add(slot);
        }

        SetField(table, "_slots", slots);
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

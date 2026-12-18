using System.Collections.Generic;
using NUnit.Framework;

// 서버에서 받은 업그레이드 기획 값 DTO를 게임의 UpgradeSpec으로 바꾸는 규칙을 확인하는 테스트.
public class UpgradeSpecTableDtoTests
{
    [Test]
    public void 다섯_종류를_그대로_UpgradeSpec으로_바꾼다()
    {
        UpgradeSpecTableDto table = CreateTable();

        Assert.IsTrue(table.TryToSpecs(out List<UpgradeSpec> specs, out string error), error);
        Assert.AreEqual(5, specs.Count);

        UpgradeSpec golden = specs.Find(spec => spec.Type == UpgradeType.AllPercent);
        Assert.AreEqual("황금 카피바라", golden.DisplayName);
        Assert.AreEqual("모든 데미지 {0}%", golden.DescriptionFormat);
        Assert.AreEqual(CurrencyType.Gem, golden.CostCurrencyType);
        Assert.AreEqual(10, golden.BaseCost);
        Assert.AreEqual(1.5, golden.CostGrowthRate);
        Assert.AreEqual(10, golden.EffectPerLevel);
        Assert.AreEqual(10, golden.MaxLevel);
    }

    [Test]
    public void 목록이_비었으면_실패한다()
    {
        UpgradeSpecTableDto table = new UpgradeSpecTableDto { specs = new List<UpgradeSpecDto>() };

        Assert.IsFalse(table.TryToSpecs(out List<UpgradeSpec> specs, out string error));
        Assert.IsNull(specs);
        Assert.IsNotEmpty(error);
    }

    [Test]
    public void 목록이_없으면_실패한다()
    {
        Assert.IsFalse(new UpgradeSpecTableDto().TryToSpecs(out _, out _));
    }

    [Test]
    public void 모르는_업그레이드_종류면_실패한다()
    {
        UpgradeSpecTableDto table = CreateTable();
        table.specs[0].type = "SuperClick";

        Assert.IsFalse(table.TryToSpecs(out _, out string error));
        StringAssert.Contains("SuperClick", error);
    }

    [Test]
    public void 숫자로_온_종류는_받지_않는다()
    {
        UpgradeSpecTableDto table = CreateTable();
        table.specs[0].type = "3";

        Assert.IsFalse(table.TryToSpecs(out _, out _));
    }

    [Test]
    public void 모르는_재화면_실패한다()
    {
        UpgradeSpecTableDto table = CreateTable();
        table.specs[0].cost_currency_type = "Diamond";

        Assert.IsFalse(table.TryToSpecs(out _, out string error));
        StringAssert.Contains("Diamond", error);
    }

    [TestCase(0, 1.15, 1, 100)]
    [TestCase(10, 0.9, 1, 100)]
    [TestCase(10, 1.15, 0, 100)]
    [TestCase(10, 1.15, 1, 0)]
    public void 비용_증가율_효과_최대레벨이_말이_안되면_실패한다(double baseCost, double growth, double effect, int maxLevel)
    {
        UpgradeSpecTableDto table = CreateTable();
        table.specs[0].base_cost = baseCost;
        table.specs[0].cost_growth_rate = growth;
        table.specs[0].effect_per_level = effect;
        table.specs[0].max_level = maxLevel;

        Assert.IsFalse(table.TryToSpecs(out _, out _));
    }

    private static UpgradeSpecTableDto CreateTable()
    {
        // Supabase upgrade_specs에 넣은 값과 같다.
        return new UpgradeSpecTableDto
        {
            specs = new List<UpgradeSpecDto>
            {
                Dto("ClickFlat", "귤 간식", "클릭 데미지 {0}", "Gold", 10, 1.15, 1, 100),
                Dto("ClickPercent", "온천 힐링", "클릭 데미지 {0}%", "Gold", 100, 1.2, 5, 50),
                Dto("AutoFlat", "오리 친구", "오리 친구 데미지 {0}", "Gold", 50, 1.18, 1, 100),
                Dto("AutoPercent", "카피바라 모자", "오리 친구 데미지 {0}%", "Gold", 200, 1.22, 5, 50),
                Dto("AllPercent", "황금 카피바라", "모든 데미지 {0}%", "Gem", 10, 1.5, 10, 10),
            },
        };
    }

    private static UpgradeSpecDto Dto(string type, string name, string format, string currency, double baseCost, double growth, double effect, int maxLevel)
    {
        return new UpgradeSpecDto
        {
            type = type,
            display_name = name,
            description_format = format,
            cost_currency_type = currency,
            base_cost = baseCost,
            cost_growth_rate = growth,
            effect_per_level = effect,
            max_level = maxLevel,
        };
    }
}

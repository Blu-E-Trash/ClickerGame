using System;
using System.Collections.Generic;

// 서버가 {"specs": [...]}로 보낸 업그레이드 기획 값 전체. 게임에서 쓰는 UpgradeSpec 목록으로 바꾼다.
[Serializable]
public class UpgradeSpecTableDto
{
    public List<UpgradeSpecDto> specs;

    // 게임에서 쓰는 UpgradeSpec 목록으로 바꾼다. 모르는 종류나 말이 안 되는 값이 있으면 false와 이유를 돌려준다.
    public bool TryToSpecs(out List<UpgradeSpec> result, out string error)
    {
        result = null;

        // 목록이 비어 있으면 업그레이드를 만들 수 없다.
        if (specs == null || specs.Count == 0)
        {
            error = "업그레이드 기획 값이 비어 있습니다.";
            return false;
        }

        List<UpgradeSpec> converted = new List<UpgradeSpec>(specs.Count);
        foreach (UpgradeSpecDto dto in specs)
        {
            if (dto == null)
            {
                error = "업그레이드 기획 값에 빈 줄이 있습니다.";
                return false;
            }

            // 글자로 온 종류와 재화를 enum으로 바꾼다. 모르는 이름이면 실패한다.
            if (!TryParseName(dto.type, out UpgradeType type))
            {
                error = $"모르는 업그레이드 종류입니다: {dto.type}";
                return false;
            }

            if (!TryParseName(dto.cost_currency_type, out CurrencyType currency) || currency == CurrencyType.Count)
            {
                error = $"{dto.type}: 모르는 재화입니다: {dto.cost_currency_type}";
                return false;
            }

            // 비용과 효과는 0보다 크고, 증가율은 1 이상, 최대 레벨은 1 이상이어야 한다.
            if (!IsPositive(dto.base_cost) || !IsPositive(dto.effect_per_level) || !(dto.cost_growth_rate >= 1) || double.IsInfinity(dto.cost_growth_rate) || dto.max_level < 1)
            {
                error = $"{dto.type}: 비용·증가율·효과·최대 레벨 값이 올바르지 않습니다.";
                return false;
            }

            converted.Add(new UpgradeSpec(type, dto.display_name ?? string.Empty, dto.description_format ?? "{0}", currency,
                dto.base_cost, dto.cost_growth_rate, dto.effect_per_level, dto.max_level));
        }

        result = converted;
        error = null;
        return true;
    }

    // 글자를 enum 이름으로만 읽는다. "3" 같은 숫자 글자나 정의되지 않은 값은 받지 않는다.
    private static bool TryParseName<T>(string text, out T value)
        where T : struct, Enum
    {
        value = default;
        if (string.IsNullOrEmpty(text) || char.IsDigit(text[0]) || text[0] == '-')
        {
            return false;
        }

        return Enum.TryParse(text, false, out value) && Enum.IsDefined(typeof(T), value);
    }

    private static bool IsPositive(double value)
    {
        return value > 0 && !double.IsInfinity(value);
    }
}

using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    private const double Unit = 1000d;

    // 1000 단위마다 붙이는 접미사. 0번은 단위 없음.
    private static readonly string[] Suffixes =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        // 1000 미만은 소수 없이 그대로 적는다.
        if (value < Unit)
        {
            return Math.Truncate(value).ToString("0", CultureInfo.InvariantCulture);
        }

        // 1000 미만이 될 때까지 나누며 단위를 올린다.
        int tier = 0;
        double scaled = value;
        while (scaled >= Unit && tier < Suffixes.Length - 1)
        {
            scaled /= Unit;
            tier++;
        }

        // 자릿수 규칙대로 반올림하고, 1000이 되면 다음 단위로 올린다.
        double rounded = RoundByDigits(scaled);
        if (rounded >= Unit && tier < Suffixes.Length - 1)
        {
            rounded /= Unit;
            tier++;
        }

        // 반올림 뒤의 크기로 소수 자릿수를 다시 정해 문자열로 만든다.
        int digits = GetDigits(rounded);
        string number = rounded.ToString("F" + digits, CultureInfo.InvariantCulture);

        // 숫자 뒤에 단위를 붙인다.
        return number + Suffixes[tier];
    }

    // 값 크기에 맞는 소수 자릿수를 돌려준다(100 이상 0, 10 이상 1, 그 아래 2).
    private static int GetDigits(double scaled)
    {
        // 100 이상이면 소수 없이 적는다.
        if (scaled >= 100d)
        {
            return 0;
        }

        // 10 이상이면 1자리, 그 아래면 2자리로 적는다.
        return scaled >= 10d ? 1 : 2;
    }

    // 소수 자릿수 규칙대로 반올림한다.
    private static double RoundByDigits(double scaled)
    {
        return Math.Round(scaled, GetDigits(scaled), MidpointRounding.AwayFromZero);
    }
}

using System;
using System.Globalization;

// 룰렛 상태를 저장값(쓴 횟수, 날짜 글자)과 서로 바꾸는 규칙. 깨진 저장값은 처음으로 돌린다.
public static class RouletteSaveFormat
{
    // 기기 언어와 상관없이 같은 글자가 되는 날짜 형식.
    public const string DateFormat = "yyyy-MM-dd";

    public static string FormatDate(DateTime date)
    {
        // 시각은 버리고 날짜만 정해진 형식으로 적는다.
        return date.Date.ToString(DateFormat, CultureInfo.InvariantCulture);
    }

    public static bool TryParse(int usedCount, string savedDate, out Roulette roulette)
    {
        // 깨진 값이면 처음(0번, 날짜 없음)을 돌려주도록 먼저 채워 둔다.
        roulette = new Roulette();

        // 쓴 횟수는 0~3이어야 한다.
        if (usedCount < 0 || usedCount > Roulette.DailySpinCount)
        {
            return false;
        }

        // 0번이면 날짜가 없어야 하고, 1번 이상이면 날짜가 있어야 한다.
        bool hasDate = !string.IsNullOrEmpty(savedDate);
        if (usedCount == 0)
        {
            return !hasDate;
        }

        if (!hasDate)
        {
            return false;
        }

        // 날짜를 정해진 형식으로 읽는다. 읽지 못하면 깨진 값이다.
        if (!DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastSpinDate))
        {
            return false;
        }

        // 두 값으로 룰렛 상태를 만든다.
        roulette = new Roulette(usedCount, lastSpinDate);
        return true;
    }
}

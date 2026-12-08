using System;
using System.Globalization;

// 출석 상태를 저장값(받은 칸 수, 날짜 글자)과 서로 바꾸는 규칙. 깨진 저장값은 처음 출석으로 돌린다.
public static class AttendanceSaveFormat
{
    // 기기 언어와 상관없이 같은 글자가 되는 날짜 형식.
    public const string DateFormat = "yyyy-MM-dd";

    public static string FormatDate(DateTime date)
    {
        // 시각은 버리고 날짜만 정해진 형식으로 적는다.
        return date.Date.ToString(DateFormat, CultureInfo.InvariantCulture);
    }

    public static bool TryParse(int claimedCount, string savedDate, out Attendance attendance)
    {
        // 깨진 값이면 처음 출석(0칸, 날짜 없음)을 돌려주도록 먼저 채워 둔다.
        attendance = new Attendance();

        // 받은 칸 수는 0~7이어야 한다.
        if (claimedCount < 0 || claimedCount > Attendance.DayCount)
        {
            return false;
        }

        // 0칸이면 날짜가 없어야 하고, 1칸 이상이면 날짜가 있어야 한다.
        bool hasDate = !string.IsNullOrEmpty(savedDate);
        if (claimedCount == 0)
        {
            return !hasDate;
        }

        if (!hasDate)
        {
            return false;
        }

        // 날짜를 정해진 형식으로 읽는다. 읽지 못하면 깨진 값이다.
        if (!DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastClaimDate))
        {
            return false;
        }

        // 두 값으로 출석 상태를 만든다.
        attendance = new Attendance(claimedCount, lastClaimDate);
        return true;
    }
}

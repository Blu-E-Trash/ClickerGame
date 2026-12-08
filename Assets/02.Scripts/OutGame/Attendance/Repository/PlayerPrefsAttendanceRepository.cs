using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 출석 상태를 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKey = "Attendance_ClaimedCount";
    private const string LastClaimDateKey = "Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일을 기억한다.
        _email = email;
    }

    public Attendance Load()
    {
        // 저장된 값이 없으면 처음 출석(0칸, 날짜 없음)이다.
        string countKey = GetKey(ClaimedCountKey);
        string dateKey = GetKey(LastClaimDateKey);
        if (!PlayerPrefs.HasKey(countKey) || !PlayerPrefs.HasKey(dateKey))
        {
            return new Attendance();
        }

        // 날짜를 문화권과 무관한 형식으로 읽는다. 읽지 못하면 처음 출석으로 둔다(깨진 값 처리는 이슈 5).
        int claimedCount = PlayerPrefs.GetInt(countKey, 0);
        string savedDate = PlayerPrefs.GetString(dateKey, string.Empty);
        if (claimedCount < 0
            || claimedCount > Attendance.DayCount
            || !DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastClaimDate))
        {
            return new Attendance();
        }

        // 읽은 두 값으로 출석 상태를 만든다.
        return new Attendance(claimedCount, lastClaimDate);
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Attendance_...)를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        return _email + "_" + name;
    }
}

using System;
using UnityEngine;

// 계정 이메일별로 출석 상태를 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKey = "Attendance_ClaimedCount";
    private const string LastClaimDateKey = "Attendance_LastClaimDate";

    // 키가 없을 때 읽히는 값. 0~7 밖이라 깨진 값으로 걸린다.
    private const int MissingCount = -1;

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
        // 두 키가 모두 없으면 처음 출석이다. 경고하지 않는다.
        string countKey = GetKey(ClaimedCountKey);
        string dateKey = GetKey(LastClaimDateKey);
        if (!PlayerPrefs.HasKey(countKey) && !PlayerPrefs.HasKey(dateKey))
        {
            return new Attendance();
        }

        // 두 값을 읽어 출석 상태로 되돌린다. 하나라도 깨졌으면 처음 출석으로 돌리고 경고를 남긴다.
        int claimedCount = PlayerPrefs.GetInt(countKey, MissingCount);
        string savedDate = PlayerPrefs.GetString(dateKey, string.Empty);
        if (!AttendanceSaveFormat.TryParse(claimedCount, savedDate, out Attendance attendance))
        {
            Debug.LogWarning($"출석 저장값이 깨져 처음 출석으로 돌립니다(받은 칸 수 {claimedCount}, 날짜 「{savedDate}」).");
        }

        return attendance;
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 받은 칸 수와 마지막 수령 날짜를 적고 바로 디스크에 기록한다.
        PlayerPrefs.SetInt(GetKey(ClaimedCountKey), attendance.ClaimedCount);
        PlayerPrefs.SetString(GetKey(LastClaimDateKey), attendance.LastClaimDate.HasValue ? AttendanceSaveFormat.FormatDate(attendance.LastClaimDate.Value) : string.Empty);
        PlayerPrefs.Save();
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Attendance_...)를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        return _email + "_" + name;
    }
}

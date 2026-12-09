using System;
using UnityEngine;

// 계정 이메일별로 룰렛 횟수 상태를 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string UsedCountKey = "Roulette_UsedCount";
    private const string LastSpinDateKey = "Roulette_LastSpinDate";

    // 키가 없을 때 읽히는 값. 0~3 밖이라 깨진 값으로 걸린다.
    private const int MissingCount = -1;

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일을 기억한다.
        _email = email;
    }

    public Roulette Load()
    {
        // 두 키가 모두 없으면 처음이다. 경고하지 않는다.
        string countKey = GetKey(UsedCountKey);
        string dateKey = GetKey(LastSpinDateKey);
        if (!PlayerPrefs.HasKey(countKey) && !PlayerPrefs.HasKey(dateKey))
        {
            return new Roulette();
        }

        // 두 값을 읽어 상태로 되돌린다. 깨졌으면 처음으로 돌리고 경고를 남긴다.
        int usedCount = PlayerPrefs.GetInt(countKey, MissingCount);
        string savedDate = PlayerPrefs.GetString(dateKey, string.Empty);
        if (!RouletteSaveFormat.TryParse(usedCount, savedDate, out Roulette roulette))
        {
            Debug.LogWarning($"룰렛 저장값이 깨져 처음으로 돌립니다(쓴 횟수 {usedCount}, 날짜 「{savedDate}」).");
        }

        return roulette;
    }

    public void Save(IReadOnlyRoulette roulette)
    {
        // 쓴 횟수와 마지막으로 돌린 날짜를 적고 바로 디스크에 기록한다.
        PlayerPrefs.SetInt(GetKey(UsedCountKey), roulette.UsedCount);
        PlayerPrefs.SetString(GetKey(LastSpinDateKey), roulette.LastSpinDate.HasValue ? RouletteSaveFormat.FormatDate(roulette.LastSpinDate.Value) : string.Empty);
        PlayerPrefs.Save();
    }

    // 계정마다 다른 PlayerPrefs 키({이메일}_Roulette_...)를 만드는 유일한 곳.
    private string GetKey(string name)
    {
        return _email + "_" + name;
    }
}

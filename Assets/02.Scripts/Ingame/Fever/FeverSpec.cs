using System;
using UnityEngine;

// 피버 기획 값(채우는 클릭 수, 지속 시간, 대미지 배수). Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks = 30;
    [SerializeField] private float _durationSeconds = 10f;
    [SerializeField] private float _damageMultiplier = 2f;

    public FeverSpec()
    {
    }

    public FeverSpec(int requiredClicks, float durationSeconds, float damageMultiplier)
    {
        // 받은 값을 그대로 채운다. 검사는 Fever가 한다.
        _requiredClicks = requiredClicks;
        _durationSeconds = durationSeconds;
        _damageMultiplier = damageMultiplier;
    }

    // 게이지를 가득 채우는 손 클릭 수
    public int RequiredClicks => _requiredClicks;

    // 피버가 이어지는 시간(초)
    public float DurationSeconds => _durationSeconds;

    // 피버 중 곱하는 대미지 배수
    public float DamageMultiplier => _damageMultiplier;
}

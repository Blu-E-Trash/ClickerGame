using System;

// 피버 엔티티. 손 클릭을 모아 게이지를 채우고, 가득 차면 정해진 시간 동안 대미지 배수를 준다.
public class Fever : IReadOnlyFever
{
    // 피버 중 게이지 글자
    private const string ActivePercentText = "MAX!";

    private readonly FeverSpec _spec;

    public Fever(FeverSpec spec)
    {
        // 기획 값이 비었는지 본다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "피버 기획 값이 없습니다.");
        }

        // 필요한 클릭 수는 1 이상이어야 한다.
        if (spec.RequiredClicks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.RequiredClicks, "필요한 클릭 수는 0보다 커야 합니다.");
        }

        // 지속 시간은 0보다 큰 유한한 값이어야 한다. NaN은 비교가 모두 거짓이라 여기서 걸린다.
        if (!(spec.DurationSeconds > 0f) || float.IsInfinity(spec.DurationSeconds))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DurationSeconds, "지속 시간은 0보다 큰 유한한 값이어야 합니다.");
        }

        // 대미지 배수는 1보다 큰 유한한 값이어야 한다.
        if (!(spec.DamageMultiplier > 1f) || float.IsInfinity(spec.DamageMultiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DamageMultiplier, "대미지 배수는 1보다 큰 유한한 값이어야 합니다.");
        }

        // 검사를 통과한 기획 값을 보관한다.
        _spec = spec;
    }

    public int ChargedCount { get; private set; }

    public bool IsActive { get; private set; }

    public float RemainingSeconds { get; private set; }

    public float DamageMultiplier => IsActive ? _spec.DamageMultiplier : 1f;

    public float GaugeRatio => IsActive ? RemainingSeconds / _spec.DurationSeconds : (float)ChargedCount / _spec.RequiredClicks;

    public string PercentText => IsActive ? ActivePercentText : (ChargedCount * 100 / _spec.RequiredClicks) + "%";

    public bool TryCharge()
    {
        // 피버 중이면 더 모으지 않는다.
        if (IsActive)
        {
            return false;
        }

        // 클릭 1회를 모은다.
        ChargedCount++;

        // 필요한 클릭 수에 닿으면 피버를 시작한다.
        if (ChargedCount >= _spec.RequiredClicks)
        {
            IsActive = true;
            RemainingSeconds = _spec.DurationSeconds;
        }

        return true;
    }

    public bool Tick(float seconds)
    {
        // 피버 중이 아니거나 흐른 시간이 0 이하·NaN이면 바꾸지 않는다.
        if (!IsActive || !(seconds > 0f))
        {
            return false;
        }

        // 남은 시간을 흐른 만큼 줄인다. 시간이 남아 있으면 피버를 이어 간다.
        RemainingSeconds -= seconds;
        if (RemainingSeconds > 0f)
        {
            return true;
        }

        // 시간이 다 되면 피버를 끝내고 게이지를 비운다.
        IsActive = false;
        RemainingSeconds = 0f;
        ChargedCount = 0;
        return true;
    }
}

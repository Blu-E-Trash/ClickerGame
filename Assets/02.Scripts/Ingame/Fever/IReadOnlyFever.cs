// 피버를 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyFever
{
    // 지금까지 모은 손 클릭 수
    int ChargedCount { get; }

    // 피버 중인지
    bool IsActive { get; }

    // 피버가 끝날 때까지 남은 시간(초). 피버가 아니면 0이다.
    float RemainingSeconds { get; }

    // 지금 곱할 대미지 배수. 피버가 아니면 1이다.
    float DamageMultiplier { get; }

    // 게이지 채움 비율(0~1). 평소엔 모은 클릭, 피버 중엔 남은 시간의 비율이다.
    float GaugeRatio { get; }

    // 게이지 글자. 평소엔 「N%」, 피버 중엔 「MAX!」다.
    string PercentText { get; }
}

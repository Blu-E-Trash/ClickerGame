using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField]
    private float _interval = 1f; // 때리는 간격(초)

    private Capybara _capybara; // 때릴 카피바라
    private float _elpsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        HandleAutoHit();
    }
    private void HandleAutoHit()
    {
        // 조기리턴문 -> 검증
        // 카피바라가 없으면 끝낸다.
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 계산한다.
        _elpsed += Time.deltaTime;

        if (_elpsed < _interval)
        {
            return;
        }

        _capybara.Hit(1);
        _elpsed = 0f;
    }
}

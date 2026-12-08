using System;
using UnityEngine;

// 피버 상태를 들고 있는 싱글톤 클래스. 손 클릭을 모으고, 피버 시간을 흘리고, 바뀔 때마다 이벤트를 낸다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specTable;

    private Fever _fever;

    // 읽기 전용으로만 내어 준다.
    public IReadOnlyFever Fever => _fever;

    // 게이지나 피버 상태가 바뀔 때마다 호출되는 이벤트.
    public event Action OnFeverChanged;

    protected override void OnAwake()
    {
        // 기획 값 에셋이 연결되지 않았으면 알린다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("FeverSpecSO가 연결되지 않았습니다.");
        }

        // 기획 값으로 피버를 만든다. 잘못된 값이면 여기서 예외가 난다.
        _fever = new Fever(_specTable.Spec);
    }

    public bool TryCharge()
    {
        // 클릭을 모은다. 피버 중이라 모으지 못했으면 알리지 않는다.
        if (!_fever.TryCharge())
        {
            return false;
        }

        // 바뀐 상태를 구독자에게 알린다.
        OnFeverChanged?.Invoke();
        return true;
    }

    private void Update()
    {
        // 이번 프레임에 흐른 시간만큼 피버 시간을 줄이고, 바뀌었으면 알린다.
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke();
        }
    }
}

using UnityEngine;

// 맞은 자리에 파티클 이펙트를 만들어 재생하고, 재생이 끝나면 스스로 지워지게 하는 연출 컴포넌트.
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("그리기 순서")]
    [SerializeField] private int _sortingOrder = 15;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: 이펙트 프리팹이 연결되지 않았다.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 만들 수 없으니 오류를 남기고 끝낸다.
        if (_effectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: 이펙트 프리팹이 없어 이펙트를 띄우지 못했다.", this);
            return;
        }

        // 맞은 자리에 이펙트를 만든다.
        ParticleSystem effect = Instantiate(_effectPrefab, clickInfo.HitPosition, Quaternion.identity);

        // 카피바라보다 앞에 그리도록 순서를 맞춘다.
        ParticleSystemRenderer effectRenderer = effect.GetComponent<ParticleSystemRenderer>();
        effectRenderer.sortingOrder = _sortingOrder;

        // 재생이 끝나면 오브젝트가 스스로 지워지게 한다.
        ParticleSystem.MainModule main = effect.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;

        // 이펙트를 처음부터 재생한다.
        effect.Play();
    }
}

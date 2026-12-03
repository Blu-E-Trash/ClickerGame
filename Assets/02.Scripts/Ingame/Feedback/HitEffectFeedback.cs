using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리에 타격 파티클을 풀에서 꺼내 재생하는 연출 컴포넌트.
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("그리기 순서")]
    [SerializeField] private int _sortingOrder = 15;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 50;

    private ObjectPool<HitEffect> _pool;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: 이펙트 프리팹이 연결되지 않았다.", this);
        }

        // 이펙트를 재사용할 풀을 만든다.
        _pool = new ObjectPool<HitEffect>(CreateEffect, OnGetEffect, OnReleaseEffect, OnDestroyEffect, true, _defaultCapacity, _maxSize);
    }

    private void OnDestroy()
    {
        // 풀에 남아 있는 이펙트를 모두 지운다.
        _pool.Clear();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 만들 수 없으니 오류를 남기고 끝낸다.
        if (_effectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: 이펙트 프리팹이 없어 이펙트를 띄우지 못했다.", this);
            return;
        }

        // 풀에서 이펙트를 꺼내 맞은 자리에서 재생한다.
        HitEffect effect = _pool.Get();
        effect.Play(clickInfo.HitPosition);
    }

    // 풀이 비었을 때 새 이펙트를 만든다.
    private HitEffect CreateEffect()
    {
        // 프리팹을 복제한다.
        ParticleSystem particle = Instantiate(_effectPrefab);

        // 카피바라보다 앞에 그리도록 순서를 맞춘다.
        ParticleSystemRenderer particleRenderer = particle.GetComponent<ParticleSystemRenderer>();
        particleRenderer.sortingOrder = _sortingOrder;

        // 풀로 돌아오는 HitEffect를 붙이고(프리팹에 이미 있으면 그것을 쓴다) 돌아올 풀을 알려 준다.
        if (!particle.TryGetComponent(out HitEffect effect))
        {
            effect = particle.gameObject.AddComponent<HitEffect>();
        }

        effect.SetPool(_pool);
        return effect;
    }

    // 풀에서 꺼낼 때 켠다.
    private void OnGetEffect(HitEffect effect)
    {
        effect.gameObject.SetActive(true);
    }

    // 풀로 돌아올 때 끈다.
    private void OnReleaseEffect(HitEffect effect)
    {
        effect.gameObject.SetActive(false);
    }

    // 풀이 가득 차 넘치거나 비울 때 지운다.
    private void OnDestroyEffect(HitEffect effect)
    {
        // 이미 씬과 함께 지워졌으면 할 일이 없다.
        if (effect == null)
        {
            return;
        }

        Destroy(effect.gameObject);
    }
}

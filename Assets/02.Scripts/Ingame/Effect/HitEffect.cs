using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리에서 파티클을 한 번 재생하고, 재생이 끝나면 풀로 돌아가는 타격 이펙트.
[RequireComponent(typeof(ParticleSystem))]
public class HitEffect : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    private IObjectPool<HitEffect> _pool;

    private void Awake()
    {
        // 파티클을 찾아 두고, 한 번만 재생한 뒤 끝났다고 알리게 한다.
        _particleSystem = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = _particleSystem.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    // 재생이 끝났을 때 돌아갈 풀을 정한다. 풀 없이 만들면 끝날 때 스스로 지워진다.
    public void SetPool(IObjectPool<HitEffect> pool)
    {
        _pool = pool;
    }

    public void Play(Vector2 position)
    {
        // 맞은 자리로 옮긴다.
        transform.position = position;

        // 남은 입자를 지우고 처음부터 재생한다.
        _particleSystem.Clear();
        _particleSystem.Play();
    }

    private void OnParticleSystemStopped()
    {
        // 풀이 있으면 돌려주고, 없으면 지운다.
        if (_pool != null)
        {
            _pool.Release(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

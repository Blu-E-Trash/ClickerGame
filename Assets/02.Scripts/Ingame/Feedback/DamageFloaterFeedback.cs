using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리 근처에 대미지 숫자(DamageFloater)를 풀에서 꺼내 띄우는 연출 컴포넌트.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("위치 흩뿌리기")]
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.15f;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 50;

    private ObjectPool<DamageFloater> _pool;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 연결되지 않았다.", this);
        }

        // 플로터를 재사용할 풀을 만든다.
        _pool = new ObjectPool<DamageFloater>(CreateFloater, OnGetFloater, OnReleaseFloater, OnDestroyFloater, true, _defaultCapacity, _maxSize);
    }

    private void OnDestroy()
    {
        // 풀에 남아 있는 플로터를 모두 지운다.
        _pool.Clear();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 만들 수 없으니 오류를 남기고 끝낸다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 없어 숫자를 띄우지 못했다.", this);
            return;
        }

        // 맞은 자리에 작은 랜덤 오프셋을 더한다.
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        Vector2 position = clickInfo.HitPosition + offset;

        // 바뀐 위치를 담은 ClickInfo로 풀에서 꺼낸 플로터를 띄운다.
        ClickInfo shifted = new ClickInfo(clickInfo.Damage, position, clickInfo.ClickType);
        DamageFloater floater = _pool.Get();
        floater.Show(shifted);
    }

    // 풀이 비었을 때 새 플로터를 만든다.
    private DamageFloater CreateFloater()
    {
        // 프리팹을 복제하고 돌아올 풀을 알려 준다.
        DamageFloater floater = Instantiate(_damageFloaterPrefab);
        floater.SetPool(_pool);
        return floater;
    }

    // 풀에서 꺼낼 때 켠다.
    private void OnGetFloater(DamageFloater floater)
    {
        floater.gameObject.SetActive(true);
    }

    // 풀로 돌아올 때 끈다.
    private void OnReleaseFloater(DamageFloater floater)
    {
        floater.gameObject.SetActive(false);
    }

    // 풀이 가득 차 넘치거나 비울 때 지운다.
    private void OnDestroyFloater(DamageFloater floater)
    {
        // 이미 씬과 함께 지워졌으면 할 일이 없다.
        if (floater == null)
        {
            return;
        }

        Destroy(floater.gameObject);
    }
}

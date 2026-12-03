using DG.Tweening;
using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고 움찔한다.
public class Capybara : MonoBehaviour
{
    [Header("그림")]
    [SerializeField] private Transform _visual;

    [Header("움찔 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    private Vector3 _originalScale;

    private void Awake()
    {
        // Visual의 원래 크기를 기억해 둔다.
        _originalScale = _visual.localScale;
    }

    public void Hit(double damage)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 올린다.
        GameManager.Instance.AddGold(damage);

        // 이전 크기 Tween을 끊고 원래 크기에서 다시 튕긴다.
        _visual.DOKill();
        _visual.localScale = _originalScale;
        _visual.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}

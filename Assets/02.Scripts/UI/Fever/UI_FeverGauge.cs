using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 게이지 화면. 피버 변경 이벤트가 올 때마다 Fill, Percent, Banner를 맞춘다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private void Start()
    {
        // 피버 변경 이벤트를 구독하고, 현재 값으로 한 번 맞춘다.
        FeverManager.Instance.OnFeverChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다.
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 피버 상태를 읽는다.
        IReadOnlyFever fever = FeverManager.Instance.Fever;

        // 채움 비율과 피버 여부에 맞는 그림을 넣는다.
        _fill.fillAmount = fever.GaugeRatio;
        _fill.sprite = fever.IsActive ? _feverFillSprite : _normalFillSprite;

        // 퍼센트 글자를 넣고, 피버 중에만 배너를 켠다.
        _percent.text = fever.PercentText;
        _banner.SetActive(fever.IsActive);
    }
}

using TMPro;
using UnityEngine;

// 상단 재화 칸에 현재 골드와 젬을 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 골드와 젬 변경 이벤트를 구독한다.
        GameManager.Instance.OnGoldChanged += Refresh;
        GameManager.Instance.OnGemChanged += Refresh;

        // 현재 값으로 표시를 한 번 맞춘다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (GameManager.Instance == null)
        {
            return;
        }

        // 골드와 젬 변경 이벤트 구독을 해제한다.
        GameManager.Instance.OnGoldChanged -= Refresh;
        GameManager.Instance.OnGemChanged -= Refresh;
    }

    public void Refresh()
    {
        // 골드는 큰 숫자를 줄여 적고, 젬은 천 단위 쉼표 형식으로 텍스트에 넣는다.
        _goldText.text = GameManager.Instance.Gold.ToFormattedString();
        _gemText.text = GameManager.Instance.Gem.ToString("N0");
    }
}

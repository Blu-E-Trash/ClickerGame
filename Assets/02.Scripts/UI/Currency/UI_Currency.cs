using TMPro;
using UnityEngine;

// 상단 골드 칸과 젬 칸에 현재 잔액을 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 골드와 젬 변경 이벤트를 구독한다.
        CurrencyManager.Instance.OnGoldChanged += RefreshGold;
        CurrencyManager.Instance.OnGemChanged += RefreshGem;

        // 현재 잔액으로 표시를 한 번 맞춘다.
        RefreshGold();
        RefreshGem();
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 골드와 젬 변경 이벤트 구독을 해제한다.
        CurrencyManager.Instance.OnGoldChanged -= RefreshGold;
        CurrencyManager.Instance.OnGemChanged -= RefreshGem;
    }

    private void RefreshGold()
    {
        // 현재 골드를 1.50K 같은 줄임 형식으로 텍스트에 넣는다.
        _goldText.text = CurrencyManager.Instance.Gold.ToFormattedString();
    }

    private void RefreshGem()
    {
        // 현재 젬을 줄임 형식으로 텍스트에 넣는다.
        _gemText.text = CurrencyManager.Instance.Gem.ToFormattedString();
    }
}

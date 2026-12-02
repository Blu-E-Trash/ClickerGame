using TMPro;
using UnityEngine;

// 상단 골드 칸에 현재 골드를 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;

    private void Update()
    {
        // 매 프레임 표시를 갱신한다.
        Refresh();
    }

    private void Refresh()
    {
        // 현재 골드를 천 단위 쉼표 형식으로 텍스트에 넣는다.
        _goldText.text = GameManager.Instance.Gold.ToString("N0");
    }
}

using UnityEngine;

// 골드와 클릭 파워, 자동 파워 같은 게임 데이터를 관리하는 싱글톤 클래스.
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    [SerializeField] private double _clickPower = 1;
    [SerializeField] private double _autoPower = 1;

    private double _gold;

    public static GameManager Instance => _instance;

    public double Gold => _gold;
    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    private void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자기 오브젝트를 파괴하고 끝낸다.
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 비어 있으면 자신을 넣는다.
        _instance = this;
    }

    private void OnDestroy()
    {
        // 등록된 인스턴스가 자신이면 비운다.
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void AddGold(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다.
        _gold += amount;

        // 현재 골드를 Console에 출력한다.
        Debug.Log($"골드: {_gold}");
    }
}

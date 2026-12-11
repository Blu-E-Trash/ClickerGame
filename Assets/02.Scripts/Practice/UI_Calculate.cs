using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 숫자 두 개를 입력받아 +, -, *, / 버튼을 누르면 게임 서버에 계산을 요청하고 결과를 글자로 보이는 연습 UI.
public class UI_Calculate : MonoBehaviour
{
    // 서버가 받는 계산 이름. 경로 /calc/{op}의 op 자리에 들어간다.
    private const string AddOp = "add";
    private const string SubtractOp = "subtract";
    private const string MultiplyOp = "multiply";
    private const string DivideOp = "divide";

    // 응답을 기다리는 최대 시간(초).
    private const int TimeoutSeconds = 5;

    [SerializeField] private string _serverUrl = "http://127.0.0.1:8000";
    [SerializeField] private TMP_InputField _inputA;
    [SerializeField] private TMP_InputField _inputB;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subtractButton;
    [SerializeField] private Button _multiplyButton;
    [SerializeField] private Button _divideButton;
    [SerializeField] private TMP_Text _resultText;

    // 응답을 기다리는 중인지. 기다리는 동안 버튼을 끈다.
    private bool _isRequesting;

    private void Awake()
    {
        // 네 버튼에 계산 이름을 하나씩 잇는다.
        _addButton.onClick.AddListener(() => OnOperatorClicked(AddOp, "+"));
        _subtractButton.onClick.AddListener(() => OnOperatorClicked(SubtractOp, "-"));
        _multiplyButton.onClick.AddListener(() => OnOperatorClicked(MultiplyOp, "*"));
        _divideButton.onClick.AddListener(() => OnOperatorClicked(DivideOp, "/"));

        // 처음 안내 글을 보인다.
        _resultText.text = "숫자 두 개를 넣고 계산 버튼을 누르세요.";
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 모두 해제한다.
        _addButton.onClick.RemoveAllListeners();
        _subtractButton.onClick.RemoveAllListeners();
        _multiplyButton.onClick.RemoveAllListeners();
        _divideButton.onClick.RemoveAllListeners();
    }

    private void OnOperatorClicked(string op, string symbol)
    {
        // 응답을 기다리는 중이면 새 요청을 보내지 않는다.
        if (_isRequesting)
        {
            return;
        }

        // 두 칸을 숫자로 읽는다. 숫자가 아니면 서버에 보내지 않고 알린다.
        if (!TryReadNumber(_inputA, out double a) || !TryReadNumber(_inputB, out double b))
        {
            _resultText.text = "두 칸 모두 숫자를 입력해 주세요.";
            return;
        }

        // 서버에 계산을 요청한다.
        StartCoroutine(RequestCalculate(op, symbol, a, b));
    }

    private IEnumerator RequestCalculate(string op, string symbol, double a, double b)
    {
        // 기다리는 동안 버튼을 끄고 안내 글을 보인다.
        SetRequesting(true);
        _resultText.text = "서버에 계산을 요청하는 중…";

        // GET /calc/{op}?a=..&b=.. 주소를 만든다. 숫자는 기기 언어와 상관없이 점(.)으로 적는다.
        string url = $"{_serverUrl}/calc/{op}?a={a.ToString("R", CultureInfo.InvariantCulture)}&b={b.ToString("R", CultureInfo.InvariantCulture)}";

        // 요청을 보내고 응답을 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(url);
        request.timeout = TimeoutSeconds;
        yield return request.SendWebRequest();

        // 결과에 따라 글을 보이고 버튼을 되돌린다.
        _resultText.text = request.result switch
        {
            UnityWebRequest.Result.Success => FormatSuccess(request.downloadHandler.text, symbol, a, b),
            UnityWebRequest.Result.ProtocolError => $"서버가 거절했어요: {ReadErrorDetail(request)}",
            _ => $"서버에 닿지 못했어요. 서버가 켜져 있는지 확인해 주세요.\n({request.result}, {request.error})",
        };
        SetRequesting(false);
    }

    private static string FormatSuccess(string json, string symbol, double a, double b)
    {
        // 응답 JSON에서 result를 꺼내 「a 기호 b = 결과」로 적는다.
        CalculateResponse response = JsonUtility.FromJson<CalculateResponse>(json);
        return $"{FormatNumber(a)} {symbol} {FormatNumber(b)} = {FormatNumber(response.result)}";
    }

    private static string ReadErrorDetail(UnityWebRequest request)
    {
        // 서버가 {"detail":"이유"}로 답했으면 그 이유를, 아니면 상태 코드 글을 보인다.
        try
        {
            ServerErrorResponse error = JsonUtility.FromJson<ServerErrorResponse>(request.downloadHandler.text);
            return string.IsNullOrEmpty(error?.detail) ? request.error : error.detail;
        }
        catch (System.ArgumentException)
        {
            // 본문이 JSON이 아니면 상태 코드 글을 보인다.
            return request.error;
        }
    }

    private static bool TryReadNumber(TMP_InputField input, out double value)
    {
        // 앞뒤 공백을 지우고 숫자로 읽는다. 점(.)을 소수점으로 본다.
        return double.TryParse(input.text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static string FormatNumber(double value)
    {
        // 정수면 소수점 없이, 아니면 소수점 아래 여섯 자리까지 적는다.
        return value.ToString("0.######", CultureInfo.InvariantCulture);
    }

    private void SetRequesting(bool isRequesting)
    {
        // 기다리는 동안 네 버튼을 끈다.
        _isRequesting = isRequesting;
        _addButton.interactable = !isRequesting;
        _subtractButton.interactable = !isRequesting;
        _multiplyButton.interactable = !isRequesting;
        _divideButton.interactable = !isRequesting;
    }
}

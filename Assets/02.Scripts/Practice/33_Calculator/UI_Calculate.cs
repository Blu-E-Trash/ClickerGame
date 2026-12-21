using System.Collections.Generic;
using System.Globalization;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 숫자 두 개를 입력받아 +, -, *, / 버튼을 누르면 게임 서버에 계산을 요청하고 결과를 글자로 보이는 연습 UI.
public class UI_Calculate : MonoBehaviour
{
    // 서버가 받는 계산 이름. 경로 /calc/{op}의 op 자리에 들어간다.
    private const string AddOp = "add";
    private const string SubtractOp = "subtract";
    private const string MultiplyOp = "multiply";
    private const string DivideOp = "divide";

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

        // 버튼 클릭은 기다려 줄 곳이 없으므로 Forget으로 띄워 보낸다.
        ShowCalculateAsync(op, symbol, a, b).Forget();
    }

    private async UniTaskVoid ShowCalculateAsync(string op, string symbol, double a, double b)
    {
        // 기다리는 동안 버튼을 끄고 안내 글을 보인다.
        SetRequesting(true);
        _resultText.text = "서버에 계산을 요청하는 중…";

        // 계산 결과 글이 올 때까지 기다렸다가 돌려받아 화면에 넣는다.
        string message = await CalculateAsync(op, symbol, a, b);
        _resultText.text = message;
        SetRequesting(false);
    }

    // 서버에 두 수를 보내고, 화면에 보일 결과 글을 돌려준다. 실패해도 그 이유를 글로 돌려준다.
    private async UniTask<string> CalculateAsync(string op, string symbol, double a, double b)
    {
        // 두 수를 쿼리 매개변수로 넘긴다. 숫자는 기기 언어와 상관없이 점(.)으로 적는다.
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "a", a.ToString("R", CultureInfo.InvariantCulture) },
            { "b", b.ToString("R", CultureInfo.InvariantCulture) },
        };

        // /calc/{op}?a=..&b=..로 보낸다. 이 오브젝트가 사라지면 기다리기를 멈춘다.
        ServerResponse response = await ServerApi.GetAsync($"/calc/{op}", parameters, destroyCancellationToken);

        // 서버에 닿지 못했으면 서버를 켜 달라고 알린다.
        if (response.IsUnreachable)
        {
            return "서버에 닿지 못했어요. 서버가 켜져 있는지 확인해 주세요.";
        }

        // 서버가 거절했으면 서버가 보낸 이유를 보인다.
        if (!response.IsSuccess)
        {
            return $"서버가 거절했어요({response.StatusCode}): {ReadErrorDetail(response.Body)}";
        }

        // 응답 JSON에서 result를 꺼내 「a 기호 b = 결과」로 적는다.
        CalculateResponse result = JsonUtility.FromJson<CalculateResponse>(response.Body);
        return $"{FormatNumber(a)} {symbol} {FormatNumber(b)} = {FormatNumber(result.result)}";
    }

    private static string ReadErrorDetail(string body)
    {
        // 서버가 {"detail":"이유"}로 답했으면 그 이유를, 아니면 본문을 그대로 보인다.
        try
        {
            ServerErrorResponse error = JsonUtility.FromJson<ServerErrorResponse>(body);
            return string.IsNullOrEmpty(error?.detail) ? body : error.detail;
        }
        catch (System.ArgumentException)
        {
            // 본문이 JSON이 아니면 본문을 그대로 보인다.
            return body;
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

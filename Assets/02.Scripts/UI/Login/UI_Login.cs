using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 진행 데이터를 받은 뒤 로딩 화면을 보이며 GameScene을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // Unity는 장면 불러오기를 0.9까지 진행한 뒤 활성화하므로 이 값으로 나눠 0~1로 맞춘다.
    private const float LoadProgressMax = 0.9f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    // 진행 데이터를 끝내 받지 못했을 때 띄우는 다시 시도·종료 팝업.
    [SerializeField] private UI_LoadFailPopup _loadFailPopup;

    // 로그인부터 진행 데이터를 받을 때까지 로그인 화면의 입력을 모두 막는 데 쓴다.
    private CanvasGroup _loginPanelGroup;

    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 화면의 입력을 한꺼번에 막을 수 있게 CanvasGroup을 붙인다.
        _loginPanelGroup = _loginPanel.GetComponent<CanvasGroup>();
        if (_loginPanelGroup == null)
        {
            _loginPanelGroup = _loginPanel.AddComponent<CanvasGroup>();
        }

        // 로그인 화면을 보이고 로딩 화면은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸에 글자를 칠 때마다 검사하도록 연결한다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 시작할 때 지금 글자로 안내 글과 버튼을 한 번 맞춘다.
        RefreshValidation();
    }

    private void OnDestroy()
    {
        // 로그인 버튼이 남아 있으면 클릭 연결을 끊는다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 이메일 칸이 남아 있으면 글자 변경 연결을 끊는다.
        if (_emailInput != null)
        {
            _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        }

        // 비밀번호 칸이 남아 있으면 글자 변경 연결을 끊는다.
        if (_passwordInput != null)
        {
            _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 어느 칸이 바뀌든 두 칸을 다시 검사한다.
        RefreshValidation();
    }

    private void RefreshValidation()
    {
        // 두 칸의 지금 글자를 읽는다.
        string email = _emailInput.text;
        string password = _passwordInput.text;

        // 글자를 친 칸만 명세에 물어 틀린 곳의 안내문을 고른다(이메일을 먼저 본다).
        if (!string.IsNullOrEmpty(email) && !_emailSpecification.IsSatisfiedBy(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!string.IsNullOrEmpty(password) && !_passwordSpecification.IsSatisfiedBy(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 불러오는 중이 아니고 유스케이스가 할 수 있다고 할 때만 버튼을 누를 수 있게 한다.
        _loginButton.interactable = !_isLoading && _logInOrRegisterUseCase.CanExecute(email, password);
    }

    // 버튼이 부르는 메서드라 async void로 둔다.
    private async void OnLoginButtonClicked()
    {
        // 이미 GameScene을 불러오는 중이면 다시 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸이 명세를 지키지 않으면 하지 않는다.
        if (!_logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text))
        {
            return;
        }

        // 진행 데이터를 받을 매니저가 씬에 없으면 시작하지 않는다.
        if (PlayerDataManager.Instance == null)
        {
            Debug.LogError("LoginScene에 PlayerDataManager가 없습니다. CapybaraClicker › LoginScene 서버 데이터 준비를 실행해 주세요.");
            _messageText.text = "게임을 시작할 준비가 되지 않았습니다.";
            return;
        }

        // 로그인부터 진행 데이터를 받을 때까지 로그인 화면의 입력을 모두 막는다.
        SetInputBlocked(true);
        _messageText.text = "로그인하는 중…";

        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인을 하고, 답을 기다린다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 기다리는 사이 Play를 멈추거나 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 실패하면 입력을 되돌리고, 이유를 안내 글에 보여 준다.
        if (!result.IsSuccess)
        {
            SetInputBlocked(false);
            _messageText.text = ToFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 Console에 남긴다.
        Debug.Log($"로그인 성공! {AccountManager.Instance.Email}");

        // 진행 데이터를 받는다. 끝내 받지 못하면 팝업에서 다시 시도하거나 게임을 끈다.
        bool isLoaded = await LoadPlayerDataAsync();
        if (this == null || !isLoaded)
        {
            return;
        }

        // 로딩 화면을 보이며 GameScene을 불러온다.
        StartCoroutine(LoadGameSceneRoutine());
    }

    // 진행 데이터를 받는다. 실패하면 팝업을 띄우고, 다시 시도를 누르면 처음부터 다시 받는다.
    // 받았으면 true, 종료를 눌렀으면 false를 돌려준다.
    private async UniTask<bool> LoadPlayerDataAsync()
    {
        while (true)
        {
            // 진행 데이터를 받는다. 서버에 닿지 못하면 매니저가 정한 횟수만큼 기다리며 다시 해 본다.
            _messageText.text = "진행 데이터를 불러오는 중…";
            bool isLoaded = await PlayerDataManager.Instance.TryLoadAsync(OnLoadRetry);
            if (this == null)
            {
                return false;
            }

            if (isLoaded)
            {
                return true;
            }

            // 끝내 받지 못하면 팝업을 띄우고 고를 때까지 기다린다.
            _messageText.text = "진행 데이터를 불러오지 못했습니다.";
            bool isRetry = await _loadFailPopup.ShowAsync("진행 데이터를 불러오지 못했어요.\n네트워크를 확인하고 다시 시도하거나,\n게임을 다시 시작해 주세요.");
            if (this == null)
            {
                return false;
            }

            // 종료를 골랐으면 게임을 끈다.
            if (!isRetry)
            {
                GameQuitter.Quit();
                return false;
            }
        }
    }

    private void OnLoadRetry(int retry, int maxRetry, float delaySeconds)
    {
        // 몇 번째 재시도인지 안내한다.
        _messageText.text = $"서버에 연결하지 못해 {delaySeconds:0.#}초 뒤 다시 시도합니다. ({retry}/{maxRetry})";
    }

    private void SetInputBlocked(bool isBlocked)
    {
        // 로그인 화면 전체(입력 칸, 버튼)를 막거나 푼다. 풀 때는 버튼을 지금 글자에 맞게 되돌린다.
        _isLoading = isBlocked;
        _loginPanelGroup.interactable = !isBlocked;
        if (isBlocked)
        {
            _loginButton.interactable = false;
            return;
        }

        RefreshValidation();
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중임을 표시하고 버튼을 막아 두 번 불러오지 않게 한다.
        _isLoading = true;
        _loginButton.interactable = false;

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 0으로 맞춘다.
        SetProgress(0f);

        // GameScene을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 그린다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / LoadProgressMax));
            yield return null;
        }
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자에 진행률을 그린다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string ToFailMessage(AuthFailReason? reason)
    {
        // 실패 이유마다 화면에 보일 한국어 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            case AuthFailReason.ServerUnavailable:
                return "서버에 연결하지 못했습니다. 잠시 뒤 다시 시도해 주세요.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}

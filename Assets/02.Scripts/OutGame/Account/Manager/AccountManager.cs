using Cysharp.Threading.Tasks;

// 인증 서비스로 가입과 로그인을 맡기고, 로그인한 계정의 이메일과 서버 토큰을 들고 있는 싱글톤 클래스.
public class AccountManager : SingletonBehaviour<AccountManager>
{
    // 가입과 로그인을 맡는 인증 서비스.
    private IAuthService _authService;

    // 로그인한 계정의 이메일. 로그인 전에는 null이다.
    public string Email { get; private set; }

    // 서버가 발급한 액세스 토큰. 서버 요청에 담아 누구인지 알린다. Console에 찍거나 남에게 보내지 않는다.
    public string AccessToken { get; private set; }

    // 토큰을 가지고 있는지만 본다. 토큰이 맞는지는 요청을 받은 서버가 확인한다.
    public bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

        // 게임 서버로 가입과 로그인을 하는 인증 서비스를 만든다.
        _authService = new ServerAuthService();
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 인증 서비스에 로그인을 맡기고 답을 기다린다.
        AuthResult result = await _authService.SignIn(account);

        // 결과의 이메일과 토큰을 담는다. 실패하면 둘 다 비워진다.
        Keep(result);
        return result;
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 인증 서비스에 가입을 맡기고 답을 기다린다. 서버는 가입한 뒤 바로 로그인까지 한다.
        AuthResult result = await _authService.SignUp(account);

        // 결과의 이메일과 토큰을 담는다. 실패하면 둘 다 비워진다.
        Keep(result);
        return result;
    }

    public void LogOut()
    {
        // 인증 서비스에 로그아웃을 맡기고 들고 있던 이메일과 토큰을 비운다.
        _authService.SignOut();
        Email = null;
        AccessToken = null;
    }

    private void Keep(AuthResult result)
    {
        Email = result.IsSuccess ? result.Email : null;
        AccessToken = result.IsSuccess ? result.AccessToken : null;
    }
}

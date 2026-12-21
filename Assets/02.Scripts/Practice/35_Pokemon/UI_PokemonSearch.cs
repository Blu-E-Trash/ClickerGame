using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 도감 번호나 영문 이름을 넣고 검색하면 PokéAPI에서 받아 정면 그림, 번호, 이름, 키를 보여 주는 도감 UI.
public class UI_PokemonSearch : MonoBehaviour
{
    private const string ApiUrl = "https://pokeapi.co/api/v2/pokemon/";
    private const int TimeoutSeconds = 10;

    [SerializeField] private TMP_InputField _searchInput;
    [SerializeField] private Button _searchButton;
    [SerializeField] private RawImage _spriteImage;
    [SerializeField] private TMP_Text _infoText;

    // 지금 화면에 띄운 그림. 새 그림을 받으면 지운다.
    private Texture2D _currentTexture;

    private bool _isSearching;

    private void Awake()
    {
        // 버튼을 누르거나 입력 칸에서 Enter를 치면 검색한다.
        _searchButton.onClick.AddListener(OnSearchClicked);
        _searchInput.onSubmit.AddListener(OnSearchSubmitted);

        // 처음에는 그림을 숨기고 안내 글을 보인다.
        _spriteImage.enabled = false;
        _infoText.text = "도감 번호(25)나 영문 이름(pikachu)을 넣고 검색하세요.";
    }

    private void OnDestroy()
    {
        // 구독을 해제하고 받은 그림을 지운다.
        _searchButton.onClick.RemoveListener(OnSearchClicked);
        _searchInput.onSubmit.RemoveListener(OnSearchSubmitted);
        DestroyCurrentTexture();
    }

    private void OnSearchSubmitted(string value)
    {
        OnSearchClicked();
    }

    private void OnSearchClicked()
    {
        // 검색 중이면 다시 하지 않는다.
        if (_isSearching)
        {
            return;
        }

        // PokéAPI는 소문자 이름만 알아들으므로 앞뒤 공백을 지우고 소문자로 맞춘다.
        string query = _searchInput.text.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(query))
        {
            _infoText.text = "도감 번호나 영문 이름을 넣어 주세요.";
            return;
        }

        SearchAsync(query).Forget();
    }

    private async UniTaskVoid SearchAsync(string query)
    {
        // 기다리는 동안 버튼을 끈다.
        SetSearching(true);
        _infoText.text = "찾는 중…";

        // 1. 포켓몬 정보를 받는다.
        PokemonDto pokemon = await LoadPokemonAsync(query, destroyCancellationToken);
        if (pokemon == null)
        {
            SetSearching(false);
            return;
        }

        // 2. 정면 그림을 받아 띄운다. 그림이 없으면 숨긴다.
        Texture2D texture = await LoadTextureAsync(pokemon.sprites?.front_default, destroyCancellationToken);
        ShowTexture(texture);

        // 3. 번호, 이름, 키를 적는다. 키는 10cm 단위라 10을 곱한다.
        _infoText.text = $"No.{pokemon.id}  {pokemon.name}\n키 {pokemon.height * 10}cm";
        SetSearching(false);
    }

    // PokéAPI에서 포켓몬 하나를 받아 돌려준다. 받지 못하면 안내 글을 적고 null을 돌려준다.
    private async UniTask<PokemonDto> LoadPokemonAsync(string query, CancellationToken cancellationToken)
    {
        using UnityWebRequest request = UnityWebRequest.Get(ApiUrl + UnityWebRequest.EscapeURL(query));
        request.timeout = TimeoutSeconds;

        try
        {
            // 요청을 보내고 답을 기다린다.
            await request.SendWebRequest().WithCancellation(cancellationToken);
        }
        catch (UnityWebRequestException)
        {
            // 없는 번호나 이름이면 404, 인터넷이 끊겼으면 0이다.
            _infoText.text = request.responseCode == 404
                ? $"「{query}」 포켓몬을 찾지 못했어요."
                : $"PokéAPI에 닿지 못했어요. 인터넷 연결을 확인해 주세요.\n({request.error})";
            return null;
        }

        // 받은 JSON 가운데 필요한 값만 읽는다.
        return JsonUtility.FromJson<PokemonDto>(request.downloadHandler.text);
    }

    // 그림 주소에서 그림을 받아 돌려준다. 주소가 없거나 받지 못하면 null을 돌려준다.
    private static async UniTask<Texture2D> LoadTextureAsync(string url, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(url))
        {
            return null;
        }

        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        request.timeout = TimeoutSeconds;

        try
        {
            await request.SendWebRequest().WithCancellation(cancellationToken);
        }
        catch (UnityWebRequestException exception)
        {
            Debug.LogWarning($"포켓몬 그림을 받지 못했습니다: {url}, {exception.Error}");
            return null;
        }

        // 받은 그림을 꺼낸다. 도트 그림이 흐려지지 않게 점 그대로 키운다.
        Texture2D texture = DownloadHandlerTexture.GetContent(request);
        texture.filterMode = FilterMode.Point;
        return texture;
    }

    private void ShowTexture(Texture2D texture)
    {
        // 앞 그림을 지우고 새 그림을 띄운다.
        DestroyCurrentTexture();
        _currentTexture = texture;
        _spriteImage.texture = texture;
        _spriteImage.enabled = texture != null;
    }

    private void DestroyCurrentTexture()
    {
        // 받은 그림은 직접 지워야 메모리가 돌아온다.
        if (_currentTexture != null)
        {
            Destroy(_currentTexture);
            _currentTexture = null;
        }
    }

    private void SetSearching(bool isSearching)
    {
        _isSearching = isSearching;
        _searchButton.interactable = !isSearching;
    }
}

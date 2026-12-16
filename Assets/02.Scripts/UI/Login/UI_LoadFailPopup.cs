using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 진행 데이터를 끝내 받지 못했을 때 띄우는 팝업. 다시 시도와 종료 가운데 고른 것을 돌려준다.
// 뒤의 어두운 배경이 화면 전체를 덮어 팝업 밖은 누를 수 없다.
public class UI_LoadFailPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private Button _retryButton;
    [SerializeField] private Button _quitButton;

    // 고르기를 기다리는 작업. 고르면 다시 시도는 true, 종료는 false로 끝난다.
    private UniTaskCompletionSource<bool> _choice;

    private void Awake()
    {
        // 두 버튼에 고르기를 잇는다.
        _retryButton.onClick.AddListener(OnRetryClicked);
        _quitButton.onClick.AddListener(OnQuitClicked);

        // 씬에서 켜진 채 시작했으면 숨긴다. ShowAsync로 처음 켜졌으면 그대로 둔다.
        if (_choice == null)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        // 구독을 해제하고, 기다리던 쪽이 있으면 종료로 끝내 준다.
        _retryButton.onClick.RemoveListener(OnRetryClicked);
        _quitButton.onClick.RemoveListener(OnQuitClicked);
        _choice?.TrySetResult(false);
    }

    // 팝업을 띄우고, 고를 때까지 기다렸다가 다시 시도면 true, 종료면 false를 돌려준다.
    public UniTask<bool> ShowAsync(string message)
    {
        // 이미 떠 있으면 앞의 기다림을 종료로 끝낸다.
        _choice?.TrySetResult(false);
        _choice = new UniTaskCompletionSource<bool>();

        _messageText.text = message;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        return _choice.Task;
    }

    private void OnRetryClicked()
    {
        Close(true);
    }

    private void OnQuitClicked()
    {
        Close(false);
    }

    private void Close(bool isRetry)
    {
        // 팝업을 숨기고 고른 것을 알린다.
        gameObject.SetActive(false);
        _choice?.TrySetResult(isRetry);
        _choice = null;
    }
}

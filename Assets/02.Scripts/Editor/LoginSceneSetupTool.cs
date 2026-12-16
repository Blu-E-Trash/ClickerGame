using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 42장: LoginScene에 PlayerDataManager와 진행 데이터 불러오기 실패 팝업을 넣고 UI_Login에 연결하는 일회용 Editor 도구. 실행한 뒤 지워도 된다.
public static class LoginSceneSetupTool
{
    private const string ScenePath = "Assets/01.Scenes/LoginScene.unity";
    private const string FontPath = "Assets/08.Fonts/ONE-Mobile-POP SDF.asset";

    [MenuItem("CapybaraClicker/LoginScene 서버 데이터 준비")]
    private static void Setup()
    {
        // Play 중에는 씬을 고치지 않는다.
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[LoginSceneSetup] Play를 멈춘 뒤 실행해 주세요.");
            return;
        }

        // 고친 씬이 있으면 저장할지 묻고 LoginScene을 연다.
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // 1. 씬 루트에 PlayerDataManager를 둔다. 이미 있으면 그대로 쓴다.
        if (Object.FindFirstObjectByType<PlayerDataManager>(FindObjectsInactive.Include) == null)
        {
            new GameObject("PlayerDataManager", typeof(PlayerDataManager));
        }

        // 2. UI_Login을 찾는다. 없으면 팝업을 연결할 곳이 없다.
        UI_Login login = Object.FindFirstObjectByType<UI_Login>(FindObjectsInactive.Include);
        if (login == null)
        {
            Debug.LogError("[LoginSceneSetup] LoginScene에서 UI_Login을 찾지 못했습니다.");
            return;
        }

        // 3. 팝업이 아직 연결되지 않았으면 맨 바깥 Canvas 위에 만들어 연결한다.
        SerializedObject loginObject = new SerializedObject(login);
        SerializedProperty popupProperty = loginObject.FindProperty("_loadFailPopup");
        if (popupProperty.objectReferenceValue == null)
        {
            Canvas canvas = login.GetComponentInParent<Canvas>(true);
            Transform parent = canvas != null ? canvas.rootCanvas.transform : Object.FindFirstObjectByType<Canvas>().transform;
            popupProperty.objectReferenceValue = CreatePopup(parent);
            loginObject.ApplyModifiedPropertiesWithoutUndo();
        }

        // 씬을 저장한다.
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[LoginSceneSetup] LoginScene에 PlayerDataManager와 불러오기 실패 팝업을 넣었습니다. 이 도구(LoginSceneSetupTool.cs)는 지워도 됩니다.");
    }

    private static UI_LoadFailPopup CreatePopup(Transform parent)
    {
        TMP_DefaultControls.Resources resources = new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
        };
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        // 화면 전체를 덮는 어두운 배경. 팝업 밖을 누르지 못하게 막는다.
        GameObject root = new GameObject("UI_LoadFailPopup", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(parent, false);
        RectTransform rootRect = (RectTransform)root.transform;
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        root.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
        root.transform.SetAsLastSibling();

        // 가운데 창.
        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        Place(panel, root.transform, new Vector2(900, 720), Vector2.zero);
        Image panelImage = panel.GetComponent<Image>();
        panelImage.sprite = resources.standard;
        panelImage.type = Image.Type.Sliced;
        panelImage.color = new Color(0.16f, 0.17f, 0.22f, 1f);

        // 안내 글과 두 버튼.
        GameObject message = TMP_DefaultControls.CreateText(resources);
        message.name = "MessageText";
        Place(message, panel.transform, new Vector2(800, 380), new Vector2(0, 110));
        TMP_Text messageText = message.GetComponent<TMP_Text>();
        messageText.text = "진행 데이터를 불러오지 못했어요.";
        messageText.fontSize = 46;
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.color = Color.white;

        Button retry = CreateButton(resources, panel.transform, "RetryButton", "다시 시도", new Vector2(-200, -230));
        Button quit = CreateButton(resources, panel.transform, "QuitButton", "종료", new Vector2(200, -230));

        // 한글 글꼴을 넣는다.
        if (font != null)
        {
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                text.font = font;
            }
        }

        // 팝업 스크립트를 붙이고 칸을 채운다. 처음에는 숨겨 둔다.
        UI_LoadFailPopup popup = root.AddComponent<UI_LoadFailPopup>();
        SerializedObject popupObject = new SerializedObject(popup);
        popupObject.FindProperty("_messageText").objectReferenceValue = messageText;
        popupObject.FindProperty("_retryButton").objectReferenceValue = retry;
        popupObject.FindProperty("_quitButton").objectReferenceValue = quit;
        popupObject.ApplyModifiedPropertiesWithoutUndo();
        root.SetActive(false);
        return popup;
    }

    private static Button CreateButton(TMP_DefaultControls.Resources resources, Transform parent, string name, string label, Vector2 position)
    {
        // 글자가 적힌 버튼을 만든다.
        GameObject go = TMP_DefaultControls.CreateButton(resources);
        go.name = name;
        Place(go, parent, new Vector2(340, 140), position);
        TMP_Text text = go.GetComponentInChildren<TMP_Text>();
        text.text = label;
        text.fontSize = 48;
        return go.GetComponent<Button>();
    }

    private static void Place(GameObject go, Transform parent, Vector2 size, Vector2 position)
    {
        // 부모 가운데를 기준으로 크기와 자리를 정한다.
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }
}

using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 34장 TaskScene과 35장 과제 PokemonSearchScene을 만들고 스크립트를 연결하는 일회용 Editor 도구. 실행한 뒤 지워도 된다.
public static class PracticeSceneTool
{
    private const string SceneFolder = "Assets/01.Scenes";
    private const string FontPath = "Assets/08.Fonts/ONE-Mobile-POP SDF.asset";

    // 2D Object › Sprites › Square가 쓰는 그림. 없으면 기본 UI 그림을 쓴다.
    private const string SquareSpritePath = "Packages/com.unity.2d.sprite/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/Square.png";

    [MenuItem("CapybaraClicker/연습 씬 만들기/TaskScene (34장)")]
    private static void CreateTaskScene()
    {
        // 새 씬을 열 수 없으면 멈춘다.
        if (!TryOpenNewScene("TaskScene", out Scene scene))
        {
            return;
        }

        // 계속 돌릴 네모를 만든다.
        GameObject square = new GameObject("Square", typeof(SpriteRenderer));
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SquareSpritePath);
        if (sprite == null)
        {
            sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        }

        square.GetComponent<SpriteRenderer>().sprite = sprite;
        square.transform.localScale = new Vector3(2f, 2f, 1f);

        // TaskTest(동기·코루틴)와 TaskTest2(Task)를 붙이고 네모를 연결한다. TaskTest2는 꺼 둔다.
        GameObject tester = new GameObject("TaskTest");
        TaskTest taskTest = tester.AddComponent<TaskTest>();
        TaskTest2 taskTest2 = tester.AddComponent<TaskTest2>();
        SetReference(taskTest, "_cube", square.transform);
        SetReference(taskTest2, "_cube", square.transform);
        taskTest2.enabled = false;

        Save(scene, "TaskScene", tester);
    }

    [MenuItem("CapybaraClicker/연습 씬 만들기/PokemonSearchScene (35장 과제)")]
    private static void CreatePokemonScene()
    {
        // 새 씬을 열 수 없으면 멈춘다.
        if (!TryOpenNewScene("PokemonSearchScene", out Scene scene))
        {
            return;
        }

        // Canvas, EventSystem, 기본 UI 그림과 글꼴을 준비한다.
        Transform canvas = CreateCanvas();
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        TMP_DefaultControls.Resources resources = CreateResources();
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        // 도감 묶음 오브젝트에 UI_PokemonSearch를 붙인다.
        GameObject root = new GameObject("UI_PokemonSearch", typeof(RectTransform));
        root.transform.SetParent(canvas, false);
        Stretch((RectTransform)root.transform);
        UI_PokemonSearch search = root.AddComponent<UI_PokemonSearch>();

        // 제목, 입력 칸, 검색 버튼, 그림, 정보 글을 위에서 아래로 놓는다.
        CreateText(resources, root.transform, font, "Title", "포켓몬 도감", 90, new Vector2(900, 160), new Vector2(0, 850));
        TMP_InputField input = CreateInput(resources, root.transform, font, "SearchInput", "25 또는 pikachu", new Vector2(-130, 620));
        Button button = CreateButton(resources, root.transform, font, "SearchButton", "검색", new Vector2(310, 620));

        GameObject imageObject = new GameObject("SpriteImage", typeof(RectTransform), typeof(RawImage));
        Place(imageObject, root.transform, new Vector2(600, 600), new Vector2(0, 150));

        TMP_Text info = CreateText(resources, root.transform, font, "InfoText", "정보", 60, new Vector2(900, 300), new Vector2(0, -350));

        // UI_PokemonSearch의 칸을 채운다.
        SetReference(search, "_searchInput", input);
        SetReference(search, "_searchButton", button);
        SetReference(search, "_spriteImage", imageObject.GetComponent<RawImage>());
        SetReference(search, "_infoText", info);

        Save(scene, "PokemonSearchScene", root);
    }

    private static bool TryOpenNewScene(string sceneName, out Scene scene)
    {
        scene = default;

        // Play 중에는 씬을 만들지 않는다.
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[PracticeSceneTool] Play를 멈춘 뒤 실행해 주세요.");
            return false;
        }

        // 이미 있으면 덮어쓸지 묻고, 고친 씬이 있으면 저장할지 묻는다.
        string path = $"{SceneFolder}/{sceneName}.unity";
        if (File.Exists(path) && !EditorUtility.DisplayDialog(sceneName, $"{sceneName}이 이미 있습니다. 새로 만들어 덮어쓸까요?", "덮어쓰기", "취소"))
        {
            return false;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return false;
        }

        // 카메라가 있는 새 씬을 만든다.
        scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        return true;
    }

    private static void Save(Scene scene, string sceneName, GameObject select)
    {
        // 씬을 저장하고 만든 오브젝트를 고른다.
        string path = $"{SceneFolder}/{sceneName}.unity";
        EditorSceneManager.SaveScene(scene, path);
        Selection.activeGameObject = select;
        Debug.Log($"[PracticeSceneTool] {path}를 만들었습니다. 두 씬을 다 만들었으면 이 도구(PracticeSceneTool.cs)는 지워도 됩니다.");
    }

    private static void SetReference(Object target, string fieldName, Object value)
    {
        // private [SerializeField] 칸에 참조를 넣는다.
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(fieldName).objectReferenceValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static TMP_DefaultControls.Resources CreateResources()
    {
        // TMP 기본 UI가 쓰는 그림을 모은다.
        return new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
        };
    }

    private static Transform CreateCanvas()
    {
        // 세로 1080×2400 기준으로 화면에 맞춰 그리는 Canvas를 만든다.
        GameObject go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 2400);
        scaler.matchWidthOrHeight = 0.5f;
        return go.transform;
    }

    private static TMP_InputField CreateInput(TMP_DefaultControls.Resources resources, Transform parent, TMP_FontAsset font, string name, string placeholder, Vector2 position)
    {
        // 글자를 받는 입력 칸을 만든다.
        GameObject go = TMP_DefaultControls.CreateInputField(resources);
        go.name = name;
        Place(go, parent, new Vector2(620, 140), position);
        TMP_InputField input = go.GetComponent<TMP_InputField>();
        input.pointSize = 56;
        ((TMP_Text)input.placeholder).text = placeholder;
        ApplyFont(go, font);
        return input;
    }

    private static Button CreateButton(TMP_DefaultControls.Resources resources, Transform parent, TMP_FontAsset font, string name, string label, Vector2 position)
    {
        // 글자가 적힌 버튼을 만든다.
        GameObject go = TMP_DefaultControls.CreateButton(resources);
        go.name = name;
        Place(go, parent, new Vector2(240, 140), position);
        TMP_Text text = go.GetComponentInChildren<TMP_Text>();
        text.text = label;
        text.fontSize = 56;
        ApplyFont(go, font);
        return go.GetComponent<Button>();
    }

    private static TMP_Text CreateText(TMP_DefaultControls.Resources resources, Transform parent, TMP_FontAsset font, string name, string content, float fontSize, Vector2 size, Vector2 position)
    {
        // 가운데 정렬 글을 만든다.
        GameObject go = TMP_DefaultControls.CreateText(resources);
        go.name = name;
        Place(go, parent, size, position);
        TMP_Text text = go.GetComponent<TMP_Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        ApplyFont(go, font);
        return text;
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

    private static void Stretch(RectTransform rect)
    {
        // 부모를 가득 채운다.
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void ApplyFont(GameObject go, TMP_FontAsset font)
    {
        // 한글 글꼴이 있으면 안의 모든 글에 넣는다.
        if (font == null)
        {
            return;
        }

        foreach (TMP_Text text in go.GetComponentsInChildren<TMP_Text>(true))
        {
            text.font = font;
        }
    }
}

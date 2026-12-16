// 게임을 끄는 곳. 에디터에서는 Application.Quit이 동작하지 않으므로 Play를 멈춘다.
public static class GameQuitter
{
    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        UnityEngine.Application.Quit();
#endif
    }
}

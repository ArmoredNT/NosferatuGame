using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    
    MenuUI menuUI;
    private bool isEnding;
    private static string lastGameplayScene = "GrayboxingV1";
    
    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void EndGame()
    {
        FinishGame("EndScreen");
    }

    public void WinGame()
    {
        FinishGame("WinScreen");
    }

    public void ReplayLevel()
    {
        LoadScene(lastGameplayScene);
    }

    private void FinishGame(string sceneName)
    {
        if (isEnding)
            return;

        isEnding = true;
        lastGameplayScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Time.timeScale = 0f;
        StartCoroutine(ShowEndScreen(sceneName));
    }

    private System.Collections.IEnumerator ShowEndScreen(string sceneName)
    {
        yield return null;
        LoadScene(sceneName);
    }

    public void ChangeMenu()
    {
        if (isEnding)
            return;

        if (menuUI != null)
        {
            if (!menuUI.gameObject.activeSelf)
            {
                menuUI.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                menuUI.gameObject.SetActive(false);
                Time.timeScale = 1f;
            }
        }
    }

    public void SetMenuUI(MenuUI menuUI)
    {
        this.menuUI = menuUI;
    }
}

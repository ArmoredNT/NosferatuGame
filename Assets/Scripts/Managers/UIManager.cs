using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    
    MenuUI menuUI;
    
    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void LoadScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void ChangeMenu()
    {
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

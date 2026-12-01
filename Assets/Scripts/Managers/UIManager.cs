using System.Collections;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    
    [SerializeField, Min(1)] private int startingAct = 1;
    [SerializeField, Min(0.25f)] private float actCardDuration = 2.4f;
    [SerializeField, Range(0.1f, 2f)] private float actCardFade = 0.35f;

    private MenuUI menuUI;
    private int currentAct;
    private bool showingActCard;
    private bool isEnding;
    private static string lastGameplayScene = "GrayboxingV1";
    
    protected override void Awake()
    {
        base.Awake();
        currentAct = Mathf.Max(1, startingAct);
    }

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
        FinishGame("WinScreen", showNextAct: true);
    }

    public void ReplayLevel()
    {
        LoadScene(lastGameplayScene);
    }

    private void FinishGame(string sceneName, bool showNextAct = false)
    {
        if (isEnding)
            return;

        isEnding = true;
        lastGameplayScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Time.timeScale = 0f;
        StartCoroutine(ShowEndScreen(sceneName, showNextAct));
    }

    public IEnumerator ShowNextAct()
    {
        showingActCard = true;
        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        yield return FilmLeaderCountdown.PlayActCard(++currentAct, actCardDuration, actCardFade);
        showingActCard = false;
        if (!isEnding)
            Time.timeScale = previousTimeScale;
    }

    private IEnumerator ShowEndScreen(string sceneName, bool showNextAct)
    {
        yield return null;
        if (showNextAct)
            yield return ShowNextAct();
        LoadScene(sceneName);
    }

    public void ChangeMenu()
    {
        if (isEnding || showingActCard)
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

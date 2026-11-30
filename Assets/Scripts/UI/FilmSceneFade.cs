using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[AddComponentMenu("")]
public sealed class FilmSceneFade : MonoBehaviour
{
    public void LoadGame(string sceneName, Image curtain, float duration)
    {
        DontDestroyOnLoad(gameObject);
        StartCoroutine(LoadAndReveal(sceneName, curtain, duration));
    }

    private IEnumerator LoadAndReveal(string sceneName, Image curtain, float duration)
    {
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        foreach (Transform child in transform)
        {
            if (child != curtain.transform)
                child.gameObject.SetActive(false);
        }

        yield return null;
        yield return Fade(curtain, 0f, duration);
        Destroy(gameObject);
    }

    public static IEnumerator Fade(Image curtain, float targetAlpha, float duration)
    {
        float startingAlpha = curtain.color.a;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.SmoothStep(startingAlpha, targetAlpha, elapsed / duration);
            curtain.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        curtain.color = new Color(0f, 0f, 0f, targetAlpha);
    }
}

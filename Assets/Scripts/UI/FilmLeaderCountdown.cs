using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class FilmLeaderCountdown : MonoBehaviour
{
    [System.Serializable]
    private sealed class TitleCard
    {
        [TextArea] public string text = "Act 1";
        [Range(0.25f, 15f)] public float duration = 2f;
    }

    [SerializeField] private TitleCard[] titleCards = System.Array.Empty<TitleCard>();
    [SerializeField] private string gameScene;
    [SerializeField, Range(0.1f, 2f)] private float fadeDuration = 0.35f;

    private GameObject overlay;
    private bool loadingGame;
    private Sprite leaderSprite;
    private Texture2D leaderTexture;

    private void Awake() => GetComponent<Button>().onClick.AddListener(Play);

    private void Play()
    {
        if (isActiveAndEnabled && !loadingGame && overlay == null)
            StartCoroutine(CountDown());
    }

    private IEnumerator CountDown()
    {
        overlay = CreateOverlay("Film leader");

        Image background = AddGraphic<Image>("Background", overlay.transform, Vector2.zero);
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        background.color = new Color32(160, 154, 137, 255);

        Image leader = AddGraphic<Image>("Leader rings", overlay.transform, new Vector2(480f, 480f));
        leader.sprite = GetLeaderSprite();
        Image sweep = AddGraphic<Image>("Sweep", leader.transform, new Vector2(2f, 240f));
        sweep.rectTransform.pivot = new Vector2(0.5f, 0f);
        sweep.color = new Color32(88, 81, 67, 255);

        Text number = AddGraphic<Text>("Number", leader.transform, new Vector2(320f, 320f));
        number.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        number.fontSize = 235;
        number.fontStyle = FontStyle.Bold;
        number.alignment = TextAnchor.MiddleCenter;
        Color numberColor = new Color32(30, 25, 19, 255);
        number.color = numberColor;

        Image curtain = AddGraphic<Image>("Fade", overlay.transform, Vector2.zero);
        curtain.rectTransform.anchorMin = Vector2.zero;
        curtain.rectTransform.anchorMax = Vector2.one;
        curtain.color = Color.clear;
        background.gameObject.SetActive(false);
        leader.gameObject.SetActive(false);
        yield return FilmSceneFade.Fade(curtain, 1f, fadeDuration);

        background.gameObject.SetActive(true);
        leader.gameObject.SetActive(true);
        float start = Time.unscaledTime;
        float elapsed = 0f;
        number.text = "3";
        StartCoroutine(FilmSceneFade.Fade(curtain, 0f, fadeDuration));
        while (elapsed < 3f)
        {
            int second = Mathf.FloorToInt(elapsed);
            float turn = elapsed - second;
            float digitFade = Mathf.Min(fadeDuration, 0.2f);
            float fadeIn = second == 0 ? 1f : turn / digitFade;
            float fadeOut = second == 2 ? 1f : (1f - turn) / digitFade;
            numberColor.a = Mathf.SmoothStep(0f, 1f, Mathf.Min(fadeIn, fadeOut));
            number.color = numberColor;
            number.text = (3 - second).ToString();
            sweep.rectTransform.localEulerAngles = new Vector3(0f, 0f, -360f * turn);
            yield return null;
            elapsed = Time.unscaledTime - start;
        }

        yield return FilmSceneFade.Fade(curtain, 1f, fadeDuration);
        if (titleCards.Length > 0)
        {
            leader.gameObject.SetActive(false);
            Text title = CreateTitleCard(background, curtain);

            foreach (TitleCard card in titleCards)
            {
                yield return PresentTitle(title, curtain, card.text, card.duration, fadeDuration);
            }
        }

        if (Application.CanStreamedLevelBeLoaded(gameScene))
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            loadingGame = true;
            FilmSceneFade handoff = overlay.AddComponent<FilmSceneFade>();
            overlay = null;
            handoff.LoadGame(gameScene, curtain, fadeDuration);
            yield break;
        }
        Debug.LogError($"Cannot load game scene '{gameScene}'. Check the build scene list.", this);
        foreach (Transform child in overlay.transform)
        {
            if (child != curtain.transform)
                child.gameObject.SetActive(false);
        }
        yield return FilmSceneFade.Fade(curtain, 0f, fadeDuration);
        Destroy(overlay);
        overlay = null;
    }

    public static IEnumerator PlayActCard(int act, float duration, float fadeDuration)
    {
        GameObject root = CreateOverlay("Act card");
        Image background = AddGraphic<Image>("Background", root.transform, Vector2.zero);
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        background.gameObject.SetActive(false);

        Image curtain = AddGraphic<Image>("Fade", root.transform, Vector2.zero);
        curtain.rectTransform.anchorMin = Vector2.zero;
        curtain.rectTransform.anchorMax = Vector2.one;
        curtain.color = Color.clear;
        yield return FilmSceneFade.Fade(curtain, 1f, fadeDuration);

        background.gameObject.SetActive(true);
        Text title = CreateTitleCard(background, curtain);
        yield return PresentTitle(title, curtain, $"Act {act}", duration, fadeDuration);

        background.gameObject.SetActive(false);
        yield return FilmSceneFade.Fade(curtain, 0f, fadeDuration);
        Destroy(root);
    }

    private static GameObject CreateOverlay(string label)
    {
        GameObject root = new GameObject(label, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = short.MaxValue;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800f, 600f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
        return root;
    }

    private static Text CreateTitleCard(Image background, Image curtain)
    {
        background.color = new Color32(27, 23, 19, 255);
        Image frame = AddGraphic<Image>("Title card frame", background.transform, new Vector2(680f, 400f));
        frame.color = new Color32(174, 154, 118, 255);
        Image panel = AddGraphic<Image>("Title card panel", frame.transform, new Vector2(674f, 394f));
        panel.color = background.color;

        Text title = AddGraphic<Text>("Title card", panel.transform, new Vector2(580f, 300f));
        title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = new Color32(235, 219, 187, 255);
        title.resizeTextForBestFit = true;
        title.resizeTextMinSize = 16;
        title.resizeTextMaxSize = 76;
        title.fontSize = title.resizeTextMaxSize;
        curtain.transform.SetAsLastSibling();
        return title;
    }

    private static IEnumerator PresentTitle(Text title, Image curtain, string text, float duration, float fadeDuration)
    {
        title.text = text;
        yield return FilmSceneFade.Fade(curtain, 0f, fadeDuration);
        yield return new WaitForSecondsRealtime(duration);
        yield return FilmSceneFade.Fade(curtain, 1f, fadeDuration);
    }

    private static T AddGraphic<T>(string label, Transform parent, Vector2 size) where T : Graphic
    {
        GameObject element = new GameObject(label, typeof(RectTransform));
        element.transform.SetParent(parent, false);
        T graphic = element.AddComponent<T>();
        graphic.rectTransform.sizeDelta = size;
        return graphic;
    }

    private Sprite GetLeaderSprite()
    {
        if (leaderSprite != null)
            return leaderSprite;

        const int size = 480;
        Color32[] pixels = new Color32[size * size];
        Color32 ink = new Color32(74, 68, 57, 255);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - size / 2f;
                float dy = y + 0.5f - size / 2f;
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                if (Mathf.Abs(radius - 190f) < 1.5f || Mathf.Abs(radius - 210f) < 1.5f
                    || Mathf.Abs(dx) < 1f || Mathf.Abs(dy) < 1f)
                    pixels[y * size + x] = ink;
            }
        }

        leaderTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        leaderTexture.SetPixels32(pixels);
        leaderTexture.Apply(false, true);
        leaderSprite = Sprite.Create(leaderTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return leaderSprite;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (overlay != null)
        {
            overlay.SetActive(false);
            Destroy(overlay);
            overlay = null;
        }
    }

    private void OnDestroy()
    {
        Destroy(leaderSprite);
        Destroy(leaderTexture);
    }
}

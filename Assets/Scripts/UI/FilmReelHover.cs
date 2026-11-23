using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class FilmReelHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image film;
    [SerializeField] private RectTransform spine;
    [SerializeField, Min(0f)] private float pullDistance = 52f;
    [SerializeField, Min(0.01f)] private float duration = 0.3f;
    [SerializeField, Range(0f, 1f)] private float extendedSpineScale = 0.3f;
    [SerializeField, Range(0f, 1f)] private float spineCenter = 0.183f;

    private Button button;
    private Vector2 restingFilmPosition;
    private Vector2 restingSpinePosition;
    private Vector3 restingSpineScale;
    private Vector4 restingHitPadding;
    private float restingFill;
    private float progress;
    private bool pointerInside;

    private void Awake()
    {
        button = GetComponent<Button>();
        restingFilmPosition = film.rectTransform.anchoredPosition;
        restingSpinePosition = spine.anchoredPosition;
        restingSpineScale = spine.localScale;
        restingHitPadding = film.raycastPadding;
        restingFill = film.fillAmount;
    }

    public void OnPointerEnter(PointerEventData eventData) => pointerInside = true;

    public void OnPointerExit(PointerEventData eventData) => pointerInside = false;

    private void Update()
    {
        float target = pointerInside && button.isActiveAndEnabled && button.IsInteractable() ? 1f : 0f;
        if (progress == target)
            return;

        progress = Mathf.MoveTowards(progress, target, Time.unscaledDeltaTime / duration);
        UpdateReel();
    }

    private void OnDisable()
    {
        pointerInside = false;
        progress = 0f;
        UpdateReel();
    }

    private void UpdateReel()
    {
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
        float offset = pullDistance * easedProgress;
        film.rectTransform.anchoredPosition = restingFilmPosition + Vector2.right * offset;
        film.fillAmount = restingFill + offset / film.rectTransform.rect.width;

        Vector3 spineScale = restingSpineScale;
        spineScale.x *= Mathf.Lerp(1f, extendedSpineScale, easedProgress);
        spine.localScale = spineScale;

        
        float centerFromPivot = (spineCenter - spine.pivot.x) * spine.rect.width;
        spine.anchoredPosition = restingSpinePosition
            + Vector2.right * (centerFromPivot * (restingSpineScale.x - spineScale.x));
        
        Vector4 hitPadding = restingHitPadding;
        hitPadding.x -= offset;
        film.raycastPadding = hitPadding;
    }
}

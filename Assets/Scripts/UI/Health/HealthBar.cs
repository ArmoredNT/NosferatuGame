using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBar;

    [SerializeField] private float loopPoint;
    [SerializeField] private float loopSpeedPoint;

    private RectTransform rectTransform;
    private Vector2 startPoint;

    void Start()
    {
        rectTransform = healthBar.rectTransform;
        startPoint = rectTransform.anchoredPosition;
    }

    void Update()
    {
        Vector2 currentPos = rectTransform.anchoredPosition;
        
        currentPos.x += loopSpeedPoint * Time.deltaTime;
        
        if (currentPos.x > startPoint.x + loopPoint)
        {
            currentPos = new Vector2(startPoint.x, currentPos.y);
        }

        rectTransform.anchoredPosition = currentPos;
    }
}
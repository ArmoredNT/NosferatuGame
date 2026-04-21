using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBar;

    [SerializeField] private float loopPoint;
    [SerializeField] private float loopSpeedPoint;

    private RectTransform rectTransform;
    private Vector2 startPoint;

    private float startSpot = 5;
    float endSpot = -55;
    float currentSpot;

    void Start()
    {
        rectTransform = healthBar.rectTransform;
        startPoint = rectTransform.anchoredPosition;

        startSpot = currentSpot;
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

    public void ChangeHealth(float value)
    {
        
    }
}
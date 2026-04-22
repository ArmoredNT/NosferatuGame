using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBar;

    [SerializeField] private float loopPoint;
    [SerializeField] private float loopSpeedPoint;
    
    [SerializeField] private float travelDistance;

    private RectTransform rectTransform;
    private Vector2 startPoint;

    
    
    float currentSpot;

    void Start()
    {
        rectTransform = healthBar.rectTransform;
        startPoint = rectTransform.anchoredPosition;

        //startSpot = currentSpot;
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
        float l = Mathf.Lerp(travelDistance, 0, value);
        
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, startPoint.y - l);
    }
}
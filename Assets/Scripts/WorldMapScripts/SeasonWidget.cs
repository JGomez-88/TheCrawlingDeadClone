using UnityEngine;
using UnityEngine.UI;

public class SeasonWidget : MonoBehaviour
{
    public RectTransform seasonMarker; // The line that moves
    public RectTransform seasonWidget; // The UI container for the four seasons

    private float widgetWidth;
    private const int daysInMonth = 30; // Assuming each month has 30 days
    private const int winterMultiplier = 3; // Winter moves 3x faster

    void Start()
    {
        widgetWidth = seasonWidget.rect.width; // Get the total width of the widget
        UpdateSeasonWidget(); // Initial update
    }

    void Update()
    {
        widgetWidth = seasonWidget.rect.width;
        UpdateSeasonWidget();
    }

    void UpdateSeasonWidget()
    {
        float totalSeasons = 4;
        float seasonWidth = widgetWidth / totalSeasons;

        int currentMonth = GameManager.instance.currentMonth;
        int currentDay = GameManager.instance.currentDay;

        float seasonProgress = (currentDay - 1) / (float) daysInMonth;
        float xPosition = 0f;

        if (currentMonth <= 3) // spring
        {
            xPosition = seasonWidth * ((currentMonth - 1) + seasonProgress) / 3f;
        }
        else if (currentMonth <= 6) // summer
        {
            xPosition = seasonWidth * 1 + seasonWidth * ((currentMonth - 4) + seasonProgress) / 3f;
        }
        else if (currentMonth <= 9) // autumn
        {
            xPosition = seasonWidth * 2 + seasonWidth * ((currentMonth - 7) + seasonProgress) / 3f;
        }
        else if (currentMonth == 10) // winter, move 3 times faster cus of 1 month
        {
            float winterProgress = (currentDay - 1) / (float)(daysInMonth / winterMultiplier); 
            xPosition = seasonWidth * 3 + (seasonWidth / winterMultiplier) * winterProgress;
        }

        seasonMarker.anchoredPosition = new Vector2(xPosition, seasonMarker.anchoredPosition.y);
    }
}

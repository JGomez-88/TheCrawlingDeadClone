using TMPro;
using UnityEngine;

public class TimeDisplay : MonoBehaviour
{
    public TextMeshProUGUI textBox;
    public int currentTime;
    private int savedDays;
    [SerializeField] private float updateInterval = 0.5f; 
    private float lastUpdateTime;

    private string[] seasons = { "Spring", "Summer", "Fall", "Winter" }; 

    void Start()
    {
        textBox = GetComponentInChildren<TextMeshProUGUI>();

        GameManager.instance.currentMonth = 1; 
        GameManager.instance.currentDay = 1;
    }

    void Update()
    {
        if (Time.time - lastUpdateTime >= updateInterval)
        {
            lastUpdateTime = Time.time;
            currentTime = Mathf.FloorToInt(GlobalTimer.Instance.timeElapsed);
            int currentDays = currentTime; 

            if (currentDays > savedDays)
            {
                GameManager.instance.currentDay++;
                savedDays = currentDays;

                if (GameManager.instance.currentDay > 30) 
                {
                    GameManager.instance.currentMonth++;
                    GameManager.instance.currentDay = 1;
                }
            }

            int seasonIndex = (GameManager.instance.currentMonth - 1) / 3; 
            int monthInSeason = ((GameManager.instance.currentMonth - 1) % 3) + 1; 

            string seasonName = seasons[seasonIndex];

            textBox.text = $"{seasonName} {monthInSeason}, Day {GameManager.instance.currentDay}";
        }
    }
}

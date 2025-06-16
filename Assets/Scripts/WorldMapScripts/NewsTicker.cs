using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using Newtonsoft.Json;

public class NewsTicker : MonoBehaviour
{
    public float scrollSpeed = 100f;
    private RectTransform rectTransform;
    private float startX;
    private float endX;

    public TMP_Text newsText;

    [System.Serializable]
    public class NewsContainer
    {
        public List<string> early_game_1;
        public List<string> early_game_2;
        public Dictionary<string, List<string>> mid_game;
        public List<string> late_game_win;
        public List<string> late_game_loss;
        public Dictionary<string, List<string>> special_events;
    }

    private Dictionary<string, List<string>> newsData;

    private NewsContainer newsContainer;
    private string currentCategory = "early_game_1";
    private int currentNewsIndex = 0;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        // Store initial positions
        startX = rectTransform.anchoredPosition.x;
        endX = -rectTransform.rect.width;

        LoadNewsFromJSON();
    }

    void Update()
    {
        if (!GlobalTimer.Instance.isPaused) {
            rectTransform.anchoredPosition += Vector2.left * scrollSpeed * Time.deltaTime;

            // reset once text is off screen
            if (rectTransform.anchoredPosition.x <= endX)
            {
                rectTransform.anchoredPosition = new Vector2(startX, rectTransform.anchoredPosition.y);
                UpdateNewsCategory();
                SetNextNews();
            }
        }
    }

    void LoadNewsFromJSON()
    {
        string path = Application.streamingAssetsPath + "/news.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            newsContainer = JsonConvert.DeserializeObject<NewsContainer>(json);
        }
        else
        {
            Debug.LogError("news json file not found");
        }
    }

    /*
    string CheckSpecialEvents()
    {

    }
    */

    void UpdateNewsCategory()
    {
        int month = GameManager.instance.currentMonth;

        /*
        // Check for special events first
        string specialEvent = CheckSpecialEvents();
        if (!string.IsNullOrEmpty(specialEvent))
        {
            currentCategory = specialEvent;
            return;
        }
        */

        if (month == 1)
        {
            currentCategory = "early_game_1";
        }
        else if (month == 2 || month == 3)
        {
            currentCategory = "early_game_2";
        }
        // late game win/loss
        else if (month > 10)
        {
            float waspPerformance = GameManager.instance.maxHostCount / GameManager.instance.currentHostCount;
            if (waspPerformance >= 0.95f)
            {
                currentCategory = "late_game_win";
            }
            else if (waspPerformance <= 0.65f)
            {
                currentCategory = "late_game_loss";
            }
        }
        else
        {
            // Determine if the wasps are performing well or poorly
            float waspPerformance = GameManager.instance.maxHostCount / GameManager.instance.currentHostCount;
            if (waspPerformance >= 0.7f)
            {
                currentCategory = "mid_game_good";
            }
            else if (waspPerformance <= 0.3f)
            {
                currentCategory = "mid_game_bad";
            }
            else
            {
                currentCategory = "mid_game";
            }
        }
    }

    void SetNextNews()
    {
        List<string> newsList = GetNewsList();

        if (newsList != null && newsList.Count > 0)
        {
            newsText.text = newsList[currentNewsIndex];
            currentNewsIndex = (currentNewsIndex + 1) % newsList.Count;
        }
    }

    List<string> GetNewsList()
    {
        if (newsContainer == null) return null;

        if (currentCategory == "early_game_1") return newsContainer.early_game_1;
        if (currentCategory == "early_game_2") return newsContainer.early_game_2;
        if (currentCategory == "late_game_win") return newsContainer.late_game_win;
        if (currentCategory == "late_game_loss") return newsContainer.late_game_loss;
        if (currentCategory.StartsWith("mid_game"))
        {
            List<string> combined = new List<string>();

            // Always add general news
            if (newsContainer.mid_game.ContainsKey("general"))
            {
                combined.AddRange(newsContainer.mid_game["general"]);
            }

            // Add performance-based news if applicable
            if (currentCategory == "mid_game_good" && newsContainer.mid_game.ContainsKey("good_performance"))
            {
                combined.AddRange(newsContainer.mid_game["good_performance"]);
            }
            else if (currentCategory == "mid_game_bad" && newsContainer.mid_game.ContainsKey("bad_performance"))
            {
                combined.AddRange(newsContainer.mid_game["bad_performance"]);
            }

            return combined;
        }

        return null;
    }
}


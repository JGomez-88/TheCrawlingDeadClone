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
    }

    private Dictionary<string, List<string>> newsData;

    private NewsContainer newsContainer;
    private string currentCategory = "early_game_1";
    private string lastUsedCategory = "";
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

    void UpdateNewsCategory()
    {
        int month = GameManager.instance.currentMonth;
        // Note: Wasp performance is the percentage of hosts already killed

        if (month == 1)
        {
            currentCategory = "early_game_1";
        }
        else if (month == 2 || month == 3)
        {
            currentCategory = "early_game_2";
        }
        else// Months 4-10 require adaptable news feed
        {
            float waspPerformance = 1f - ((float)GameManager.instance.currentHostCount / GameManager.instance.maxHostCount);

            if (month >= 4 && month <= 6)
            {
                if (waspPerformance >= 0.15f)
                {
                    currentCategory = "mid_game_good";
                    Debug.Log("News- Ahead of Schedule");
                }
                else if (waspPerformance <= 0.04f)
                {
                    currentCategory = "mid_game_bad";
                    Debug.Log("News- Behind Schedule");
                }
                else
                    currentCategory = "mid_game";
            }
            else if (month >= 7 && month <= 9)
            {
                if (waspPerformance >= 0.5f)
                {
                    currentCategory = "mid_game_good";
                    Debug.Log("News- Ahead of Schedule");
                }
                else if (waspPerformance <= 0.15f)
                {
                    currentCategory = "mid_game_bad";
                    Debug.Log("News- Behind Schedule");
                }
                else
                    currentCategory = "mid_game";
            }
            else//Month 10
            {
                if (waspPerformance >= 0.94f)
                    currentCategory = "late_game_win";
                else if (waspPerformance <= 0.69f)
                    currentCategory = "late_game_loss";
            }
        }
    }

    void SetNextNews()
    {
        List<string> newsList = GetNewsList();

        if (newsList == null || newsList.Count == 0)
        {
            newsText.text = "";
            currentNewsIndex = 0;
            return;
        }

        // Reset index only if the category actually changed
        if (currentCategory != lastUsedCategory)
        {
            currentNewsIndex = 0;
            lastUsedCategory = currentCategory;
        }

        // Prevent index out of bounds
        currentNewsIndex = currentNewsIndex % newsList.Count;

        newsText.text = newsList[currentNewsIndex];
        currentNewsIndex = (currentNewsIndex + 1) % newsList.Count;
    }

    List<string> GetNewsList()
    {
        if (newsContainer == null) return null;

        if (currentCategory == "early_game_1") return newsContainer.early_game_1;
        if (currentCategory == "early_game_2") return newsContainer.early_game_2;
        if (currentCategory == "late_game_win") return newsContainer.late_game_win;
        if (currentCategory == "late_game_loss") return newsContainer.late_game_loss;
        if (currentCategory == "mid_game")
        {
            if (newsContainer.mid_game.ContainsKey("general"))
                return newsContainer.mid_game["general"];
        }
        else if (currentCategory == "mid_game_good")
        {
            if (newsContainer.mid_game.ContainsKey("good_performance"))
                return newsContainer.mid_game["good_performance"];
        }
        else if (currentCategory == "mid_game_bad")
        {
            if (newsContainer.mid_game.ContainsKey("bad_performance"))
                return newsContainer.mid_game["bad_performance"];
        }

        return null;
    }
}



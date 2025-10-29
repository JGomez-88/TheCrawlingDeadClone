using UnityEngine;
using System;
using System.Collections.Generic;


public class HighScoreManager : MonoBehaviour
{
    [SerializeField] private GameObject[] highScorePopups = new GameObject[6];
    // Minigame keys**: "LarvaeLunge", "EctoparasiticFrenzy", "CrackChitin", "VirusInvaders", "InsideOut", "ArachnidAdventure"

    // Main function called after each minigame to update score stats
    public void NewScoreHandler(string minigameName, int newScore)
    {
        string diff = GlobalSettings.difficulty.ToString();
        TrySetHighScore(minigameName, diff, newScore);
        AddScoreToAverage(minigameName, diff, newScore);
        AddToGamesPlayed(minigameName, diff);
    }

    // Save a new score only if it's higher than the best one
    public void TrySetHighScore(string minigameName, string difficulty, int newScore)
    {
        string key = $"HighScore_{minigameName}_{difficulty}";

        int currentBest = PlayerPrefs.GetInt(key, 0); // Default to 0 if not found
        if (newScore > currentBest)
        {
            PlayerPrefs.SetInt(key, newScore);
            PlayerPrefs.Save();
            foreach (GameObject obj in highScorePopups)
            {
                obj.SetActive(true);
            }
            Debug.Log($"New high score for {minigameName}: {newScore}. On {difficulty}");
        }
    }

    // Saves a new fastest victory time if its less than the best one
    public void TrySetFastestTime(float time, string difficulty)
    {
        float oldBest = PlayerPrefs.GetFloat($"FastestTime_{difficulty}", float.MaxValue);
        if (time < oldBest)
        {
            PlayerPrefs.SetFloat($"FastestTime_{difficulty}", time);
            PlayerPrefs.Save();
        }
    }

    // Saves a new earliest day if it is earlier than the best one
    public void TrySetEarliestDay(int month, int day, string difficulty)
    {
        string key = $"EarliestDay_{difficulty}";
        string oldBest = PlayerPrefs.GetString(key, "None");
        string newFinish = GetReadableDate(month, day);
        if (IsEarlier(newFinish, oldBest))
        {
            PlayerPrefs.SetString($"EarliestDay_{difficulty}", newFinish);
            PlayerPrefs.Save();
        }
    }

    // Calculates new average score taking the new one into consideration
    public void AddScoreToAverage(string minigameName, string difficulty, int newScore)
    {
        string key = $"AverageScore_{minigameName}_{difficulty}";
        string key2 = $"TimesPlayed_{minigameName}_{difficulty}";
        int currentAvg = PlayerPrefs.GetInt(key, 0);
        int tp = PlayerPrefs.GetInt(key2, 0);

        int newAverage = (currentAvg * tp + newScore) / (tp + 1);

        PlayerPrefs.SetInt(key, newAverage);
        PlayerPrefs.Save();
    }

    // Increases number of times won for a certain difficulty
    public void IncrementTimesWon(string difficulty)
    {
        int timesWon = PlayerPrefs.GetInt($"TimesWon_{difficulty}", 0);
        PlayerPrefs.SetInt($"TimesWon_{difficulty}", timesWon+1);
        PlayerPrefs.Save();
    }

    // Retrieve the best score for a certain difficulty
    public int GetHighScore(string minigameName, string difficulty)
    {
        string key = $"HighScore_{minigameName}_{difficulty}";
        return PlayerPrefs.GetInt(key, 0);
    }

    // Returns the saved average score for a certain difficulty
    public int GetAvgScore(string minigameName, string difficulty)
    {
        string key = $"AverageScore_{minigameName}_{difficulty}";
        return PlayerPrefs.GetInt(key, 0);
    }

    // Returns the overall best score for a minigame
    public int GetOverallHighScore(string minigameName)
    {
        int easyScore = PlayerPrefs.GetInt($"HighScore_{minigameName}_Easy", 0);
        int normalScore = PlayerPrefs.GetInt($"HighScore_{minigameName}_Normal", 0);
        int hardScore = PlayerPrefs.GetInt($"HighScore_{minigameName}_Hard", 0);
        return Mathf.Max(hardScore, Mathf.Max(easyScore, normalScore));
    }

    // Returns the overall average score for a minigame
    public int GetOverallAvgScore(string minigameName)
    {
        int easyScore = PlayerPrefs.GetInt($"AverageScore_{minigameName}_Easy", 0);
        int normalScore = PlayerPrefs.GetInt($"AverageScore_{minigameName}_Normal", 0);
        int hardScore = PlayerPrefs.GetInt($"AverageScore_{minigameName}_Hard", 0);
        int easyGames = PlayerPrefs.GetInt($"TimesPlayed_{minigameName}_Easy", 0);
        int normalGames = PlayerPrefs.GetInt($"TimesPlayed_{minigameName}_Normal", 0);
        int hardGames = PlayerPrefs.GetInt($"TimesPlayed_{minigameName}_Hard", 0);
        // Prevent division by zero
        if (easyGames + normalGames + hardGames == 0)
            return 0;

        return Mathf.RoundToInt((easyScore * easyGames + normalScore * normalGames + hardScore * hardGames) / (float)(easyGames + normalGames + hardGames));
    }

    // Increments the amount of games played for a specific minigame,difficulty combo
    public void AddToGamesPlayed(string minigameName, string difficulty)
    {
        string key = $"TimesPlayed_{minigameName}_{difficulty}";
        int gamesPlayed = PlayerPrefs.GetInt(key, 0);
        PlayerPrefs.SetInt(key, gamesPlayed + 1);
        PlayerPrefs.Save();
    }

    // Get methods for the bottom three statistics
    public string GetFastestTime(string difficulty)
    {
        string key = $"FastestTime_{difficulty}";
        float t = PlayerPrefs.GetFloat(key, float.MaxValue);
        if (t == float.MaxValue)//No fastest time has been set
        {
            return "None";
        }
        else
        {
            return FormatTimeFriendly(t);
        }
    }
    public string GetEarliestDay(string difficulty)
    {
        string key = $"EarliestDay_{difficulty}";
        return PlayerPrefs.GetString(key, "None");
    }
    public int GetTimesWon(string difficulty)
    {
        string key = $"TimesWon_{difficulty}";
        return PlayerPrefs.GetInt(key, 0);
    }
    public string GetOverallFastestTime()
    {
        float t1 = PlayerPrefs.GetFloat($"FastestTime_Easy", float.MaxValue);
        float t2 = PlayerPrefs.GetFloat($"FastestTime_Normal", float.MaxValue);
        float t3 = PlayerPrefs.GetFloat($"FastestTime_Hard", float.MaxValue);

        float lowestTime = Mathf.Min(t1, Mathf.Min(t2, t3));
        if (lowestTime == float.MaxValue)//No fastest time has been set
        {
            return "None";
        }
        else
        {
            return FormatTimeFriendly(lowestTime);
        }
    }
    public string GetOverallEarliestDay()
    {
        string s1 = PlayerPrefs.GetString($"EarliestDay_Easy", "None");
        string s2 = PlayerPrefs.GetString($"EarliestDay_Normal", "None");
        string s3 = PlayerPrefs.GetString($"EarliestDay_Hard", "None");
        if (IsEarlier(s1, s2))
        {
            if (IsEarlier(s1, s3))
                return s1;
            return s3;
        }
        else
        {
            if (IsEarlier(s2, s3))
                return s2;
            return s3;
        }
    }
    public int GetOverallTimesWon()
    {
        int n1 = PlayerPrefs.GetInt($"TimesWon_Easy", 0);
        int n2 = PlayerPrefs.GetInt($"TimesWon_Normal", 0);
        int n3 = PlayerPrefs.GetInt($"TimesWon_Hard", 0);
        return n1 + n2 + n3;
    }

    // Disable all high score popups (ran on every minigame launch)
    public void resetHighScorePopups()
    {
        foreach (GameObject obj in highScorePopups)
        {
            obj.SetActive(false);
        }
    }

    // Formats time into a friendly, readable format
    private static string FormatTimeFriendly(float seconds)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
        int totalHours = (int)timeSpan.TotalHours;
        int minutes = timeSpan.Minutes;
        int sec = timeSpan.Seconds;

        List<string> parts = new List<string>();

        if (totalHours > 0)
            parts.Add($"{totalHours}h");
        if (minutes > 0 || totalHours > 0)
            parts.Add($"{minutes:D2}m");

        parts.Add($"{sec:D2}s");

        return string.Join(" ", parts);
    }

    // Formats the date into a readable format
    public static string GetReadableDate(int month, int day)
    {
        string[] seasons = { "Spring", "Summer", "Fall", "Winter" };

        month = month - 1;
        int seasonIndex = month / 3;
        string season = seasons[seasonIndex];

        int seasonMonthNumber = (month % 3) + 1;

        return $"{season} {seasonMonthNumber}, Day {day}";
    }

    public static bool IsEarlier(string a, string b)
    {
        if (a == "None")
            return false;

        int dayA = GetDayIndex(a);
        int dayB = GetDayIndex(b);
        return dayA < dayB;
    }

    private static int GetDayIndex(string dateStr)
    {
        string[] seasons = { "Spring", "Summer", "Fall", "Winter" };

        string[] parts = dateStr.Split(new[] { ", Day " }, StringSplitOptions.None);
        if (parts.Length != 2) return int.MaxValue;

        string[] seasonParts = parts[0].Trim().Split(' ');
        if (seasonParts.Length != 2) return int.MaxValue;

        string season = seasonParts[0];
        if (!int.TryParse(seasonParts[1], out int seasonMonth)) return int.MaxValue;
        if (!int.TryParse(parts[1], out int day)) return int.MaxValue;

        int seasonIndex = Array.IndexOf(seasons, season);
        if (seasonIndex == -1) return int.MaxValue;

        // Adjust for 1-based months: (Spring 1 = 1) → adjusted to 0 internally
        int month = seasonIndex * 3 + (seasonMonth - 1);
        int totalDayIndex = month * 30 + (day - 1);

        return totalDayIndex;
    }
}

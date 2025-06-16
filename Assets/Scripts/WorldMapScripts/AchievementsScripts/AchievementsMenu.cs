using UnityEngine;
using TMPro;

public class AchievementsMenu : MonoBehaviour
{
    public Transform contentPanel;
    public GameObject achievementPrefab;
    public Achievement[] achievements;
    [SerializeField] private TextMeshProUGUI completionText;

    public void PopulateAchievements()
    {
        foreach (Transform child in contentPanel)
            Destroy(child.gameObject); // Clear old entries

        int unlockedCount = 0;
        foreach (var achievement in achievements)
        {
            GameObject obj = Instantiate(achievementPrefab, contentPanel);
            bool isUnlocked = PlayerPrefs.GetInt("Achievement_" + achievement.name, 0) == 1;
            if (isUnlocked)
                unlockedCount++;
            obj.GetComponent<AchievementItemUI>().Setup(achievement, isUnlocked);
        }
        completionText.text = $"Achievements Unlocked {unlockedCount}/{achievements.Length}     {(int)((float)unlockedCount/(float)achievements.Length*100f)}% Complete";
    }
}

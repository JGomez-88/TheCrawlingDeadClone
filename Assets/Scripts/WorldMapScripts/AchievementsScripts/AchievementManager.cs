using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance;
    public Dictionary<Achievement, bool> achievements = new();
    [SerializeField] private AchievementsMenu achievementsMenu;
    public GameObject popupPrefab;
    public Transform popupParent;
    private AudioManager audioManager;
    private Queue<Achievement> popupQueue = new Queue<Achievement>();
    private bool isShowingPopup = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LoadAllAchievements();
            audioManager = FindObjectOfType<AudioManager>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Called in awake(), loads achievements from folder "Resources/Achievements"
    private void LoadAllAchievements()
    {
        Achievement[] all = Resources.LoadAll<Achievement>("Achievements");
        foreach (Achievement achievement in all)
        {
            bool isUnlocked = PlayerPrefs.GetInt("Achievement_" + achievement.name, 0) == 1;
            achievements[achievement] = isUnlocked;
        }
    }

    // Unlocks achievement and saves to player prefs
    public void UnlockAchievement(Achievement achievement)
    {
        if (!IsUnlocked(achievement))
        {
            // Notification
            popupQueue.Enqueue(achievement);
            if (!isShowingPopup)
                StartCoroutine(HandlePopupQueue());

            achievements[achievement] = true;
            PlayerPrefs.SetInt("Achievement_" + achievement.name, 1);
            PlayerPrefs.Save();
            Debug.Log("Unlocked achievement: " + achievement.name);
            achievementsMenu.PopulateAchievements(); // Updates UI
        }
        MasterOfMinigamesCheck();
    }

    // Checks if achievement is unlocked: true for yes, false for no
    public bool IsUnlocked(Achievement achievement)
    {
        return PlayerPrefs.GetInt("Achievement_" + achievement.name, 0) == 1;
    }

    // Unlocks achievement based on display name, NOT resource name
    public void UnlockAchievementByName(string name)
    {
        Achievement a = GetAchievementByName(name);
        if (a != null)
            UnlockAchievement(a);
    }
    // Finds achievement by the display name
    public Achievement GetAchievementByName(string name)
    {
        foreach (var pair in achievements)
        {
            if (pair.Key.achievementName == name)
                return pair.Key;
        }
        Debug.LogWarning("Achievement not found with name: " + name);
        return null;
    }

    // Checks if all six minigame score achievements are unlocked
    private void MasterOfMinigamesCheck()
    {
        if (IsUnlocked(GetAchievementByName("Master of Minigames")))
            return;

        bool allUnlocked = IsUnlocked(GetAchievementByName("Flawless Precision")) &&
                            IsUnlocked(GetAchievementByName("Ultimate Accuracy")) &&
                            //IsUnlocked(GetAchievementByName("High Speed")) &&
                            IsUnlocked(GetAchievementByName("Internal Expert")) &&
                            IsUnlocked(GetAchievementByName("Scoring Frenzy")) &&
                            IsUnlocked(GetAchievementByName("Impeccable Invasion"));
        if (allUnlocked)
        {
            UnlockAchievementByName("Master of Minigames");
        }
    }

    // Achievement popup handler
    private IEnumerator HandlePopupQueue()
    {
        isShowingPopup = true;

        while (popupQueue.Count > 0)
        {
            Achievement current = popupQueue.Dequeue();

            GameObject popup = Instantiate(popupPrefab, popupParent);
            popup.GetComponent<AchievementPopupUI>().Setup(current);

            CanvasGroup cg = popup.GetComponent<CanvasGroup>();
            cg.alpha = 0;

            audioManager.PlayAchievementSound();
            float t = 0;

            // Fade in
            while (t < 1f)
            {
                t += Time.deltaTime * 3f;
                cg.alpha = Mathf.Clamp01(t);
                yield return null;
            }

            yield return new WaitForSeconds(4f); // stay visible

            // Fade out
            t = 4f;
            while (t > 0f)
            {
                t -= Time.deltaTime * 3f;
                cg.alpha = Mathf.Clamp01(t);
                yield return null;
            }

            Destroy(popup);
        }

        isShowingPopup = false;
    }
}
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndManager : MonoBehaviour
{
    public static GameEndManager instance;
    public VariantManager variantManager;
    public List<Trait> baseTraits = new List<Trait>();
    public GameObject scrollViewContent;
    public int sceneLoad = 2;
    public int genomePointsMin = 1500;
    public GameObject LoadGameOverSceneAnimationObj;
    private bool hasRun = false; // Detects when game ends

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();
        scrollViewContent = GameObject.Find("VariantTrackerContent").gameObject;
        if (variantManager == null)
        {
            Debug.LogError("Could not find Variant Manager");
        }
    }

    public void DeleteSave()
    {
        SerializationManager.DeleteSave(Application.persistentDataPath + "/saves/cSave.save");
    }

    private void Update()
    {
        // If win or lose, switch to game end screen
        // Win
        if (GameManager.instance.currentHostCount <= 0 && !hasRun)
        {
            // Unlock achievement based on difficulty
            // Also, save the amount of time it took to win - for stats page
            if (GlobalSettings.difficulty == GameDifficulty.Easy)
            {
                AchievementManager.Instance.UnlockAchievementByName("Protector of Stormveil");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().TrySetFastestTime(Time.timeSinceLevelLoad, "Easy");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().TrySetEarliestDay(GameManager.instance.currentMonth, GameManager.instance.currentDay, "Easy");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().IncrementTimesWon("Easy");
            }
            else if (GlobalSettings.difficulty == GameDifficulty.Hard)
            {
                AchievementManager.Instance.UnlockAchievementByName("Legend of Stormveil");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().TrySetFastestTime(Time.timeSinceLevelLoad, "Hard");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().TrySetEarliestDay(GameManager.instance.currentMonth, GameManager.instance.currentDay, "Hard");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().IncrementTimesWon("Hard");
            }
            else // Normal difficulty
            {
                AchievementManager.Instance.UnlockAchievementByName("Saviour of Stormveil");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().TrySetFastestTime(Time.timeSinceLevelLoad, "Normal");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().TrySetEarliestDay(GameManager.instance.currentMonth, GameManager.instance.currentDay, "Normal");
                GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>().IncrementTimesWon("Normal");
            }
            DeleteSave();
            LoadGameOverSceneAnimationObj.SetActive(true);
            hasRun = true; // Prevents it from running many times
        }
        // Lose by winter arriving
        else if (GameManager.instance.currentMonth >= 11)
        {
            DeleteSave();
            LoadGameOverSceneAnimationObj.SetActive(true);
            FindObjectOfType<EventsManager>().ColdEffect(true);
        }
        // Lose by running out of Genome Points
        else if (!baseTraits.Any(x => x.status == TraitStatus.Purchased) && GameManager.instance.genomePoints < genomePointsMin && scrollViewContent.transform.childCount <= 0 && GameManager.instance.currentMonth > 1)
        {
            DeleteSave();
            GameManager.instance.noVariantsLeft = true;
            AchievementManager.Instance.UnlockAchievementByName("You're Fired"); // Achievement
            LoadGameOverSceneAnimationObj.SetActive(true);
        }
    }
}

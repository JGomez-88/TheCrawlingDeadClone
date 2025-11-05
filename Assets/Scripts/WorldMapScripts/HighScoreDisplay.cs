using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HighScoreDisplay : MonoBehaviour
{
    private HighScoreManager highScoreManager;
    [SerializeField] private TextMeshProUGUI ll;
    [SerializeField] private TextMeshProUGUI ef;
    [SerializeField] private TextMeshProUGUI cc;
    [SerializeField] private TextMeshProUGUI vi;
    [SerializeField] private TextMeshProUGUI io;
    [SerializeField] private TextMeshProUGUI aa;

    [SerializeField] private TextMeshProUGUI llAVG;
    [SerializeField] private TextMeshProUGUI efAVG;
    [SerializeField] private TextMeshProUGUI ccAVG;
    [SerializeField] private TextMeshProUGUI viAVG;
    [SerializeField] private TextMeshProUGUI ioAVG;
    [SerializeField] private TextMeshProUGUI aaAVG;
    [SerializeField] private TextMeshProUGUI fastestTime;
    [SerializeField] private TextMeshProUGUI earliestDay;
    [SerializeField] private TextMeshProUGUI timesWon;
    [SerializeField] private TMP_Dropdown difficultyDropdown;
    private string diff;

    void Awake()
    {
        highScoreManager = FindObjectOfType<HighScoreManager>();
    }
    void Start()
    {
        difficultyDropdown.onValueChanged.AddListener(OnDifficultyChanged);

        if (GlobalSettings.difficulty == GameDifficulty.Easy)
        {
            difficultyDropdown.value = 1;
            diff = "Easy";
        }
        else if (GlobalSettings.difficulty == GameDifficulty.Normal)
        {
            difficultyDropdown.value = 2;
            diff = "Normal";
        }
        else
        {
            difficultyDropdown.value = 3;
            diff = "Hard";
        }
        difficultyDropdown.RefreshShownValue(); // Force update
    }

    // Updates all values on the high scores page on each open
    public void PopulateHighScores()
    {
        // Calls overall function if "Overall" is selected
        if (difficultyDropdown.value == 0)
        {
            CalculateOverallScores();
            return;
        }

        ll.text = highScoreManager.GetHighScore("LarvaeLunge", diff).ToString();
        ef.text = highScoreManager.GetHighScore("EctoparasiticFrenzy", diff).ToString();
        cc.text = highScoreManager.GetHighScore("CrackChitin", diff).ToString();
        vi.text = highScoreManager.GetHighScore("VirusInvaders", diff).ToString();
        io.text = highScoreManager.GetHighScore("InsideOut", diff).ToString();
        aa.text = highScoreManager.GetHighScore("ArachnidAdventure", diff).ToString();

        llAVG.text = highScoreManager.GetAvgScore("LarvaeLunge", diff).ToString();
        efAVG.text = highScoreManager.GetAvgScore("EctoparasiticFrenzy", diff).ToString();
        ccAVG.text = highScoreManager.GetAvgScore("CrackChitin", diff).ToString();
        viAVG.text = highScoreManager.GetAvgScore("VirusInvaders", diff).ToString();
        ioAVG.text = highScoreManager.GetAvgScore("InsideOut", diff).ToString();
        aaAVG.text = highScoreManager.GetAvgScore("ArachnidAdventure", diff).ToString();

        fastestTime.text = highScoreManager.GetFastestTime(diff);
        earliestDay.text = highScoreManager.GetEarliestDay(diff);
        timesWon.text = highScoreManager.GetTimesWon(diff).ToString();
    }

    // Calculates and populates fields with overall best values
    private void CalculateOverallScores()
    {
        ll.text = highScoreManager.GetOverallHighScore("LarvaeLunge").ToString();
        ef.text = highScoreManager.GetOverallHighScore("EctoparasiticFrenzy").ToString();
        cc.text = highScoreManager.GetOverallHighScore("CrackChitin").ToString();
        vi.text = highScoreManager.GetOverallHighScore("VirusInvaders").ToString();
        io.text = highScoreManager.GetOverallHighScore("InsideOut").ToString();
        aa.text = highScoreManager.GetOverallHighScore("ArachnidAdventure").ToString();

        llAVG.text = highScoreManager.GetOverallAvgScore("LarvaeLunge").ToString();
        efAVG.text = highScoreManager.GetOverallAvgScore("EctoparasiticFrenzy").ToString();
        ccAVG.text = highScoreManager.GetOverallAvgScore("CrackChitin").ToString();
        viAVG.text = highScoreManager.GetOverallAvgScore("VirusInvaders").ToString();
        ioAVG.text = highScoreManager.GetOverallAvgScore("InsideOut").ToString();
        aaAVG.text = highScoreManager.GetOverallAvgScore("ArachnidAdventure").ToString();

        fastestTime.text = highScoreManager.GetOverallFastestTime();
        earliestDay.text = highScoreManager.GetOverallEarliestDay();
        timesWon.text = highScoreManager.GetOverallTimesWon().ToString();
    }

    // Detects when the dropdown option is changed, and updates table with new values
    private void OnDifficultyChanged(int index)
    {
        if (index == 0)//Overall
        {
            difficultyDropdown.captionText.color = new Color(0.566f, 0.382f, 1f, 1f);
            CalculateOverallScores();
        }
        else if (index == 1)//Easy Mode
        {
            difficultyDropdown.captionText.color = new Color(0.110f, 0.8f, 0.126f, 1f);
            diff = "Easy";
            PopulateHighScores();
        }
        else if (index == 2)//Normal Mode
        {
            difficultyDropdown.captionText.color = new Color(0.802f, 0.778f, 0.110f, 1f);
            diff = "Normal";
            PopulateHighScores();
        }
        else//Hard Mode
        {
            difficultyDropdown.captionText.color = new Color(1f, 0.184f, 0.255f, 1f);
            diff = "Hard";
            PopulateHighScores();
        }
    }
}

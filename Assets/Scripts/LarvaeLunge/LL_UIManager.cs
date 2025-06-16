using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading;

public class LL_UIManager : MonoBehaviour
{
    public GameObject miniGame;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI scoreNum;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI timerNum;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI genomePointText;
    public TextMeshProUGUI missedText;
    public TextMeshProUGUI introductionText;
    public GameObject ScentTracking_Off;
    public GameObject ScentTracking_On;
    public GameObject Vibrational_Off;
    public GameObject Vibrational_On;
    public GameObject startScreenPanel;
    public GameObject endScreenPanel;
    public AudioSource musicAudioSource;
    public AudioSource lungeAudioSource;
    public AudioSource infectAudioSource;
    public AudioSource clickAudioSource;
    public Animator waspAnimator;
    public Variant variant;
    public LL_GameManager gameManager;

    private int score = 0;
    private int genomePointsEarned = 0;
    private float timeLeft = 25f;
    private bool isGameActive = false;
    public bool hasScentTrackingTrait = false;
    public bool hasVibrationalTrait = false;
    private int numMissed = 0;

    public bool IsDevWorking = false; // SET TO FALSE WHEN DONE EDITING!!!!!!!!!!

    private void OnEnable()
    {
        if (IsDevWorking == false) {
            variant = MiniGameHandler.instance.variant;
            IntroductionTextHandler();
        }
        if (musicAudioSource != null && musicAudioSource.isActiveAndEnabled)
        {
            musicAudioSource.Play();
        }
    }

    void Start()
    {
        startScreenPanel.SetActive(true);
        endScreenPanel.SetActive(false);

        scoreNum.text = "0";
        timerNum.text = timeLeft.ToString();
    }

    void Update()
    {
        if (isGameActive && timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timerNum.text = Mathf.CeilToInt(timeLeft).ToString();
        }
        else if (isGameActive && timeLeft <= 0)
        {
            EndGame();
        }
    }

    private void ShowGameInfo()
    {
        scoreText.gameObject.SetActive(true);
        scoreNum.gameObject.SetActive(true);
        timerText.gameObject.SetActive(true);
        timerNum.gameObject.SetActive(true);
    }

    private void HideGameInfo()
    {
        scoreText.gameObject.SetActive(false);
        scoreNum.gameObject.SetActive(false);
        timerText.gameObject.SetActive(false);
        timerNum.gameObject.SetActive(false);
    }

    public void AddScore()
    {
        score++;
        scoreNum.text = score.ToString();
        genomePointsEarned += 200;

    }
    // 1 = Slow, 2 = Normal, 3 = Fast
    public void SetSwaySpeed(float speed)
    {
        LL_OvipositorController ovipositor = FindObjectOfType<LL_OvipositorController>();
        if (ovipositor != null)
        {
            ovipositor.swaySpeed = speed;
        }
    }

    public void ShowGame()
    {
        miniGame.SetActive(true);
    }

    public void StartGame()
    {
        if (hasScentTrackingTrait == true)
        {
            timeLeft = 30f;
        }

        // Difficulty adjustments
        GameDifficulty difficulty = GlobalSettings.difficulty;
        float newSwaySpeed = 2f;
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                newSwaySpeed = 1f;
                break;
            case GameDifficulty.Normal:
                newSwaySpeed = 2f;
                break;
            case GameDifficulty.Hard:
                newSwaySpeed = 3f;
                break;
        }
        if (hasVibrationalTrait == true)
        {
            newSwaySpeed -= 0.5f;
        }
        SetSwaySpeed(newSwaySpeed);

        startScreenPanel.SetActive(false);
        isGameActive = true;
        ShowGameInfo();

        LL_OvipositorController ovipositor = FindObjectOfType<LL_OvipositorController>();
        if (ovipositor != null)
        {
            ovipositor.StartGame();
        }
    }

    void EndGame()
    {
        LL_OvipositorController ovipositor = FindObjectOfType<LL_OvipositorController>();
        if (ovipositor != null)
        {
            ovipositor.EndGame();
        }
        isGameActive = false;
        HideGameInfo();
        endScreenPanel.SetActive(true);
        finalScoreText.text = score.ToString();
        genomePointText.text = genomePointsEarned.ToString();
        numMissed = FindObjectOfType<LL_GameManager>().baseLarvaCount - score;
        missedText.text = numMissed.ToString();
        if (IsDevWorking == false)
        {
            GameManager.instance.genomePoints += genomePointsEarned;
        }

        // High score
        FindObjectOfType<HighScoreManager>().NewScoreHandler("LarvaeLunge", genomePointsEarned);
        if (genomePointsEarned >= 5000)
            AchievementManager.Instance.UnlockAchievementByName("Flawless Precision");
    }

    public void CloseGame()
    {
        if (genomePointsEarned != 0)
        {
            GameManager.instance.genomePoints += (int) genomePointsEarned;
        }
        else// default award for quitting
        {
            GameManager.instance.genomePoints += GameManager.instance.popupGPAward;
        }

        musicAudioSource.Stop();
        startScreenPanel.SetActive(true);
        endScreenPanel.SetActive(false);

        miniGame.SetActive(false);

        score = 0;
        genomePointsEarned = 0;
        scoreNum.text = "0";

        timeLeft = 25f;
        timerNum.text = timeLeft.ToString();

        gameManager.SpawnInitialLarvae();

        isGameActive = false;

        hasScentTrackingTrait = false;
        hasVibrationalTrait = false;
        SetSwaySpeed(2); // Normal speed
        if (IsDevWorking == false) {
            GlobalTimer.Instance.isPaused = false;
            MiniGameHandler.instance.EnableMainGameInteractables();
            MiniGameHandler.instance.tv.GetComponent<TvController>().turnOn = false;
        }
    }

    public void PlayLungeSound()
    {
        lungeAudioSource.Play();
    }

    public void PlayInfectSound()
    {
        infectAudioSource.Play();
    }

    public void IntroductionTextHandler()
    {
        string variantName = "Your wasp";
        if (variant != null)
            variantName = variant.title;

        string introduction = "<b>" + variantName + "</b> has found a large amount of potential larvae hosts hidden inside a tree!\n\n" +
                    "However, the opening only leaves enough room for your ovipositor, meaning you must infect each larva with precision!";

        if (variant.traits["Vibrational"])
        {
            hasVibrationalTrait = true;
            Vibrational_On.SetActive(true);
            Vibrational_Off.SetActive(false);
        }
        if (variant.traits["ScentTracking"]) // Yes, its misspelled
        {
            hasScentTrackingTrait = true;
            ScentTracking_On.SetActive(true);
            ScentTracking_Off.SetActive(false);
        }

        introductionText.text = introduction;
    }
}

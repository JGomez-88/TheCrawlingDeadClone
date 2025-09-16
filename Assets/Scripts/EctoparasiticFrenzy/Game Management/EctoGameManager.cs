using System.Collections;
using System.Collections.Generic;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using static UnityEngine.ParticleSystem;

public class EctoGameManager : MonoBehaviour
{
    public static EctoGameManager instance;
    public EctoPlayer player;
    public Variant variant;
    public static bool isPaused;

    [SerializeField]
    private AudioSource clickSFXSource;

    [Header("Start, UI, and Info, End Menu")]
    public GameObject miniGame;
    [SerializeField] private TMP_Text introductionText;
    public GameObject startMenu;
    public GameObject InfoMenu;
    public GameObject UI;
    public GameObject endMenu;

    [Header("Traits")]
    [SerializeField]
    private GameObject idiobiontTrait;
    [SerializeField]
    private Sprite idiobiontActive;
    [SerializeField]
    private Sprite idiobiontInActive;
    [SerializeField]
    private TMP_Text idiobiontText;

    [SerializeField]
    private GameObject distantPupationTrait;
    [SerializeField]
    private Sprite distantPupationActive;
    [SerializeField]
    private Sprite distantPupationInActive;
    [SerializeField]
    private TMP_Text distantPupationText;

    [SerializeField]
    private GameObject attachedPupationTrait;
    [SerializeField]
    private Sprite attachedPupationActive;
    [SerializeField]
    private Sprite attachedPupationInActive;
    [SerializeField]
    private TMP_Text attachedPupationText;


    [Header("Spawn System Handler")]
    public int maximumEnemies;
    public int currentEnemyCount = 0;

    [Header("Round Timer")]
    [SerializeField] private float roundTime;
    [SerializeField] private float roundTimeDuration;
    [SerializeField] private TMP_Text timerText;

    [Header("Score")]
    public int score = 0;
    [SerializeField] private TMP_Text scoreText;

    [Header("Start Menu Trait Buttons")]
    [SerializeField] private Button startButton;

    [Header("End Game Status Report")]
    private int genomePointsEarned;
    [SerializeField] private TMP_Text genomePointsEarnedText;
    public int beetlesInfected;
    [SerializeField] private TMP_Text beetlesInfectedText;
    public int caterpillarsInfected;
    [SerializeField] private TMP_Text caterpillarsInfectedText;
    public int aphidsInfected;
    [SerializeField] private TMP_Text aphidsInfectedText;
    public int antsHit;
    [SerializeField] private TMP_Text antsHitText;
    [SerializeField] private TMP_Text totalScore;
    private bool calculationsComplete = false;

    [Header("Ant Spawning")]
    public int maxAnts = 0;
    public int currentAntCount = 0;

    public event Action gameStarted, gameOver;
    private void Awake()
    {
        instance = this;
        //MiniGameHandler.instance.setUpMiniGame += StartGameHandler;


    }
    void Start()
    {
        instance.gameOver += EndGameStatusReportHandler;
    }

    void Update()
    {
        ScoreHandler();
        RoundTimerHandler();
        EnemyWavesHandler();
    }

    private void EnemyWavesHandler()
    {
        
        if (roundTime < 35)
        {
            maximumEnemies = 3;
        }
        if (roundTime < 25)
        {
            maximumEnemies = 4;
        }
        if (roundTime < 20)
        {
            maximumEnemies = 5;
        }

        if (roundTime < 15)
        {
            maximumEnemies = 6;
        }
        
        // Handles ant spawning based on difficulty
        GameDifficulty difficulty = GlobalSettings.difficulty;

        switch (difficulty)
        {
            case GameDifficulty.Easy:
                if (roundTime < 25)
                {
                    maxAnts = 1;
                }
                if (roundTime < 15)
                {
                    maxAnts = 2;
                }

                break;
            
            case GameDifficulty.Normal:
                if (roundTime < 25)
                {
                    maxAnts = 1;
                }
                if (roundTime < 15)
                {
                    maxAnts = 2;
                }
                if (roundTime < 10)
                {
                    maxAnts = 3;
                }
                break;

            case GameDifficulty.Hard:
                if (roundTime < 30)
                {
                    maxAnts = 1;
                }
                if (roundTime < 20)
                {
                    maxAnts = 2;
                }
                if (roundTime < 15)
                {
                    maxAnts = 3;
                }
                break;
        }
        if (roundTime < 0)
        {
            StopGameHandler();
        }

    }

    #region Handlers
    public void StartGameButton()
    {
        isPaused = false;
        startMenu.SetActive(false);
        UI.SetActive(true);
        gameStarted?.Invoke();
    }
    

    
    public void OnEnable()
    {
        variant = MiniGameHandler.instance.variant;
        player.traits = variant.traits;
        StartCoroutine("OpenStart");
        roundTime = roundTimeDuration;
        IntroductionHandler();
        startButton.interactable = true;
        isPaused = true;
        UI.SetActive(false);
        endMenu.SetActive(false);
    }

    IEnumerator OpenStart()
    {
        yield return new WaitForSeconds(1.80f);
        startMenu.SetActive(true);
        player.playerOvipositor.gameObject.SetActive(true);
    }

    public void IntroductionHandler()
    {
        
        SpriteRenderer idiotTrait = idiobiontTrait.GetComponent<SpriteRenderer>();
        SpriteRenderer attachTrait = attachedPupationTrait.GetComponent<SpriteRenderer>();
        SpriteRenderer distantTrait = distantPupationTrait.GetComponent<SpriteRenderer>();

        string variantName = "Your wasp";
        if (variant != null)
            variantName = variant.title;
        
        string introduction = "<b>" + variantName + "</b> has encountered several potential hosts in the forest! Your job as an " +
                    "ectoparastic wasp is to infect the outside of host's bodies with your ovipositor!\n";

        if (player.traits["AttachedP"])
        {
            attachTrait.sprite = attachedPupationActive;
            attachedPupationText.alpha = 1f;
        }
        else
        {
            attachTrait.sprite = attachedPupationInActive;
            attachedPupationText.alpha = .5f;
        }

        if (player.traits["DistantP"])
        {
            distantTrait.sprite = distantPupationActive;
            roundTime = roundTimeDuration + 5;
            distantPupationText.alpha = 1f;

        }
        else
        {
            distantTrait.sprite = distantPupationInActive;
            distantPupationText.alpha = .5f;
        }

        if (player.traits["Idio"])
        {
            idiotTrait.sprite = idiobiontActive;
            idiobiontText.alpha = 1f;
        }
        else
        {
            idiotTrait.sprite = idiobiontInActive;
            idiobiontText.alpha = .5f;
        }

            introductionText.text = introduction;
    }

    public void StartMenuQuitGameHandler()
    {
        miniGame.SetActive(false);
        startMenu.SetActive(false);
        player.playerOvipositor.gameObject.SetActive(false);
        GlobalTimer.Instance?.SetPause(false);
        MiniGameHandler.instance.EnableMainGameInteractables();
        MiniGameHandler.instance.tv.GetComponent<TvController>().turnOn = false;
        GameManager.instance.genomePoints += GameManager.instance.popupGPAward;
    }
    private void ScoreHandler()
    {
        scoreText.text = "Score: " + score.ToString();
    }

    private void EndGameStatusReportHandler()
    {
        if (calculationsComplete) return;
        genomePointsEarned = Math.Max(score * 75, 0);
        beetlesInfectedText.text = beetlesInfected.ToString();
        caterpillarsInfectedText.text = caterpillarsInfected.ToString();
        aphidsInfectedText.text = aphidsInfected.ToString();
        antsHitText.text = antsHit.ToString();
        totalScore.text = "Total Score: " + score.ToString() + "\n\nGenome Points Earned: " + genomePointsEarned.ToString();

        // High score
        FindObjectOfType<HighScoreManager>().NewScoreHandler("EctoparasiticFrenzy", genomePointsEarned);
        if (genomePointsEarned >= 4000)
            AchievementManager.Instance.UnlockAchievementByName("Scoring Frenzy");

        calculationsComplete = true;
    }

    private void RoundTimerHandler()
    {
        int minutes, seconds;
        if (!isPaused)
        {
            roundTime -= Time.deltaTime;
        }
        minutes = Mathf.FloorToInt(roundTime / 60);
        seconds = Mathf.FloorToInt(roundTime % 60);
        timerText.text = "Time Left: " + string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StopGameHandler()
    {
        isPaused = true;
        gameOver?.Invoke();
        endMenu.SetActive(true);
        UI.SetActive(false);
    }

    public void EndMenuQuitGameHandler()
    {
        //resetting values
        GameManager.instance.genomePoints += genomePointsEarned;
        score = 0;
        currentEnemyCount = 0;
        beetlesInfected = 0;
        caterpillarsInfected = 0;
        aphidsInfected = 0;
        antsHit = 0;
        currentAntCount = 0;
        maxAnts = 0;
        calculationsComplete = false;
        endMenu.SetActive(false);
        startMenu.SetActive(false);
        miniGame.SetActive(false);
        player.playerOvipositor.gameObject.SetActive(false);
        DestroyAllInsects();
        GlobalTimer.Instance.isPaused = false;
        MiniGameHandler.instance.EnableMainGameInteractables();
        MiniGameHandler.instance.tv.GetComponent<TvController>().turnOn = false;
    }
    public void InfoButtonhandler()
    {
        startMenu.SetActive(false);
        InfoMenu.SetActive(true);
    }

    public void InfoStartMenuButtonHandler()
    {
        startMenu.SetActive(true);
        InfoMenu.SetActive(false);
    }
    private static void DestroyAllInsects()
    {
        GameObject[] beetles = GameObject.FindGameObjectsWithTag("Beetle");
        GameObject[] caterpillars = GameObject.FindGameObjectsWithTag("Caterpillar");
        GameObject[] aphids = GameObject.FindGameObjectsWithTag("Aphid");
        GameObject[] ants = GameObject.FindGameObjectsWithTag("Ant");

        foreach (var insect in beetles)
            Destroy(insect);
        foreach (var insect in caterpillars)
            Destroy(insect);
        foreach (var insect in aphids)
            Destroy(insect);
        foreach (var insect in ants)
            Destroy(insect);
    }

    #endregion
}

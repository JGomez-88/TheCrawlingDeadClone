using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading;
using static UnityEngine.ParticleSystem;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System;

public class ArachnidGameManager : MonoBehaviour
{
    public static ArachnidGameManager instance;
    public GameObject miniGame;
    public Variant variant;
    public ArachnidPlayerScript player;
    public bool isGameActive = false;
    public bool devMode = false; //CHANGE TO FALSE
    public int lives;
    public int pickups;
    public int score = 0;
    public int pickupMultiplier = 200;
    private int genomePointsEarned = 0;

    [Header("UI Elements")]
    public GameObject startMenu;
    public GameObject endMenu;
    public GameObject infoMenu;
    public GameObject UI;
    public GameObject wasp;
    public GameObject spawner;
    public GameObject backgroundScroller;
    private Scroller scroller;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text timerText;
    public TMP_Text finalLivesText;
    public TMP_Text finalTimeText;
    public TMP_Text finalPickupsText;
    public TMP_Text finalScoreText;

    [SerializeField] private TMP_Text introText;

    [Header("Traits")]
    [SerializeField] private GameObject venomTrait;
    [SerializeField] private GameObject tempParalysisTrait;
    [SerializeField] private Sprite venomActive;
    [SerializeField] private Sprite venomInactive;
    [SerializeField] private TMP_Text venomText;
    [SerializeField] private Sprite tempParalysisActive;
    [SerializeField] private Sprite tempParalysisInactive;
    [SerializeField] private TMP_Text tempParalysisText;

    [Header("Player Data")]
    // Stores player traits

    [Header("Game Data")]
    private float timeRemaining = 30.0f;

    private void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        NewGame();
        //isGameActive = true;
        lives = 3;
        pickups = 0;
        livesText.text = lives.ToString();
        scoreText.text = pickups.ToString();
        timerText.text = timeRemaining.ToString();
        scroller = backgroundScroller.GetComponent<Scroller>();
    }
    
    private void OnEnable()
    {
        variant = MiniGameHandler.instance.variant;
        IntroTextHandler();
    }
    
    public void NewGame()
    {
        // Enable Start Menu
        startMenu.SetActive(true);

        // Disable End Menu
        endMenu.SetActive(false);
    }

    // Counts down timer
    public void Update()
    {
        /*
        if (!isGameActive)
        {
            GameOver();
            return;
        }
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
        }
        else
        {
            //timeRemaining = 0;
            GameOver();
        }
        */

        if (isGameActive && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = (Mathf.Round(timeRemaining * 10f) / 10f).ToString("F1");
        }
        else if (isGameActive && timeRemaining <= 0)
        {
            timerText.text = "0.0";
            timeRemaining = 0f;
            GameOver();
        }
        Debug.Log("Time Remaining: " + timeRemaining);
    }

    private void DifficultyHandler()
    {
        GameDifficulty difficulty = GlobalSettings.difficulty;

        switch (difficulty)
        {
            case GameDifficulty.Easy:

                SetLives(3);
                break;

            case GameDifficulty.Normal:

                SetLives(2);
                break;

            case GameDifficulty.Hard:

                SetLives(1);
                break;
        }
        
    }

    public void StartButton()
    {
        // Close down start menu
        startMenu.SetActive(false);
        isGameActive = true;

        // Turn on UI elements
        UI.SetActive(true);
        wasp.SetActive(true);
        spawner.SetActive(true);
        scroller.startScrolling();

        DifficultyHandler();
        
        if (variant.traits["Venom1"])
        {
            pickupMultiplier = 400;
            //Debug.Log("Trait: Venom: x2 for pickups");
        }

    }

    public void QuitButton()
    {
        Debug.Log("Quit Button Pressed");
        if (score == 0)
            GameManager.instance.genomePoints += GameManager.instance.popupGPAward; //(int) score;

        //GameManager.instance.genomePoints += 15000; //GameManager.instance.popupGPAward;

        // Reset UI to a starting state
        UI.SetActive(false);
        startMenu.SetActive(true);
        endMenu.SetActive(false);
        miniGame.SetActive(false);
        timeRemaining = 30.0f;
        isGameActive = false;
        Debug.Log("isGameActive:");
        Debug.Log(isGameActive);
        score = 0;

        scroller.stopScrolling();

        // Allow the player to interact with the main game
        GlobalTimer.Instance.isPaused = false;
        MiniGameHandler.instance.EnableMainGameInteractables();
        MiniGameHandler.instance.tv.GetComponent<TvController>().turnOn = false;
        
        Debug.Log("Back to world map");
    }

    public void InfoButton()
    {
        startMenu.SetActive(false);
        infoMenu.SetActive(true);
    }

    public void BackToStartButton()
    {
        infoMenu.SetActive(false);
        startMenu.SetActive(true);
    }

    //Reduces the player's lives by 1. If Player lives = 0 then ends the game
    public void loseLife()
    {
        lives--;
        livesText.text = lives.ToString();
        if (lives == 0)
            GameOver();
    }

    //Marks pickup object and scores points
    public void scorePickup(GameObject pickup)
    {
        //Add points for the pickup
        pickups += 1;
        scoreText.text = pickups.ToString();
        //Change the pickup's state/image to mark it as marked and prevent it from being picked up again
        //Debug.Log("Cocoon Marked!");
    }

    // Closes down the minigame
    public void GameOver()
    {
        //Debug.Log("Game Over");
        isGameActive = false;

        // Set UI to inactive
        wasp.SetActive(false);
        UI.SetActive(false);
        spawner.SetActive(false);
        endMenu.SetActive(true);
        //scroller.stopScrolling();

        
        CalculateScore();

        //reset lives, timer, and score
        lives = 3;
        pickups = 0;
        livesText.text = lives.ToString();
        scoreText.text = pickups.ToString();

        /*
        timeRemaining = 10.0f;
        while (timeRemaining > 0) {
            timeRemaining -= Time.deltaTime;
        }
        */
    }

    private void IntroTextHandler()
    {
        SpriteRenderer venomSprite = venomTrait.GetComponent<SpriteRenderer>();
        SpriteRenderer tempParalysisSprite = tempParalysisTrait.GetComponent<SpriteRenderer>();

        string variantName = "Your wasp";
        if (variant != null)
            variantName = variant.title;

        string intro = $"<b>" + variantName + "</b> has found itself " +
            $"in arachnid territory. Your job is to control the wasp to avoid webs and jumping " +
            $"spiders to escape, while also passing through larvae along the way to deposit eggs.";

        if (variant.traits["Venom1"])
        {
            venomSprite.sprite = venomActive;
            venomText.alpha = 1f;
        }
        else
        {
            venomSprite.sprite = venomInactive;
            venomText.alpha = 0.5f;
        }
        if (variant.traits["TempParalysis"])
        {
            tempParalysisSprite.sprite = tempParalysisActive;
            tempParalysisText.alpha = 1f;
        }
        else
        {
            tempParalysisSprite.sprite = tempParalysisInactive;
            tempParalysisText.alpha = 0.5f;
        }

        introText.text = intro;
    }

    public void CalculateScore()
    {
        float timeScore = 2000 * ((30 - timeRemaining) / 30);
        if (timeRemaining == 0)
            timeScore += 1000; //Extra points for completing the map
        int lifeScore = lives * 200;
        int pickupScore = pickups * pickupMultiplier;

        //Double pickup points with trait
        //if (player.traits["Tera1"])
        //{
         //   pickupScore = pickupScore * 2;
       // }

        score = Mathf.RoundToInt(lifeScore + pickupScore + timeScore);
        Debug.Log(score);

        //int genomePointsEarned = score / 20;
        genomePointsEarned = score;
        GameManager.instance.genomePoints += genomePointsEarned;
        
        finalLivesText.text = lives.ToString();
        finalPickupsText.text = pickups.ToString();
        finalTimeText.text = (Mathf.Round(timeRemaining * 10f) / 10f).ToString("F1") + " seconds";
        finalScoreText.text = genomePointsEarned.ToString();

        FindObjectOfType<HighScoreManager>().NewScoreHandler("Arachnid Adventure", genomePointsEarned);
        if (genomePointsEarned >= 6000)
            AchievementManager.Instance.UnlockAchievementByName("High Speed");
    }

    private void SetLives(int lives)
    {
        if (variant.traits["TempParalysis"])
            lives += 1;
        
        this.lives = lives;
        livesText.text = lives.ToString();
    }
}


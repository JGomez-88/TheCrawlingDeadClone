using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class VirusInvadersGameManager : MonoBehaviour
{
    public Variant variant;
    public Dictionary<string, bool> traits = new Dictionary<string, bool>();

    public static VirusInvadersGameManager instance;

    public Camera cam;

    public event Action gameStarted, gameOver;
    //sfx for enemy dying
    public AudioSource enemySFX;
    public AudioSource eggLaySFX;

    [SerializeField]
    private GameObject miniGamePrefab;

    private int reward;
    //resetting egg to original pos when game is reset
    private Vector2 savePos = new Vector2(0, 5.76f);

    // [HideInInspector]
    public float roundTimeDuration;

    public float roundTimer;

    [SerializeField]
    private VirusInvadersEgg virusInvadersEgg;

    [Header("Player Group")]

    [SerializeField]
    private GameObject playerGroup;

    [Header("Ovipositor")]
    [SerializeField]
    private VirusInvadersOvipositor virusInvadersOvipositor;

    [Header("Spawn Manager")]
    [SerializeField]
    private GameObject spawnManager;

    [Header("UI Elements")]
    [SerializeField]
    private GameObject startMenu;

    [SerializeField]
    private GameObject gameOverMenu;

    [SerializeField]
    private GameObject InfoMenu;

    [SerializeField]
    private GameObject UI;


    [SerializeField] 
    private TMP_Text introductionText;

    [SerializeField]
    private TMP_Text eggIntegrityText;

    public TMP_Text ammoText;

    public TMP_Text outOfAmmoText;

    [SerializeField]
    private TMP_Text timerText;

    [SerializeField]
    private TMP_Text invadersDestroyedText;

    [SerializeField]
    private TMP_Text defendersDestroyedText;

    [SerializeField]
    private TMP_Text bigDefendersDestroyedText;

    [SerializeField]
    private TMP_Text eggHealthText;

    [SerializeField]
    private TMP_Text rewardText;

    [Header("Traits")]
    [SerializeField]
    private GameObject internalPupTrait;
    [SerializeField]
    private Sprite internalPupActive;
    [SerializeField]
    private Sprite internalPupInActive;
    [SerializeField]
    private TMP_Text internalPupText;

    [SerializeField]
    private GameObject virusInjectTrait;
    [SerializeField]
    private Sprite virusInjectActive;
    [SerializeField]
    private Sprite virusInjectInActive;
    [SerializeField]
    private TMP_Text virusInjectText;

    [SerializeField]
    private GameObject teratocytesTrait;
    [SerializeField]
    private Sprite teratocytesActive;
    [SerializeField]
    private Sprite teratocytesInActive;
    [SerializeField]
    private TMP_Text teratocytesText;


    [Header("AI Tracker")]
    public int bigDefenderCount;

    public int maxBigDefenders;

    [Header("Stats Tracker")]
    public int invadersDestroyed;
    public int defendersDestroyed;
    public int bigDefendersDestroyed;
    
    [HideInInspector]
    public enum State
    {
        StartMenu,
        Play,
        GameOverMenu
    }

    public State state;

    private void Awake()
    {
        instance = this;
        state = State.StartMenu;
    }

    private void OnEnable()
    {
         roundTimer = roundTimeDuration;
        variant = MiniGameHandler.instance.variant;
        traits = variant.traits;
        UI.SetActive(false);
        virusInvadersOvipositor.SetIdle();
        IntroductionHandler();
    }

    void Update()
    {
        switch (state)
        {
            case State.StartMenu:
                break;
            case State.Play:
                PlayHandler();
                break;
            case State.GameOverMenu:
                GameOverHandler();
                break;
        }
    }

    #region Start, UI, End Menus
    public void StartGameHandler()
    {
        startMenu.SetActive(false);
        playerGroup.SetActive(true);
        spawnManager.SetActive(true);
        virusInvadersEgg.gameObject.SetActive(true);
        gameStarted?.Invoke();
        virusInvadersOvipositor.SetEggLay();
        eggLaySFX.Play();
    }

    public void InfoHandler()
    {
        startMenu.SetActive(false);
        InfoMenu.SetActive(true);
    }

    public void InfoStartMenuHandler()
    {
        startMenu.SetActive(true);
        InfoMenu.SetActive(false);
    }

    private void GameOverHandler()
    {
        gameOver?.Invoke();
        UI.SetActive(false);
        spawnManager.SetActive(false);
        gameOverMenu.SetActive(true);
        invadersDestroyedText.text = "Invaders Lost: " + invadersDestroyed.ToString();
        defendersDestroyedText.text = "Defenders Destroyed: " + defendersDestroyed.ToString();
        bigDefendersDestroyedText.text = "Big Defenders Destroyed: " + bigDefendersDestroyed.ToString();
        eggHealthText.text = "Egg Health: " + virusInvadersEgg.Health.ToString();

        reward = (int)virusInvadersEgg.Health * 30 * 2;
        if (reward == 0)
        {
            reward = 200 * 2;
        }
        rewardText.text = "Genome Points Earned: " + reward.ToString();

        // High Score
        FindObjectOfType<HighScoreManager>().NewScoreHandler("VirusInvaders", (int)reward);
        if (reward >= 6000)
            AchievementManager.Instance.UnlockAchievementByName("Impeccable Invasion");
    }

    public void QuitGameHandler()
    {
        DestroyAllAI();

        VirusInvadersPlayerGroup playerGroupInvaderList = playerGroup.GetComponent<VirusInvadersPlayerGroup>();
        playerGroupInvaderList.invaders = new List<VirusInvadersPlayer>();

        virusInvadersEgg.transform.position = savePos;

        virusInvadersEgg.GetComponent<VirusInvadersEgg>().movedToPosition = false;

        virusInvadersEgg.GetComponent<VirusInvadersEgg>().Health = 100;
        virusInvadersEgg.gameObject.SetActive(false);


        gameOverMenu.SetActive(false);
        UI.SetActive(false);
        startMenu.SetActive(true);
        playerGroup.SetActive(false);
        roundTimer = roundTimeDuration;

        GlobalTimer.Instance.isPaused = false;
        MiniGameHandler.instance.EnableMainGameInteractables();

        if (reward != 0)
        {
            GameManager.instance.genomePoints += (int) reward;
        }
        else// default award for quitting
        {
            GameManager.instance.genomePoints += GameManager.instance.popupGPAward;
        }

        MiniGameHandler.instance.EnableMainGameInteractables();
        MiniGameHandler.instance.tv.GetComponent<TvController>().turnOn = false;

        bigDefendersDestroyed = defendersDestroyed = invadersDestroyed = 0;
        bigDefenderCount = 0;
        miniGamePrefab.SetActive(false);
        state = State.StartMenu;
    }

    #endregion

    private void PlayHandler()
    {
        eggIntegrityText.text = "Egg Health: " + virusInvadersEgg.Health.ToString();
        roundTimer -= Time.deltaTime;
        if (roundTimer <= 0 || virusInvadersEgg.Health <= 0)
        {
            state = State.GameOverMenu;
        }
        int minutes = Mathf.FloorToInt(roundTimer / 60);
        int seconds = Mathf.FloorToInt(roundTimer % 60);
        timerText.text = "Time Left: " + string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void ChangeStateToPlay()
    {
        state = State.Play;
        UI.SetActive(true);
    }

    private static void DestroyAllAI()
    {
        GameObject[] invaders = GameObject.FindGameObjectsWithTag("Invader");
        GameObject[] defenders = GameObject.FindGameObjectsWithTag("Defender");
        GameObject[] bigDefenders = GameObject.FindGameObjectsWithTag("Big Defender");


        foreach (var invader in invaders)
        {
            Destroy(invader);
        }

        foreach (var defender in defenders)
        {
            Destroy(defender);
        }

        foreach (var defender in bigDefenders)
        {
            Destroy(defender);
        }
    }

    public void IntroductionHandler()
    {
        SpriteRenderer internalPup = internalPupTrait.GetComponent<SpriteRenderer>();
        SpriteRenderer virusInject = virusInjectTrait.GetComponent<SpriteRenderer>();
        SpriteRenderer teratocytes = teratocytesTrait.GetComponent<SpriteRenderer>();

        string variantName = "Your wasp";
        if (variant != null)
            variantName = variant.title;

        introductionText.text = "<b>" + variantName + "</b> needs to insert its egg inside of a host, but the host's hemocytes (immune cells) are attemping to eliminate the egg! Use your polydnavirus to protect the egg and fight back!";

        if (traits["Tera1"])
        {
            teratocytes.sprite = teratocytesActive;
            virusInvadersEgg.GetComponent<VirusInvadersEgg>().Health += 20;
            teratocytesText.alpha = 1f;
        }
        else
        {
            teratocytes.sprite = teratocytesInActive;
            teratocytesText.alpha = .5f;
        }

        if (traits["VirusInj"])
        {
            virusInject.sprite = virusInjectActive;
            virusInjectText.alpha = 1f;
        }
        else
        {
            virusInject.sprite = virusInjectInActive;
            virusInjectText.alpha = .5f;
        }

        if (traits["InternalP"])
        {
            internalPup.sprite = internalPupActive;
            roundTimer += 5;
            internalPupText.alpha = 1f;
        }
        else
        {
            internalPup.sprite = internalPupInActive;
            internalPupText.alpha = .5f;
        }

    }
}

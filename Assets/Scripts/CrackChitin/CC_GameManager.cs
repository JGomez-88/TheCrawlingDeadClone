using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class CC_GameManager : MonoBehaviour
{
    public static CC_GameManager instance;
    public GameObject miniGame;
    public GameObject startScreenPanel;
    public GameObject endScreenPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI scoreNum;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI timerNum;
    public TextMeshProUGUI finalScoreNum;
    public TextMeshProUGUI targetsHitNum;
    public TextMeshProUGUI bonusPointsNum;
    public TextMeshProUGUI genomePointText;
    public TextMeshProUGUI introductionText;
    public AudioClip musicSound;
    public AudioClip hitSound;
    public AudioClip infectSound;
    public AudioClip clickSound;
    public AudioSource musicAudioSource;
    public AudioSource hitAudioSource;
    public AudioSource infectAudioSource;
    public AudioSource clickAudioSource;

    public GameObject FlexAb_Off;
    public GameObject FlexAb_On;
    public GameObject OviStrength_Off;
    public GameObject OviStrength_On;
    public Variant variant;
    

    public bool hasOviStrengthTrait = false;
    public bool hasFlexAbTrait = false;
    public int initialTime = 30;
    private int score = 0;
    private int genomePointsEarned = 0;
    public int targetsHit = 0;
    public int fullInfections = 0;
    private float timer;
    private bool isGameRunning = false;
    private PlayerControls controls;
    private Camera cam;

    public bool IsDevWorking = false; // SET TO FALSE WHEN DONE EDITING!!!!!!!!!!

    private void Awake()
    {
        instance = this;
        cam = Camera.main;
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
        controls.Gameplay.TapScreen.performed += ctx =>
        {
            Vector2 screenPos = controls.Gameplay.TouchPosition.ReadValue<Vector2>();
            HandleTap(screenPos);
        };

        if (IsDevWorking == false) {
            variant = MiniGameHandler.instance.variant;
            IntroductionTextHandler();
        }
        if (musicAudioSource != null && musicAudioSource.isActiveAndEnabled)
        {
            musicAudioSource.Play();
        }
        
    }
    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    void Start()
    {
        startScreenPanel.SetActive(true);
        endScreenPanel.SetActive(false);
        isGameRunning = false;
    }

    void Update()
    {
        if (isGameRunning)
        {
            timer -= Time.deltaTime;
            timerNum.text = Mathf.CeilToInt(timer).ToString();

            if (timer <= 0)
            {
                EndGame();
            }
        }
    }

    public void StartGame()
    {
        ResetStats();
        ShowGameInfo();
        startScreenPanel.SetActive(false);
        endScreenPanel.SetActive(false);
        isGameRunning = true;
        FindObjectOfType<CC_BeetleManager>().SetDifficulty();
        FindObjectOfType<CC_BeetleManager>().SpawnNewBeetle();
    }

    public void EndGame()
    {
        FindObjectOfType<CC_BeetleManager>().End();
        //Destroy(FindObjectOfType<CC_BeetleStates>().gameObject);
        isGameRunning = false;
        genomePointsEarned = score * 75;
        genomePointText.text = genomePointsEarned.ToString();
        finalScoreNum.text = score.ToString();
        targetsHitNum.text = targetsHit.ToString();
        bonusPointsNum.text = fullInfections.ToString();
        endScreenPanel.SetActive(true);
        if (IsDevWorking == false)
        {
            GameManager.instance.genomePoints += genomePointsEarned;
        }
        HideGameInfo();

        // High score
        FindObjectOfType<HighScoreManager>().NewScoreHandler("CrackChitin", genomePointsEarned);
        if (genomePointsEarned >= 5250)
            AchievementManager.Instance.UnlockAchievementByName("Ultimate Accuracy");
    }

    public void CloseGame()
    {
        //Destroy(FindObjectOfType<CC_BeetleStates>().gameObject);
        if (score != 0)
        {
            GameManager.instance.genomePoints += (int) score;
        }
        else// default award for quitting
        {
            GameManager.instance.genomePoints += GameManager.instance.popupGPAward;
        }
        endScreenPanel.SetActive(false);
        startScreenPanel.SetActive(true);
        ResetStats();
        hasFlexAbTrait = false;
        hasOviStrengthTrait = false;
        miniGame.SetActive(false);
        musicAudioSource.Stop();
        if (IsDevWorking == false) {
            GlobalTimer.Instance?.SetPause(false);
            MiniGameHandler.instance.EnableMainGameInteractables();
            MiniGameHandler.instance.tv.GetComponent<TvController>().turnOn = false;
        }
    }

    public void AddScore(int points)
    {
        score += points;
        scoreNum.text = score.ToString();
    }

    private void ResetStats()
    {
        score = 0;
        genomePointsEarned = 0;
        fullInfections = 0;
        targetsHit = 0;
        timer = initialTime;
        scoreNum.text = score.ToString();
        timerNum.text = initialTime.ToString();
        OviStrength_Off.SetActive(true);
        OviStrength_On.SetActive(false);
        FlexAb_Off.SetActive(true);
        FlexAb_On.SetActive(false);
        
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

    public void PlayHitSound()
    {

        hitAudioSource.Play();

    }

    public void PlayInfectSound()
    {

        infectAudioSource.Play();
    }

    public void IntroductionTextHandler()
    {
        if (IsDevWorking == false) {
            string variantName = "Your wasp";
            if (variant != null)
                variantName = variant.title;

            string introduction = "<b>" + variantName + "</b> has located many potential beetle hosts running along a tree branch!\n\n" +
                        "Your job is to crack at the weak spots of each beetle's hard chitin exoskeleton, creating access to put many offspring!";

            if (variant.traits["OviStrength"])
            {
                hasOviStrengthTrait = true;
                OviStrength_On.SetActive(true);
                OviStrength_Off.SetActive(false);
            }
            if (variant.traits["FlexAb"])
            {
                hasFlexAbTrait = true;
                FlexAb_On.SetActive(true);
                FlexAb_Off.SetActive(false);
            }

            introductionText.text = introduction;
        }
    }
    private void HandleTap(Vector2 screenPos)
    {
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (hit.collider != null) 
        {
            var target = hit.collider.GetComponent<CC_Target>();
            if (target != null)
            {
                target.OnTargetClicked();
            }
        }
    }
}

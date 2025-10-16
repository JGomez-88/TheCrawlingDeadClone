using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class PopUpHandler : MonoBehaviour
{
    public GameObject currentMiniGame;
    public Variant variant;

    private int timeToFadeAway = 10;
    private float timer;
    private int timerDuration = 25;
    private bool canFlash = true;
    private PlayerControls controls;
    public GameObject wdl;
    BoxCollider2D box;

    //Minigame Alert Sprites
    [SerializeField]
    private Sprite ectoAlertIcon;

    [SerializeField]
    private Sprite insideOutAlertIcon;

    [SerializeField]
    private Sprite larvaeLungeAlertIcon;

    [SerializeField]
    private Sprite pestControlAlertIcon;

    [SerializeField]
    private Sprite crackChitinAlertIcon;

    [SerializeField]
    private Sprite virusInvadersAlertIcon;
    private AudioManager audioManager;


    private void Awake()
    {
        controls = new PlayerControls();

        // Hook up the input actions
        controls.UI.TouchPress.performed += _ => StartTouchHold();
    }

    private void StartTouchHold()
    {
        if (IsTouchOverThisUI() == false)
        {
            return;
        }

        MiniGameHandler.instance.tv.SetActive(true);

        this.gameObject.SetActive(false);
        MiniGameHandler.instance.currentMiniGame = currentMiniGame;
        MiniGameHandler.instance.variant = variant;
        GlobalTimer.Instance.isPaused = true;
        MiniGameHandler.instance.DisableMainGameInteractables();
    }

    private bool IsTouchOverThisUI()
    {

        Vector2 pos = controls.UI.TouchPos.ReadValue<Vector2>();  //Touchscreen.current.primaryTouch.position.ReadValue();

        return RectTransformUtility.RectangleContainsScreenPoint(
            GetComponent<RectTransform>(),
            pos,
            Camera.main
        );
    }

    public void OnMouseDown()
    {
        
    }

    public void OnMouseOverd()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MiniGameHandler.instance.tv.SetActive(true);

            this.gameObject.SetActive(false);
            MiniGameHandler.instance.currentMiniGame = currentMiniGame;
            MiniGameHandler.instance.variant = variant;
            GlobalTimer.Instance.isPaused = true;
            MiniGameHandler.instance.DisableMainGameInteractables();
        }

        if (Input.GetMouseButtonDown(1))
        {
            //audioManager = FindObjectOfType<AudioManager>();
            PlayPopUpSound();

            //MiniGameHandler.instance.tv.SetActive(true);
            this.gameObject.SetActive(false);
            GameManager.instance.genomePoints += GameManager.instance.popupGPAward;
            //MiniGameHandler.instance.currentMiniGame = currentMiniGame;
            //MiniGameHandler.instance.variant = variant;
            //GlobalTimer.Instance.isPaused = true;
            //MiniGameHandler.instance.DisableMainGameInteractables();
        }
    }

    private void PlayPopUpSound()
    {
        if (audioManager != null)
        {
            audioManager.PlayPopSound();
        }
    }

    private void OnEnable()
    {
        controls.UI.Enable();
        audioManager = FindObjectOfType<AudioManager>();
        PlayPopUpSound();
        timer = timerDuration;
        canFlash = true;
        Color spriteColor = GetComponent<SpriteRenderer>().color;
        spriteColor.a = 1;
        GetComponent<SpriteRenderer>().color = spriteColor;
        box = GetComponent<BoxCollider2D>();
        UpdateAlertIcon();
    }

    private void OnDisable()
    {
        controls.UI.Disable();
        variant.miniGamePopupTimer = variant.miniGameCountDownDuration;
        StopCoroutine("FlashIcon");
    }
    private void Update()
    {
        if (!GlobalTimer.Instance.isPaused)
            timer -= Time.deltaTime * GlobalTimer.Instance.mult;
        if (timer < 0)
        {
            gameObject.SetActive(false);
        }
        if (timer <= timeToFadeAway && canFlash && this.gameObject.activeSelf)
        {
            StartCoroutine("FlashIcon");
        }
        if(wdl.activeSelf && box != null)
        {
            box.enabled = false;
        }
        else{
            box.enabled = true;
        }
    }

    void UpdateAlertIcon()
    {
        SpriteRenderer spriteRender = GetComponent<SpriteRenderer>();
        if (currentMiniGame.name == "LarvaeLunge Minigame")
        {
            spriteRender.sprite = larvaeLungeAlertIcon;
        }
        else if (currentMiniGame.name == "Ectoparastic Minigame")
        {
            spriteRender.sprite = ectoAlertIcon;
        }
        else if (currentMiniGame.name == "InsideOut Minigame")
        {
            spriteRender.sprite = insideOutAlertIcon;
        }
        else if (currentMiniGame.name == "CrackChitin Minigame")
        {
            spriteRender.sprite = crackChitinAlertIcon;
        }
        else if (currentMiniGame.name == "Virus Invaders MiniGame")
        {
            spriteRender.sprite = virusInvadersAlertIcon;
        }
        else if (currentMiniGame.name == "ArachnidAdventureMinigame")
        {
            spriteRender.sprite = pestControlAlertIcon;
        }
    }
    IEnumerator FlashIcon()
    {
        canFlash = false;
        Color spriteColor = GetComponent<SpriteRenderer>().color;
        spriteColor.a = 0.25f;
        GetComponent<SpriteRenderer>().color = spriteColor;
        yield return new WaitUntil(() => !GlobalTimer.Instance.isPaused);
        yield return new WaitForSeconds(1f/GlobalTimer.Instance.mult);
        spriteColor.a = 1;
        GetComponent<SpriteRenderer>().color = spriteColor;
        yield return new WaitUntil(() => !GlobalTimer.Instance.isPaused);
        yield return new WaitForSeconds(1f/GlobalTimer.Instance.mult);
        spriteColor.a = 0.25f;
        GetComponent<SpriteRenderer>().color = spriteColor;
        yield return new WaitUntil(() => !GlobalTimer.Instance.isPaused);
        yield return new WaitForSeconds(1f / GlobalTimer.Instance.mult);
        spriteColor.a = 1;
        GetComponent<SpriteRenderer>().color = spriteColor;
        yield return new WaitUntil(() => !GlobalTimer.Instance.isPaused);
        yield return new WaitForSeconds(1f / GlobalTimer.Instance.mult);
        //Debug.Log("I'm at the end");
        canFlash = true;

    }


}

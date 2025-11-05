using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class TvController : MonoBehaviour
{
    [SerializeField]
    private Animator anim;

    public static TvController instance;
    
    public static RectTransform screen;
    public bool turnOn;

    public AudioSource worldMapTheme;

    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
    	FitSprite();
        
        turnOn = true;
        
        GameManager.instance.menuOverlay = true;
    }
    
    private void FitSprite()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float screenHeight = Camera.main.orthographicSize * 2f;
        float screenWidth = screenHeight * Camera.main.aspect;

        float spriteWidth = sr.sprite.bounds.size.x;
        float spriteHeight = sr.sprite.bounds.size.y;

        float scaleX = screenWidth / spriteWidth;
        float scaleY = screenHeight / spriteHeight;

        float uniformScale = Mathf.Min(scaleX, scaleY);

        transform.localScale = new Vector3(uniformScale, uniformScale, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (worldMapTheme.volume <= 0)
        {
            worldMapTheme.volume = 0;
        }

        if (worldMapTheme.volume >= 0.35)
        {
            worldMapTheme.volume = .35f;
        }
        if (turnOn)
        {
            MiniGameHandler.instance.miniGameOpen = true; // Prevents timeMult keybinds
            anim.SetBool("turn on", true);

            worldMapTheme.volume -= .1f * Time.deltaTime;
            //worldMapTheme.Stop();
        }
        else
        {
            worldMapTheme.volume += .3f * Time.deltaTime;
            anim.SetBool("turn on", false);
        }
    }

    public void EnableMiniGame()
    {
        MiniGameHandler.instance.OpenMiniGame();
    }

    public void OnDisable() 
    {
        this.gameObject.SetActive(false);
        MiniGameHandler.instance.miniGameOpen = false;
        GameManager.instance.menuOverlay = false;
    }

}

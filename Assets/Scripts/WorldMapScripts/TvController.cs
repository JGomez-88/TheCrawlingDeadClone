using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class TvController : MonoBehaviour
{
    [SerializeField]
    private Animator anim;

    public static TvController instance;
    public bool turnOn;

    public AudioSource worldMapTheme;

    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        turnOn = true;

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
    }

}

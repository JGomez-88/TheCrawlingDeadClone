using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading;
using static UnityEngine.ParticleSystem;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

public class ArachnidGameManager : MonoBehaviour
{
    public static ArachnidGameManager instance;
    public GameObject miniGame;
    public Variant variant;
    public bool isGameActive = false;
    public bool devMode = false; //CHANGE TO FALSE
    public int lives;

    [Header("UI Elements")]
    public GameObject startMenu;
    public GameObject endMenu;
    public GameObject infoMenu;
    public GameObject UI;
    public GameObject wasp;
    public GameObject spawner;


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
        isGameActive = true;
        lives = 3;
    }
    
    private void OnEnable()
    {
        variant = MiniGameHandler.instance.variant;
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
        }
        else if (isGameActive && timeRemaining <= 0)
        {
            GameOver();
        }
    }

    public void StartButton()
    {
        // Close down start menu
        startMenu.SetActive(false);

        // Turn on UI elements
        //UI.SetActive(true);
        wasp.SetActive(true);
        spawner.SetActive(true);

        isGameActive = true;
    }

    public void QuitButton()
    {
        Debug.Log("Quit Button Pressed");
        GameManager.instance.genomePoints += 6000; //(int) score;

        //GameManager.instance.genomePoints += 15000; //GameManager.instance.popupGPAward;

        // Reset UI to a starting state
        //UI.SetActive(false);
        startMenu.SetActive(true);
        endMenu.SetActive(false);
        miniGame.SetActive(false);
        timeRemaining = 30.0f;
        isGameActive = false;
        Debug.Log("isGameActive:");
        Debug.Log(isGameActive);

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
        if (lives == 0)
            GameOver();
    }

    //Marks pickup object and scores points
    public void scorePickup(GameObject pickup)
    {
        //Add points for the pickup
        //Change the pickup's state/image to mark it as marked and prevent it from being picked up again
        Debug.Log("Cocoon Marked!");
    }

    // Closes down the minigame
    public void GameOver()
    {
        Debug.Log("Game Over");
        isGameActive = false;
        timeRemaining = 0;

        // Set UI to inactive
        wasp.SetActive(false);
        spawner.SetActive(false);
        endMenu.SetActive(true);

        /*
        timeRemaining = 10.0f;
        while (timeRemaining > 0) {
            timeRemaining -= Time.deltaTime;
        }
        */
    }
}


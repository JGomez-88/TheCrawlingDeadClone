using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public GameObject credits;
    public GameObject openCreditsButton;
    public GameObject closeCreditsButton;
    private void PlayGame ()
    {
        Debug.Log("Starting game...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void PlayGameEasy ()
    {
        Debug.Log("Easy mode selected.");
        GlobalSettings.difficulty = GameDifficulty.Easy;
        PlayGame();
    }
    
    public void PlayGameNormal()
    {
        Debug.Log("Normal mode selected.");
        GlobalSettings.difficulty = GameDifficulty.Normal;
        PlayGame();
    }

    public void PlayGameHard()
    {
        Debug.Log("Hard mode selected.");
        GlobalSettings.difficulty = GameDifficulty.Hard;
        PlayGame();
    }

    public void QuitGame ()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

    public void OpenCredits()
    {
        credits.SetActive(true);
        openCreditsButton.SetActive(false);
        closeCreditsButton.SetActive(true);
    }

    public void CloseCredits() 
    {
        credits.SetActive(false);
        openCreditsButton.SetActive(true);
        closeCreditsButton.SetActive(false);
    }
    
}

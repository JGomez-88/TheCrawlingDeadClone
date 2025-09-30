using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    public GameObject credits;
    public GameObject openCreditsButton;
    public GameObject closeCreditsButton;
    public GameObject popUp;
    public GameObject popUpD;
    public Button continueButton;


    private void Awake()
    {
        // make sure that the save file exists
        if ((SaveData)SerializationManager.Load(Application.persistentDataPath + "/saves/cSave.save") == null)
        {
            continueButton.interactable = false;
        }
    }


    private void PlayGame ()
    {
        Debug.Log("Starting game...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ContinueGame ()
    {
        // set to load difficulty
        SaveData.current = (SaveData)SerializationManager.Load(Application.persistentDataPath + "/saves/cSave.save");
        if (SaveData.current == null)
        {
            Debug.Log("CANT LOAD");
            return;
        }


        Debug.Log("loading....");
        // make sure game save loads after
        SaveData.current.setLoad();
        Debug.Log(SaveData.current.prof.difficulty);
        Debug.Log("loading........");
        // easy
        if (SaveData.current.prof.difficulty == 1)
        {
            PlayGameEasy();
        }
        // normal
        if (SaveData.current.prof.difficulty == 2)
        {
            PlayGameNormal();
        }
        // hard
        if (SaveData.current.prof.difficulty == 3)
        {
            PlayGameHard();
        }

        Debug.Log("loading..............");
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

    public void SetPopup()
    {
        popUp.SetActive(true);
    }

    public void ClosePopup()
    {
        popUp.SetActive(false);
    }

    public void SetDataPopup()
    {
        popUpD.SetActive(true);
    }

    public void CloseDataPopup()
    {
        popUpD.SetActive(false);
    }

    public void DeleteSave() 
    {
        SerializationManager.DeleteSave(Application.persistentDataPath + "/saves/cSave.save");
        continueButton.interactable = false;
    }

    public void ResetLeaderboard()
    {
        PlayerPrefs.DeleteAll();
    }

}

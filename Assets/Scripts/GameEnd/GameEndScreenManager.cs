using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEndScreenManager : MonoBehaviour
{
    [Header("References")]
    public GameObject gameLose;
    public GameObject gameWin;
    public Image gameLoseImage;
    public TextMeshProUGUI loseInfo;
    public TextMeshProUGUI winInfo;
    public Sprite loseWinterScreen;
    public Sprite loseSoftlockScreen;
    public Button mainMenuButton;

    [Header("Flags")]
    public bool didWin = false;

    private void Start()
    {
        mainMenuButton.onClick.AddListener(LoadMainMenu);

        // set both screens to inactive
        gameWin.SetActive(false);
        gameLose.SetActive(false);

        UpdateWinFlag();
        UpdateEndInfoText();

        // set one to active depending on if the player won the game or not
        if (didWin)
        {
            gameWin.SetActive(true);
        }
        else
        {
            gameLose.SetActive(true);
        }
    }

    public void LoadMainMenu()
    {
        // load the main menu
        SceneManager.LoadScene(0);
    }

    public void UpdateWinFlag()
    {
        if (GameManager.instance.currentHostCount <= 0)
        {
            didWin = true;
        }
        else
        {
            didWin = false;
        }
    }

    public void UpdateEndInfoText()
    {
        if (GameManager.instance.currentHostCount <= 0) // if all hosts are dead
        {
            winInfo.text = "The invasive species have been successfully eradicated by your engineered parasitoid wasps. As a result of the lack of natural prey, the wasps will also fade away over time. Soon, the national park will return to its former glory. Congratulations, renowned scientist and expert strategist.";
        }
        else if (GameManager.instance.noVariantsLeft == true && GameManager.instance.currentMonth > 1) // if player doesn't have enough genome points and no variants left
        {
            gameLoseImage.sprite = loseSoftlockScreen;
            loseInfo.text = "Your parasitoid wasps all died out before you were able to make new ones. Project 'Crawling Dead' has been shut down due to failure in management. Would you like to try and change the park's terrible fate?";
        }
        else if (GameManager.instance.currentMonth >= 11) // once the hard deadline hits, middle of winter (11th month, "February")
        {
            gameLoseImage.sprite = loseWinterScreen;
            loseInfo.text = "Winter has arrived and your parasitoid wasps were unable to successfully hunt down all of the invasive species. The native insect population is too weak to endure the winter. The national park has been irreparably damaged and may never be the same again. Would you like to try and change the Stormveil's terrible fate?";
        }
        else
        {
            loseInfo.text = "<input other lose condition here>";
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SecretKeycode : MonoBehaviour
{
    public int numPointsAwarded = 15000;
    public Image asterick;

    // The Barb-ami Code
    // UP UP DOWN DOWN LEFT RIGHT LEFT RIGHT B A R B START!
    /*
    private KeyCode[] secretSequence = new KeyCode[]
    {
        KeyCode.UpArrow,
        KeyCode.UpArrow,
        KeyCode.DownArrow,
        KeyCode.DownArrow,
        KeyCode.LeftArrow,
        KeyCode.RightArrow,
        KeyCode.LeftArrow,
        KeyCode.RightArrow,
        KeyCode.B,
        KeyCode.A,
        KeyCode.R,
        KeyCode.B,
        KeyCode.Return
    };
    private int sequenceIndex = 0;
    */
    
    //Cheat "code" for mobile (hit all buttons in sequence)
    private static bool button1isPressed, button2isPressed, button3isPressed, button4isPressed;
    void Start()
    {
        /*
        if (PlayerPrefs.GetInt("SecretCodeUsed", 0) == 1)
            asterick.gameObject.SetActive(true);
        */
        resetButtons();
    }
    /*
    void Update()
    {
        // Index through the array for every correct key
        // Points awarded if the index reaches the end
        if (Input.anyKeyDown)
        {
            if (Input.GetKeyDown(secretSequence[sequenceIndex]))
            {
                sequenceIndex++;

                if (sequenceIndex >= secretSequence.Length)
                {
                    AwardGenomePoints();
                    sequenceIndex = 0;
                }
            }
            else
            {
                sequenceIndex = 0;
            }
        }
    }
    */
    void AwardGenomePoints()
    {
        GameManager.instance.genomePoints += numPointsAwarded;
        Debug.Log("Secret code activated! Points awarded: " + numPointsAwarded);
        PlayerPrefs.SetInt("SecretCodeUsed", 1);
        PlayerPrefs.Save();
    }


    //Secret Button Activations for Mobile
    //Hit all 4 buttons in sequence to trigger the free points
    //The sequence is Top-Bottom-Left-Right
    //As of writing buttons are located in the settings menu
    public void PressButton1()
    {
        if (button1isPressed || button2isPressed || button3isPressed || button4isPressed)
        {
            resetButtons();
        }
        else
            button1isPressed = true;
        Debug.Log("button1: " + button1isPressed);
    }
    public void PressButton2()
    {
        if (button1isPressed && !button2isPressed && !button3isPressed && !button4isPressed)
        {
            button2isPressed = true;
        }
        else
            resetButtons(); 
        Debug.Log("button2: " + button2isPressed);    
    
    }
    public void PressButton3()
    {
        if (button1isPressed && button2isPressed && !button3isPressed && !button4isPressed)
        {
            button3isPressed = true;
        }
        else
            resetButtons();
        Debug.Log("button3: " + button3isPressed);
    }
    public void PressButton4()
    {
        if (button1isPressed && button2isPressed && button3isPressed && !button4isPressed)
        {
            button4isPressed = true; //This doesn't do anything but is useful for the log
            AwardGenomePoints();
        }
        Debug.Log("button4: " + button4isPressed);
        resetButtons(); 
    }
    public void resetButtons()
    {
        button1isPressed = false;
        button2isPressed = false;
        button3isPressed = false;
        button4isPressed = false;
        Debug.Log("Buttons Reset");
    }
}

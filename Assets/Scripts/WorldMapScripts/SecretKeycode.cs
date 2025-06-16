using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SecretKeycode : MonoBehaviour
{
    public int numPointsAwarded = 15000;
    public Image asterick;
    
    // The Barb-ami Code
    // UP UP DOWN DOWN LEFT RIGHT LEFT RIGHT B A R B START!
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

    void Start()
    {
        if (PlayerPrefs.GetInt("SecretCodeUsed", 0) == 1)
            asterick.gameObject.SetActive(true);
    }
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

    void AwardGenomePoints()
    {
        GameManager.instance.genomePoints += numPointsAwarded;
        Debug.Log("Secret code activated! Points awarded: " + numPointsAwarded);
        PlayerPrefs.SetInt("SecretCodeUsed", 1);
        PlayerPrefs.Save();
    }
}

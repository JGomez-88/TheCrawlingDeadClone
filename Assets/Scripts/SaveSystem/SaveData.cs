using System.Collections;
using System.Collections.Generic;
// using UnityEditor.Build.Content;
using UnityEngine;


[System.Serializable]
public class SaveData
{
    public static SaveData current;
    public static SaveData curr
    {
        get
        {
            // Create new save data if current data is not avaliable
            if (current == null)
            {
                current = new SaveData();
            }

            // Player Profile
            current.prof = new PlayerProf();

            // Region and Wasp arrays
            current.prof.wasps = new List<wasp>();
            current.prof.region = new reg[7];

            // Save all the data in game manager
            current.saveGame();
            // return new save file
            return current;
        }
    }

    /* Things to save
     * 1. Wasps Data
     * 2. Region Data
     * 3. Game Manager
     * 4. Event Manager
     */

    public PlayerProf prof;


    public void setLoad()
    {
        current.prof.loaded = 1;
    }

    public void setUnLoad()
    {
        current.prof.loaded = 0;
    }

    // Just to setup Game Values
    public void saveGame()
    {

        if (GlobalSettings.difficulty == GameDifficulty.Easy)
        {
            prof.difficulty = 1;
        }
        if (GlobalSettings.difficulty == GameDifficulty.Normal)
        {
            prof.difficulty = 2;
        }
        if (GlobalSettings.difficulty == GameDifficulty.Hard)
        {
            prof.difficulty = 3;
        }


        // Game Manager Values
        prof.currPoints = GameManager.instance.genomePoints;
        prof.multi = GameManager.instance.genomePointsMult;

        prof.aphidCount = GameManager.instance.aphidCount;
        prof.beetleCount = GameManager.instance.beetleCount;
        prof.caterCount = GameManager.instance.caterCount;
        prof.maxHostCount = GameManager.instance.maxHostCount;
        prof.currentHostCount = GameManager.instance.currentHostCount;

        prof.currTemp = GameManager.instance.currentTemp;
        prof.maxTemp = GameManager.instance.maxTemp;

        prof.floodingSeverity = GameManager.instance.floodingSeverity;

        prof.enableWDLKeyToggle = GameManager.instance.enableWDLKeyToggle;
        prof.tutorialModeOn = GameManager.instance.tutorialModeOn;
        prof.needsToReleaseVariant = GameManager.instance.needsToReleaseVariant;
        prof.isStatsDashboardOpen = GameManager.instance.isStatsDashboardOpen;

        prof.currDay = GameManager.instance.currentDay;
        prof.currMonth = GameManager.instance.currentMonth;

        prof.noVariantsLeft = GameManager.instance.noVariantsLeft;
        prof.popupGPAward = GameManager.instance.popupGPAward;
    }


}

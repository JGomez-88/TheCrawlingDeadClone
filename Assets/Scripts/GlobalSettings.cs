using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// If looking for more settings, go to SettingsScript.cs under the MainMenu&Settings folder
public enum GameDifficulty
{
    Easy,
    Normal,
    Hard
}
public static class GlobalSettings
{
    public static GameDifficulty difficulty = GameDifficulty.Normal;
    
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroAndTutorialWDLIntro : MonoBehaviour
{
    public static bool active;

    void OnEnable()
    {
        active = true;
    }

    void OnDisable()
    {
        active = false;
    }
}

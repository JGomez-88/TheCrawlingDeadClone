using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class EctoTimeLine : MonoBehaviour
{
    [SerializeField]
    private PlayableDirector timeline;

    private void OnEnable()
    {
        timeline.Play();
    }
}

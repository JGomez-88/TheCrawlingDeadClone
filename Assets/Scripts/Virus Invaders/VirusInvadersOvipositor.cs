using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirusInvadersOvipositor : MonoBehaviour
{
    private Animator anim;

    public bool idle;
    public bool eggLay;
    private void OnEnable()
    {
        anim = GetComponent<Animator>();
        //idle = true;
        //eggLay = false;
    }

    private void Update()
    {
        anim.SetBool("Idle", idle);
        anim.SetBool("EggLay", eggLay);
    }

    public void SetEggLay()
    {
        idle = false;
        eggLay = true;
    }

    public void SetIdle()
    {
        idle = true;
        eggLay = false;
    }
}

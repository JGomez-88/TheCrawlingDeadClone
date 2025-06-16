using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoPlayerState 
{
    public float stateTimer;

    protected EctoPlayer player;
    protected EctoPlayerStateMachine stateMachine;
    protected Transform ovipositor;
    protected bool triggerCalled;

    private string animBoolName;

    public EctoPlayerState(EctoPlayer player, EctoPlayerStateMachine stateMachine, string animBoolName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }
    public virtual void Enter()
    {
        player.anim.SetBool(animBoolName, true);
        ovipositor = player.playerOvipositor;
        triggerCalled = false;
    }
    public virtual void Exit()
    {
        player.anim.SetBool(animBoolName, false);
    }
    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;
    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}

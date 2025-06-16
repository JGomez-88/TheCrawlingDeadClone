using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoHazardState 
{
    protected EctoHazardStateMachine stateMachine;
    protected EctoAI hazard;
    protected EctoPlayer player;
    protected Transform ovipositor;
    protected float stateTimer;
    protected Rigidbody2D rb;

    protected bool triggerCalled;

    public EctoHazardState(EctoAI hazard, EctoHazardStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
        this.hazard = hazard;
    }

    public virtual void Enter()
    {
        triggerCalled = false;
        rb = hazard.rb;
        player = EctoGameManager.instance.player;
        ovipositor = player.playerOvipositor;
    }

    public virtual void Exit()
    {

    }

    public virtual void Update()
    {

    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}

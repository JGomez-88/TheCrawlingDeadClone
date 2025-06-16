using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoHostState 
{

    protected EctoHostStateMachine stateMachine;
    protected EctoHost host;
    protected float stateTimer;

    protected Rigidbody2D rb;

    protected bool triggerCalled;

    public EctoHostState(EctoHost enemy, EctoHostStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
        this.host = enemy;
        
    }
    public virtual void Enter()
    {
        triggerCalled = false;
        rb = host.rb;
        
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

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoHostInfectedState : EctoHostState
{
    public EctoHostInfectedState(EctoHost enemy, EctoHostStateMachine stateMachine) : base(enemy, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        host.anim.speed *= 2;
        
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        host.SetVelocity(host.infectedMoveSpeed, rb.velocity.y);
    }
}

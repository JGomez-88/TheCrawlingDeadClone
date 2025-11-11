using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoAntPatrolState : EctoHazardState
{
    protected EctoAnt ant;
    public EctoAntPatrolState(EctoAI hazard, EctoHazardStateMachine stateMachine, EctoAnt ant) : base(hazard, stateMachine)
    {
        this.ant = ant;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        ant.SetVelocity(ant.patrolMoveSpeed, rb.velocity.y);
        
        if (player.stateMachine.currentState != player.stunnedState 
            && Vector2.Distance(ant.transform.position, ovipositor.transform.position) < 5)
        {
            if (ant.facingRight == true && ant.transform.position.x < ovipositor.transform.position.x)
                stateMachine.ChangeState(ant.attackState);
            else if (ant.facingRight == false && ant.transform.position.x > ovipositor.transform.position.x)
                stateMachine.ChangeState(ant.attackState);
        }
    }
}

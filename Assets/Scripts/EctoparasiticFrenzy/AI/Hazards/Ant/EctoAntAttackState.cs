using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoAntAttackState : EctoHazardState
{
    protected EctoAnt ant;
    Vector3 scale;
    public EctoAntAttackState(EctoAI hazard, EctoHazardStateMachine stateMachine, EctoAnt ant) : base(hazard, stateMachine)
    {
        this.ant = ant;
    }

    public override void Enter()
    {
        base.Enter();
        scale = ant.transform.localScale;
        Debug.Log("Enter Chase State");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();       
        ant.transform.position = Vector2.MoveTowards(ant.transform.position, new Vector2(ovipositor.transform.position.x, ovipositor.transform.position.y + 2), ant.attackMoveSpeed * Time.deltaTime);
        if (player.stateMachine.currentState == player.stunnedState || ovipositor.transform.position.y >= -.36f)
        {
            stateMachine.ChangeState(ant.fleeState);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoAntFleeState : EctoHazardState
{
    protected EctoAnt ant;
    public EctoAntFleeState(EctoAI hazard, EctoHazardStateMachine stateMachine, EctoAnt ant) : base(hazard, stateMachine)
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
        ant.SetVelocity(10, -10);
    }
}

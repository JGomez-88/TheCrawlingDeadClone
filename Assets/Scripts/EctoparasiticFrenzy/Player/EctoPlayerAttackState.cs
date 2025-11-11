using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoPlayerAttackState : EctoPlayerState
{
    public EctoPlayerAttackState(EctoPlayer player, EctoPlayerStateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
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
        player.MovementHandler();
        //player.CollisionHandler();


    }
}

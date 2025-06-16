using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoPlayerStunnedState : EctoPlayerState
{
    public EctoPlayerStunnedState(EctoPlayer player, EctoPlayerStateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.canInfect = false;
        Debug.Log("Player stunned!");
        player.audioSource.clip = player.stunnedSFX;
        player.audioSource.Play();
        stateTimer = 4f;
    }

    public override void Exit()
    {
        base.Exit();
        player.canInfect = true;
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0)
        {
            stateMachine.ChangeState(player.normalState);
        }
        ovipositor.transform.position = Vector2.MoveTowards(ovipositor.transform.position, new Vector2(ovipositor.transform.position.x, 2.09f), 2 * Time.deltaTime);
    }
}

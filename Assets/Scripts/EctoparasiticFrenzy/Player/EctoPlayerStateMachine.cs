using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoPlayerStateMachine
{
    public EctoPlayerState currentState {  get; private set; }


    public void Initialize(EctoPlayerState startState)
    {

        currentState = startState;
        currentState.Enter();
    }
    public void ChangeState(EctoPlayerState newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }
}

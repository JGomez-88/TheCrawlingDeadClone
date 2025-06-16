using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoHazardStateMachine 
{
    public EctoHazardState currentState { get; private set; }

    public void Initialize(EctoHazardState startState)
    {

        currentState = startState;
        currentState.Enter();
    }
    public void ChangeState(EctoHazardState newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }
}

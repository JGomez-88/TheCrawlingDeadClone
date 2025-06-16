using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoHostStateMachine 
{
    public EctoHostState currentState {  get; private set; }

    public void Initialize(EctoHostState startState)
    {
        
        currentState = startState;
        currentState.Enter();
    }
    public void ChangeState(EctoHostState newState) 
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }
    
}

using UnityEngine;

public class LumiStateMachine
{

    public LumiBaseState CurrentState { get; private set; } 
    
    public void Initialize(LumiBaseState initialState) 
    {
        CurrentState = initialState;
        CurrentState.Enter();
    }

    public void ChangeState(LumiBaseState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}

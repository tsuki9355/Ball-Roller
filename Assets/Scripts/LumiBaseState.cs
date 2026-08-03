using UnityEngine;

public abstract class LumiBaseState
{
    protected LumiController lumi;
    protected LumiStateMachine lumiStateMachine;

    public LumiBaseState(LumiController lumi, LumiStateMachine lumiStateMachine) 
    {
        this.lumi = lumi;
        this.lumiStateMachine = lumiStateMachine;

    }

    public abstract void Enter();
    public abstract void LogicUpdate();
    public abstract void PhysicsUpdate();
    public abstract void Exit();
}

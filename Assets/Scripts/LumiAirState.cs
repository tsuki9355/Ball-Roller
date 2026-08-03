using UnityEngine;

public abstract class LumiAirState : LumiBaseState
{
    protected LumiAirState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    protected bool HandleCommonAirLogic()
    {
        lumi.CheckFlip();

        if (lumi.DashPressed)
        {
            lumiStateMachine.ChangeState(lumi.DashState);
            return true;
        }

        return false;
    }

    public override void PhysicsUpdate()
    {
        lumi.rb2d.linearVelocity = new Vector2(lumi.MoveInput.x * lumi.moveSpeed, lumi.rb2d.linearVelocityY);
    }

    public override void Exit()
    {
        
    }
}

using UnityEngine;

public abstract class LumiGroundState : LumiBaseState
{
    protected LumiGroundState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    protected bool HandleCommonGroundLogic()
    {
        if (!lumi.IsGrounded() && lumi.rb2d.linearVelocityY < lumi.fallVelocityThreshold)
        {
            lumiStateMachine.ChangeState(lumi.FallState);
            return true;
        }

        return false;
    }

    public override void PhysicsUpdate()
    {

    }

    public override void Exit()
    {

    }
}

using UnityEngine;

public class LumiIdleState : LumiGroundState
{
    public LumiIdleState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    public override void Enter()
    {
        lumi.rb2d.linearVelocity = new Vector2(0, lumi.rb2d.linearVelocityY);
        lumi.anim.CrossFade("Lumi_Idle", 0.15f);
    }

    public override void LogicUpdate()
    {
        lumi.CheckFlip();
        
        if (HandleCommonGroundLogic())
        {
            return;
        }

        if (lumi.MoveInput.x != 0)
        {
            lumiStateMachine.ChangeState(lumi.MoveState);
            return;
        }

        if (lumi.JumpPressed && lumi.IsGrounded())
        {
            lumiStateMachine.ChangeState(lumi.JumpState);
            return;
        }

        if (lumi.DashPressed)
        {
            lumiStateMachine.ChangeState(lumi.DashState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        
    }
}

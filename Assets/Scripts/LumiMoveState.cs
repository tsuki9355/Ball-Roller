using UnityEngine;

public class LumiMoveState : LumiGroundState
{

    public LumiMoveState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}
    public override void Enter()
    {
        lumi.anim.CrossFade("Lumi_Run", 0.12f);
    }

    public override void LogicUpdate()
    {
        lumi.CheckFlip();
        
        if (HandleCommonGroundLogic())
        {
            return;
        }

        if (lumi.MoveInput.x == 0)
        {
            lumiStateMachine.ChangeState(lumi.IdleState);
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
        }
    }

    public override void PhysicsUpdate()
    {
        lumi.rb2d.linearVelocity = new Vector2(lumi.MoveInput.x * lumi.moveSpeed, lumi.rb2d.linearVelocityY);
    }
}

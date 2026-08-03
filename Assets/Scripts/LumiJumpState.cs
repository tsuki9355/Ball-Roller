using UnityEngine;

public class LumiJumpState : LumiAirState
{
    public LumiJumpState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    public override void Enter()
    {
        lumi.BeginJump();
        lumi.anim.Play("Lumi_Jump", 0, 0f);
    }

    public override void LogicUpdate()
    {
        if (HandleCommonAirLogic())
        {
            return;
        }

        lumi.TryApplyJumpCut();

        if (lumi.rb2d.linearVelocityY < lumi.fallVelocityThreshold)
        {
            lumiStateMachine.ChangeState(lumi.FallState);
            return;
        }

        if (lumi.JumpHeld && !lumi.JumpCutApplied && lumi.rb2d.linearVelocityY <= lumi.jumpForce * lumi.airborneVelocityRatio)
        {
            lumiStateMachine.ChangeState(lumi.AirborneState);
        }
    }
}

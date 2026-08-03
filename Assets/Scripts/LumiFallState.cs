using UnityEngine;

public class LumiFallState : LumiAirState
{
    public LumiFallState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    public override void Enter()
    {
        lumi.anim.CrossFadeInFixedTime("Lumi_Fall", lumi.airAnimationCrossfade);
    }

    public override void LogicUpdate()
    {
        if (HandleCommonAirLogic())
        {
            return;
        }

        if (lumi.IsGrounded() && lumi.rb2d.linearVelocityY <= 0.1f)
        {
            if (Mathf.Abs(lumi.MoveInput.x) > 0.01f)
            {
                lumiStateMachine.ChangeState(lumi.MoveState);
            }
            else
            {
                lumiStateMachine.ChangeState(lumi.IdleState);
            }
        }
    }
}

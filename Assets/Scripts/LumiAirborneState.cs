using UnityEngine;

public class LumiAirborneState : LumiAirState
{
    public LumiAirborneState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    public override void Enter()
    {
        lumi.MarkAirborneReached();
        lumi.anim.CrossFadeInFixedTime("Lumi_Jump_Airborne", lumi.airAnimationCrossfade);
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
        }
    }
}

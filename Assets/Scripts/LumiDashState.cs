using UnityEngine;

public class LumiDashState : LumiBaseState
{
    private float dashDuration = 0.25f;
    private float dashTimer;
    private float dashDirection;

    public LumiDashState(LumiController lumi, LumiStateMachine lumiStateMachine) : base(lumi, lumiStateMachine) {}

    public override void Enter()
    {
        dashTimer = dashDuration;
        lumi.anim.CrossFade("Lumi_Dash", 0.08f);

        if (lumi.MoveInput.x != 0)
        {
            dashDirection = Mathf.Sign(lumi.MoveInput.x);
        }
        else
        {
            dashDirection = lumi.transform.localScale.x;
        }

        lumi.rb2d.gravityScale = 0;
    }

    public override void Exit()
    {
        lumi.rb2d.linearVelocity = Vector2.zero;
    }

    public override void LogicUpdate()
    {
        dashTimer -= Time.deltaTime;
        if (dashTimer <= 0 || lumi.IsTouchingWall())
        {
            lumiStateMachine.ChangeState(lumi.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        lumi.rb2d.linearVelocity = new Vector2(dashDirection * lumi.dashSpeed, 0);
    }
}

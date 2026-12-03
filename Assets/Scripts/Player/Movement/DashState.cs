using UnityEngine;

public class DashState : PlayerState
{
    private Vector2 dashDirection;
    private float dashTimer;

    public DashState(PlayerController player, StateMachine stateMachine)
        : base(player, stateMachine) { }

    public override void Enter()
    {
        dashDirection = player.GetFacingVector();
        dashTimer = player.DashDuration;

        player.Animator.Play("Dash_" + player.FacingDirection);
    }

    public override void LogicUpdate()
    {
        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0f)
        {
            stateMachine.ChangeState(player.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        player.Move(dashDirection, player.DashSpeed);
    }

    public override void Exit()
    {
        player.StartDashCooldown();
    }
}
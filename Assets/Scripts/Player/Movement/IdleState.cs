using UnityEngine;

public class IdleState : PlayerState
{
    public IdleState(PlayerController player, StateMachine stateMachine)
        : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        player.Move(Vector2.zero,0f);
        player.Animator.Play("Idle_" + player.FacingDirection);
    }

    public override void LogicUpdate()
{
    if (player.DashPressed && player.CanDash)
    {
        stateMachine.ChangeState(player.DashState);
        return;
    }
    if (player.AttackPressed)
       {
        stateMachine.ChangeState(player.MeelEntryState);
        return;
       }
       if (player.AimPressed)
       {
        stateMachine.ChangeState(player.GunState);
         return;
    }

    if (player.MoveInput != Vector2.zero)
    {
        stateMachine.ChangeState(player.RunState);
    }
}
}
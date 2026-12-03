using UnityEngine;

public class RunState : PlayerState
{
    public RunState(PlayerController player, StateMachine stateMachine)
        : base(player, stateMachine)
    {
    }
       private string currentDirection;

    public override void Enter()
    {
           player.SetFacingDirection(player.MoveInput);
            PlayRunAnimation();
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

       if (player.MoveInput == Vector2.zero)
       {
        stateMachine.ChangeState(player.IdleState);
         return;
       }
       if (player.AimPressed)
       {
        stateMachine.ChangeState(player.GunState);
         return;
       }

          player.SetFacingDirection(player.MoveInput);

        if (player.FacingDirection != currentDirection)
        {
          PlayRunAnimation();
         }
       

       player.SetFacingDirection(player.MoveInput);
    }

    public override void PhysicsUpdate()
    {
        player.Move(player.MoveInput, player.MoveSpeed);
    }

    public override void Exit()
    {
        player.Move(Vector2.zero, 0f);
    }
    public void PlayRunAnimation(){
       currentDirection = player.FacingDirection;
        player.Animator.Play("Run_" + currentDirection);
    }
}
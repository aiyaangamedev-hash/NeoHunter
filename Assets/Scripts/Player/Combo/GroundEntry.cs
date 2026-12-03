using UnityEngine;

public class GroundEntry : MeelBaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GroundEntry(PlayerController player, StateMachine stateMachine)
        :  base(player, stateMachine) {}

    public override void Enter()
    {
        shouldCombo = false;
        duration = 0.3f;
        attackTimer = duration;

        player.Animator.Play("Attack1_" + player.FacingDirection);
    }

    // Update is called once per frame
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
        if(attackTimer <= 0f){

            if(shouldCombo)
            {
                stateMachine.ChangeState(player.GroundFinisher);
            }
            else{
                stateMachine.ChangeState(player.IdleState);
            }
        }
    }
}

using UnityEngine;

public class GroundFinisher : MeelBaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     public GroundFinisher(PlayerController player,
                          StateMachine stateMachine)
        : base(player, stateMachine) {}
     
     public override void Enter()
    {
        shouldCombo = false;
        duration = 0.2f;
        attackTimer = duration;

        player.Animator.Play("Attack3_" + player.FacingDirection);

    }

    // Update is called once per frame
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
        if(attackTimer <= 0f)
        {
               
                stateMachine.ChangeState(player.IdleState);

        }
    }
}


using UnityEngine;

public class GunState : PlayerState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GunState(PlayerController player, StateMachine stateMachine)
        : base(player, stateMachine) { }


    public override void Enter() { 

        player.GunSprite.enabled = true;
        player.Animator.Play("GunIdle_" + player.FacingDirection);

     }

    public override void LogicUpdate(){


        player.AimGun();

        if(player.AttackPressed){

             player.Shoot();
        }
        if(!player.AimPressed) {

            stateMachine.ChangeState(player.IdleState);
            return;

        }
    } 

    public override void Exit(){

        player.GunSprite.enabled = false;
    }
}

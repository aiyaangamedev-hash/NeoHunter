using UnityEngine;

public class MeelBaseState : PlayerState
{
    public float duration;
    protected bool shouldCombo;
    protected int attackIndex;
    protected float attackTimer;

    public MeelBaseState(PlayerController player,
                         StateMachine stateMachine)
        : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
    }

    public override void LogicUpdate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            shouldCombo = true;
        }

        attackTimer -= Time.deltaTime;
    }

    public override void Exit()
    {
    }
}
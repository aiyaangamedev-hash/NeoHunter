public class MeleeEntryState : PlayerState
{
    public MeleeEntryState(PlayerController player,
                           StateMachine stateMachine)
        : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        stateMachine.ChangeState(player.GroundEntry);
    }
}
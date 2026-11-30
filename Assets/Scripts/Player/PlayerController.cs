using UnityEngine.InputSystem;

public class PlayerController : IState
{
    PlayerMove playerMove;
    InputAction moveAction;

    InputAction hideAction;

    InputAction stepAction;

    public PlayerController(PlayerMove playerMove,InputAction moveAction,InputAction hideAction,InputAction stepAction)
    {
        this.playerMove = playerMove;
        this.moveAction = moveAction;
        this.hideAction = hideAction;
        this.stepAction = stepAction;
    }

    public void Enter()
    {
        
    }

    public void Exit()
    {
       
    }

    public void Update(StateMachine stateMachine)
    {
        if(stepAction.WasPerformedThisFrame())
        {
            return;
        }

        if(hideAction.WasPressedThisFrame())
        {
            return;
        }

        playerMove.Move(moveAction);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : IState
{
    readonly PlayerMove playerMove;

    readonly InputAction moveAction;

    readonly InputAction hideAction;

    readonly InputAction stepAction;

    readonly float stepCoolTime;

    float stepCoolTimer;

    public PlayerController(PlayerMove playerMove, InputAction moveAction, InputAction hideAction, InputAction stepAction)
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
        if (stepCoolTimer < stepCoolTime)
        {
            stepCoolTimer += Time.deltaTime;
        }
        else if (stepAction.WasPerformedThisFrame())
        {
            stepCoolTimer = 0.0f;
            stateMachine.ChangeState<PlayerStepAction>();
            return;
        }

        if (hideAction.WasPressedThisFrame())
        {
            stateMachine.ChangeState<PlayerHideAction>();
            return;
        }

        playerMove.Move(moveAction.ReadValue<Vector2>());
    }
}

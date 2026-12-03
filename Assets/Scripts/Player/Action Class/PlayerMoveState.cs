using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveState : IState
{
    readonly InputAction moveAction;

    readonly InputAction hideAction;

    readonly InputAction stepAction;

    readonly float stepCoolTime;

    readonly Rigidbody rigidbody3d;

    readonly float rotationSpeed;

    readonly float moveSpeed;

    float stepCoolTimer;

    public PlayerMoveState(
        InputAction moveAction, InputAction hideAction, InputAction stepAction,
        Rigidbody rigidbody3d, float moveSpeed, float rotationSpeed, float stepCoolTime)
    {
        this.moveAction = moveAction;
        this.hideAction = hideAction;
        this.stepAction = stepAction;
        this.moveSpeed = moveSpeed;
        this.rotationSpeed = rotationSpeed;
        this.rigidbody3d = rigidbody3d;
        this.stepCoolTime = stepCoolTime;

        stepCoolTimer = stepCoolTime;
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
            stateMachine.ChangeState<PlayerStepState>();
            return;
        }

        if (hideAction.WasPressedThisFrame())
        {
            stateMachine.ChangeState<PlayerHideState>();
            return;
        }

        Vector2 direction = moveAction.ReadValue<Vector2>();

        // カメラ基準で移動方向を計算
        Camera mainCamera = Camera.main;

        Vector3 cameraForward = mainCamera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        Vector3 cameraRight = mainCamera.transform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();

        // カメラ基準での移動方向
        Vector3 moveDirection = (cameraRight * direction.x + cameraForward * direction.y).normalized;

        // 移動
        rigidbody3d.linearVelocity = new Vector3(moveDirection.x, 0f, moveDirection.z) * moveSpeed;

        float rotation = direction.x * rotationSpeed;
        rigidbody3d.angularVelocity = new Vector3(0f, rotation, 0f);
    }
}

using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] PlayerInputManager inputManager;

    [SerializeField] PlayerMoveStats playerMove;

    [SerializeField] PlayerStepActionStats stepStats;

    [SerializeField] PlayerHideStats hideStats;

    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new PlayerMoveState(
            inputManager.MoveAction, 
            inputManager.HideAction, 
            inputManager.StepAction,
            playerMove.Rigidbody3d, 
            playerMove.MoveSpped,
            playerMove.RotationSpeed,
            stepStats.StepCoolTime));

        stateMachine.Register(new PlayerStepState(
            transform,
            stepStats.Rigidbody3d,
            stepStats.StepDistance,
            stepStats.WallCollisionToleranceRange,
            stepStats.StepTime,
            stepStats.PlayerAlterEgoManager,
            stepStats.AlterEgoTime));

        stateMachine.Register(new PlayerHideState(
            hideStats.HideTransform,
            hideStats.RayPoints,
            hideStats.RayOriginYOffset,
            hideStats.WallDistance,
            inputManager.HideAction,
            hideStats.Rigidbody3d
            ));

        stateMachine.SetInitialState<PlayerMoveState>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] PlayerInputManager inputManager;

    [SerializeField] PlayerMove playerMove;

    [SerializeField] PlayerStepActionStats stepActionStats;

    [SerializeField] PlayerHideStats hideStats;

    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new PlayerController(
            playerMove,
            inputManager.MoveAction, inputManager.HideAction, inputManager.StepAction));

        stateMachine.Register(new PlayerStepAction(
            transform,
            stepActionStats.Rigidbody3d,
            stepActionStats.StepDistance,
            stepActionStats.WallCollisionToleranceRange,
            stepActionStats.StepTime,
            stepActionStats.PlayerAlterEgoManager,
            stepActionStats.AlterEgoTime));

        stateMachine.Register(new PlayerHideAction(
            hideStats.HideTransform,
            hideStats.RayPoints,
            hideStats.RayOriginYOffset,
            hideStats.WallDistance,
            inputManager.HideAction,
            hideStats.Rigidbody3d
            ));

        stateMachine.SetInitialState<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

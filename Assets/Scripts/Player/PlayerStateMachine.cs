using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] PlayerInputManager inputManager;

    [SerializeField] PlayerMove playerMove;

    [SerializeField] PlayerStepActionStats playerStepActionStats;

    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new PlayerController(
            playerMove,
            inputManager.MoveAction, inputManager.HideAction, inputManager.StepAction));

        stateMachine.SetInitialState<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

using UnityEngine.InputSystem;

public class PlayerController : IState
{
    PlayerMove playerMove;
    InputAction moveAction;

    InputAction hideAction;

    InputAction stepAction;

<<<<<<< HEAD
    public PlayerController(PlayerMove playerMove,InputAction moveAction,InputAction hideAction,InputAction stepAction)
=======
    [SerializeField] float moveSpeed = 5.0f;

    [SerializeField] float stepDistance = 7.0f;

    [SerializeField] float coolTime = 2f;

    [SerializeField] bool invincibilityFlag = true;

    [SerializeField] float stepTime = 0.5f;

    [SerializeField] Rigidbody rigidbody3d;

    [SerializeField] Transform playerObject;

    [SerializeField] PlayerAlterEgoManager playerAlterEgoManager;

    float alterEgoTime;

    [SerializeField] float wallCollisionToleranceRange = 0.5f; // 壁判定の範囲

    float coolTimer = 0f;

    Vector3 stepPosition;

    bool stepFlag = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
>>>>>>> feature/enemy-to-chase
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

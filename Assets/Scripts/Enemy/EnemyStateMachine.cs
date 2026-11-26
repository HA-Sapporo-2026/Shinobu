using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] EnemyNormalStats enemyNormalStats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new EnemyMove(enemyNormalStats.Transform,enemyNormalStats.Waypoint,
            enemyNormalStats.Rigidbody3d,enemyNormalStats.MoveSpeed,enemyNormalStats.EnemyViewing));

        //stateMachine.Regiser(new MoveState(moveAction, transform));

        stateMachine.SetInitialState<EnemyMove>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

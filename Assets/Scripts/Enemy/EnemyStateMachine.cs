using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] EnemyNormalStats enemyNormalStats;

    [SerializeField] EnemyChaseStats enemyChaseStats;

    [SerializeField] EnemyViewing enemyViewing;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new EnemyMove(
            enemyNormalStats.Transform,  enemyNormalStats.Waypoint,
            enemyNormalStats.Rigidbody3d,enemyNormalStats.MoveSpeed,
            enemyViewing));

        stateMachine.Register(new EnemyChase(
            enemyChaseStats.NavMeshAgent,
            enemyChaseStats.Target, 
            enemyViewing));

        stateMachine.Register(new EnemyLoss(
            enemyNormalStats.Waypoint[0],
            enemyChaseStats.NavMeshAgent, 
            enemyViewing,transform));

        stateMachine.SetInitialState<EnemyMove>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

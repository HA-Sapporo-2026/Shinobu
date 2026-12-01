using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] EnemyNormalStats enemyNormalStats;

    [SerializeField] EnemyChaseStats enemyChaseStats;

    [SerializeField] EnemyLossStats enemyLossStats;

    [SerializeField] EnemyViewing enemyViewing;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new EnemyMove(
            enemyNormalStats.Transform,  enemyNormalStats.Waypoint,
            enemyNormalStats.Rigidbody3d,enemyNormalStats.MoveSpeed,
            enemyViewing,
            enemyNormalStats.SearchAngle,enemyNormalStats.SearchDistance,
            enemyNormalStats.RookTime));

        stateMachine.Register(new EnemyChase(
            enemyChaseStats.NavMeshAgent,
            enemyChaseStats.Target, 
            enemyViewing,
            enemyChaseStats.SearchAngle, enemyChaseStats.SearchDistance));

        stateMachine.Register(new EnemyLoss(
            enemyNormalStats.Waypoint[0],
            enemyLossStats.NavMeshAgent, 
            enemyViewing,transform,
            enemyLossStats.SearchAngle,enemyLossStats.SearchDistance));

        stateMachine.SetInitialState<EnemyMove>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

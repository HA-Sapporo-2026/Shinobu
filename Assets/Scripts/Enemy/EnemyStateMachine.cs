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
            enemyViewing.HitColliders));

        stateMachine.Register(new EnemyChase(enemyChaseStats.NavMeshAgent,enemyChaseStats.Target));

        stateMachine.SetInitialState<EnemyMove>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

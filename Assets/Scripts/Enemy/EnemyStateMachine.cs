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

<<<<<<< HEAD
=======
    EnemyManager enemyManager;

>>>>>>> feature/enemy-to-chase-v2

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();

<<<<<<< HEAD
=======
        enemyManager = FindFirstObjectByType<EnemyManager>();

        EnemyRouteData routeData = GetComponent<EnemyRouteData>();

        // WayPointの座標を配列に保存
        Vector3[] waypoint = routeData.GetWaypoints();

        if (waypoint == null || waypoint.Length == 0)
        {
            Debug.LogError("WayPointが設定されていません。", this);
            return;
        }

>>>>>>> feature/enemy-to-chase-v2
        stateMachine.Register(new EnemyMove(
            enemyNormalStats.Transform,  enemyNormalStats.Waypoint,
            enemyNormalStats.Rigidbody3d,enemyNormalStats.MoveSpeed,
            enemyViewing,
            enemyNormalStats.SearchAngle,enemyNormalStats.SearchDistance,
            enemyNormalStats.RookTime));

        stateMachine.Register(new EnemyChase(
            enemyChaseStats.NavMeshAgent,
<<<<<<< HEAD
            enemyChaseStats.Target, 
=======
            enemyManager.Traget,
>>>>>>> feature/enemy-to-chase-v2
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

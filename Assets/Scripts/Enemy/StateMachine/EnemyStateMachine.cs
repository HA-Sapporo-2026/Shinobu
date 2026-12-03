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

    EnemyManager enemyManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();

        enemyManager = FindFirstObjectByType<EnemyManager>();

        EnemyRouteData routeData = GetComponent<EnemyRouteData>();

        // WayPointの座標を配列に保存
        Vector3[] waypoint = routeData.GetWaypoints();

        if (waypoint == null || waypoint.Length == 0)
        {
            Debug.LogError("WayPointが設定されていません。", this);
            return;
        }

        stateMachine.Register(new EnemyMoveState(
            enemyNormalStats.Transform,
            waypoint,
            enemyNormalStats.Rigidbody3d,
            enemyNormalStats.MoveSpeed,
            enemyViewing,
            enemyNormalStats.SearchAngle,
            enemyNormalStats.SearchDistance,
            enemyNormalStats.RookTime
        ));

        stateMachine.Register(new EnemyChaseState(
            enemyChaseStats.NavMeshAgent,
            enemyManager.Traget,
            enemyViewing,
            enemyChaseStats.SearchAngle,
            enemyChaseStats.SearchDistance
        ));

        stateMachine.Register(new EnemyLossState(
            waypoint[0],
            enemyLossStats.NavMeshAgent,
            enemyViewing,
            transform,
            enemyLossStats.SearchAngle,
            enemyLossStats.SearchDistance
        ));

        stateMachine.SetInitialState<EnemyMoveState>();

        // WayPointの親オブジェクトを削除
        if (routeData.WaypointParent != null)
        {
            Destroy(routeData.WaypointParent.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

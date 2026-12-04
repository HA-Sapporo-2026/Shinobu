using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    StateMachine stateMachine;

    [SerializeField] EnemyNormalStats enemyNormalStats;

    [SerializeField] EnemyChaseStats enemyChaseStats;

    [SerializeField] EnemyLossStats enemyLossStats;

    [SerializeField] EnemyAliisStats enemyAliisStats;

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

        // WayPointのGameObjectを削除
        routeData.DeleteWaypoints();

        if (waypoint == null || waypoint.Length == 0)
        {
            Debug.LogError("WayPointが設定されていません。", this);
            return;
        }

        stateMachine.Register(new EnemyMove(
            enemyNormalStats.Transform,
            waypoint,
            enemyNormalStats.Rigidbody3d,
            enemyNormalStats.MoveSpeed,
            enemyViewing,
            enemyNormalStats.SearchAngle,
            enemyNormalStats.SearchDistance,
            enemyNormalStats.RookTime));

        stateMachine.Register(new EnemyChase(
            enemyChaseStats.NavMeshAgent,
            enemyManager.Target,
            enemyViewing,
            enemyChaseStats.SearchAngle, enemyChaseStats.SearchDistance));

        stateMachine.Register(new EnemyLoss(
            waypoint[0],
            enemyLossStats.NavMeshAgent, 
            enemyViewing,transform,
            enemyLossStats.SearchAngle,enemyLossStats.SearchDistance));

        stateMachine.Register(new EnemyAliisState(
            transform,
            enemyAliisStats.Rigidbody3d,
            enemyViewing,
            enemyAliisStats.JumpTime,
            enemyAliisStats.JumpHeight
            ));


        stateMachine.SetInitialState<EnemyMove>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }
}

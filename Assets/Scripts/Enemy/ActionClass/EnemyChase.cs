using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;

public class EnemyChase : IState
{
    readonly GameObject target;

    readonly NavMeshAgent navMeshAgent;

    readonly EnemyViewing enemyViewing;

    readonly float searchAngle;

    readonly GameObject traget;

    readonly float searchDistance;

    public EnemyChase(NavMeshAgent navMeshAgent,GameObject traget, EnemyViewing enemyViewing,
        float searchAngle, float searchDistance)
    {
        this.navMeshAgent = navMeshAgent;
        this.traget = traget;
        this.enemyViewing = enemyViewing;
        this.searchAngle = searchAngle;
        this.searchDistance = searchDistance;
    }

    public void Enter()
    {
        navMeshAgent.enabled = true;
    }

    public void Exit()
    {
        navMeshAgent.enabled = false;
    }

    public void Update(StateMachine stateMachine)
    {
        if (target != null && enemyViewing.TryGetPlayerInRange(searchAngle, searchDistance))
        {
            navMeshAgent.destination = target.gameObject.transform.position;
        }

        if (!enemyViewing.TryGetPlayerInRange(searchAngle, searchDistance))
        {
            stateMachine.ChangeState<EnemyLoss>();
        }
    }

   
}

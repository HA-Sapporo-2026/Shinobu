using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;

public class EnemyChaseState : IState
{
    readonly GameObject target;

    readonly NavMeshAgent navMeshAgent;

    readonly EnemyViewing enemyViewing;

    readonly float searchAngle;

    readonly float searchDistance;

    HashSet<Collider> collider;

    public EnemyChaseState(NavMeshAgent navMeshAgent,GameObject target, EnemyViewing enemyViewing,
        float searchAngle, float searchDistance)
    {
        this.navMeshAgent = navMeshAgent;
        this.target = target;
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
        if (target != null)
        {
            navMeshAgent.destination = target.transform.position;
        }

        collider = enemyViewing.ColliderGet(searchAngle,searchDistance);

        Collider playerCollider = collider?.FirstOrDefault(c => c.gameObject.name == "Player");

        if (playerCollider == null)
        {
            stateMachine.ChangeState<EnemyLossState>();
        }
    }

   
}

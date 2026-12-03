using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class EnemyLossState : IState
{
    readonly Vector3 position;

    readonly NavMeshAgent navMeshAgent;

    readonly EnemyViewing enemyViewing;

    readonly Transform transform;

    readonly float searchAngle;

    readonly float searchDistance;

    HashSet<Collider> collider;


    public EnemyLossState(Vector3 position,NavMeshAgent navMeshAgent,EnemyViewing enemyViewing,
        Transform transform, float searchAngle, float searchDistance)
    {
        this.position = position;
        this.navMeshAgent = navMeshAgent;
        this.enemyViewing = enemyViewing;
        this.transform = transform;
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
        if (position != null)
        {
            navMeshAgent.destination = position;
        }

        collider = enemyViewing.ColliderGet(searchAngle, searchDistance);

        Collider playerCollider = collider?.FirstOrDefault(c => c.gameObject.name == "Player");

        if (playerCollider != null)
        {
            stateMachine.ChangeState<EnemyChaseState>();
        }

        if (Mathf.Abs(transform.position.magnitude - position.magnitude) < 0.5f)
        {
            stateMachine.ChangeState<EnemyMoveState>();
        }
    }
}

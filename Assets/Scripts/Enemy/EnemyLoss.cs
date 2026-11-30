using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class EnemyLoss : IState
{
    readonly Vector3 position;

    readonly NavMeshAgent navMeshAgent;

    readonly EnemyViewing enemyViewing;

    readonly Transform transform;

    HashSet<Collider> collider;


    public EnemyLoss(Vector3 position,NavMeshAgent navMeshAgent,EnemyViewing enemyViewing,
        Transform transform)
    {
        this.position = position;
        this.navMeshAgent = navMeshAgent;
        this.enemyViewing = enemyViewing;
        this.transform = transform;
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

        collider = enemyViewing.ColliderGet(90,5);

        Collider playerCollider = collider?.FirstOrDefault(c => c.gameObject.name == "Player");

        if (playerCollider != null)
        {
            stateMachine.ChangeState<EnemyChase>();
        }

        if (Mathf.Abs(transform.position.magnitude - position.magnitude) < 0.5f)
        {
            stateMachine.ChangeState<EnemyMove>();
        }
    }
}

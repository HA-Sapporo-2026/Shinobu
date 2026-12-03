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

    readonly float searchDistance;

    HashSet<Collider> collider;

    public EnemyChase(NavMeshAgent navMeshAgent,GameObject target, EnemyViewing enemyViewing,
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
<<<<<<< HEAD
        if (target != null)
        {
            navMeshAgent.destination = target.transform.position;
        }

        collider = enemyViewing.ColliderGet(searchAngle,searchDistance);

        Collider playerCollider = collider?.FirstOrDefault(c => c.gameObject.name == "Player");

        if (playerCollider == null)
=======
        if (target != null && enemyViewing.TryGetPlayerInRange(searchAngle, searchDistance))
        {
            navMeshAgent.destination = target.gameObject.transform.position;
        }

        if (!enemyViewing.TryGetPlayerInRange(searchAngle, searchDistance))
>>>>>>> feature/enemy-to-chase-v2
        {
            stateMachine.ChangeState<EnemyLoss>();
        }
    }

   
}

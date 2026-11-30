using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;

public class EnemyChase : IState
{
    readonly GameObject target;

    readonly NavMeshAgent navMeshAgent;

    readonly EnemyViewing enemyViewing;

    HashSet<Collider> collider;

    public EnemyChase(NavMeshAgent navMeshAgent,GameObject target, EnemyViewing enemyViewing)
    {
        this.navMeshAgent = navMeshAgent;
        this.target = target;
        this.enemyViewing = enemyViewing;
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

        collider = enemyViewing.ColliderGet(360,10);

        Collider playerCollider = collider?.FirstOrDefault(c => c.gameObject.name == "Player");

        if (playerCollider == null)
        {
            stateMachine.ChangeState<EnemyLoss>();
        }
    }

  
}

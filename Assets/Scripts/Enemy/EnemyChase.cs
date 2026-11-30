using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : IState
{
    GameObject target;
    NavMeshAgent navMeshAgent;

    public EnemyChase(NavMeshAgent navMeshAgent,GameObject target)
    {
        this.navMeshAgent = navMeshAgent;
        this.target = target;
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
        if (target)
        {
            navMeshAgent.destination = target.transform.position;
        }
    }

  
}

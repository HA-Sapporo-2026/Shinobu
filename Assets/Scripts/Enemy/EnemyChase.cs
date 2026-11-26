using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public GameObject target;
    public NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (target)
        {
            agent.destination = target.transform.position;
        }
    }
}

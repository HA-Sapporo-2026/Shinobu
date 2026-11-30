using UnityEngine;
using UnityEngine.AI;

public class EnemyChaseStats : MonoBehaviour
{
    [SerializeField] GameObject target;

    [SerializeField] NavMeshAgent navMeshAgent;

    public GameObject Target => target;

    public NavMeshAgent NavMeshAgent => navMeshAgent;
}

using UnityEngine;
using UnityEngine.AI;

public class EnemyChaseStats : MonoBehaviour
{
    [SerializeField] GameObject target;

    [SerializeField] NavMeshAgent navMeshAgent;

    [SerializeField, Range(0f, 360f)] float searchAngle;

    [SerializeField] float searchDistance;

    public GameObject Target => target;

    public NavMeshAgent NavMeshAgent => navMeshAgent;

    public float SearchAngle => searchAngle;

    public float SearchDistance => searchDistance;
}

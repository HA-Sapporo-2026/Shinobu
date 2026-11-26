using UnityEngine;

public class EnemyNormalStats : MonoBehaviour
{
    [SerializeField] Vector3[] waypoint;

    [SerializeField] Rigidbody rigidbody3d;

    [SerializeField] float moveSpeed;

    [SerializeField] EnemyViewing enemyViewing;

    public Vector3[] Waypoint => waypoint;

    public Transform Transform => transform;

    public Rigidbody Rigidbody3d => rigidbody3d;

    public float MoveSpeed => moveSpeed;

    public EnemyViewing EnemyViewing => enemyViewing;
}


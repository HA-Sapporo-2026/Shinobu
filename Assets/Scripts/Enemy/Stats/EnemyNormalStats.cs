using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class EnemyNormalStats : MonoBehaviour
{
    [SerializeField] Vector3[] waypoint;

    [SerializeField] Rigidbody rigidbody3d;

    [SerializeField] float moveSpeed;

    [SerializeField, Range(0f, 360f)] float searchAngle;

    [SerializeField] float searchDistance;

    [SerializeField] float rookTime;

    public Vector3[] Waypoint => waypoint;

    public Transform Transform => transform;

    public Rigidbody Rigidbody3d => rigidbody3d;

    public float MoveSpeed => moveSpeed;

    public float SearchAngle => searchAngle;

    public float SearchDistance => searchDistance;

    public float RookTime => rookTime;
}


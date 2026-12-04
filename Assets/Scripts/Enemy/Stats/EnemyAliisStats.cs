using UnityEngine;

public class EnemyAliisStats : MonoBehaviour
{
    [SerializeField] Rigidbody rigidbody3d;

    [SerializeField] float jumpHeight;

    [SerializeField] float jumpTime;

    public Rigidbody Rigidbody3d => rigidbody3d;

    public float JumpHeight => jumpHeight;

    public float JumpTime => jumpTime;
}

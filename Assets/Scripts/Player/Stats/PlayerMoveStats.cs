
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMoveStats : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] Rigidbody rigidbody3d;
    [SerializeField] float rotationSpeed;

    public float MoveSpped => moveSpeed;

    public Rigidbody Rigidbody3d => rigidbody3d;

    public float RotationSpeed => rotationSpeed;
}

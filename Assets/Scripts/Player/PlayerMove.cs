
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] Rigidbody rigidbody3d;
    [SerializeField] float rotationSpeed;

    public void Move(InputAction moveAction)
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        // 左右入力による回転
        if (input.x != 0)
        {
            float rotation = input.x * rotationSpeed * Time.deltaTime;

            transform.Rotate(0f, rotation, 0f);
        }

        // 前後移動
        Vector3 moveDirection = transform.forward;

        rigidbody3d.linearVelocity =
            moveDirection * moveSpeed * input.y;
    }
}

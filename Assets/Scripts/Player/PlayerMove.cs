using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] float moveSpeed;

    [SerializeField] Rigidbody rigidbody3d;

    public void Move(InputAction moveAction)
    {
        Vector3 cameraForward = Vector3.Scale(Camera.main.transform.forward, new Vector3(1, 0, 1)).normalized;

        Vector3 moveForward = cameraForward * moveAction.ReadValue<Vector2>().y
                    + Camera.main.transform.right * moveAction.ReadValue<Vector2>().x;

        Vector3 moveDistance = new Vector3(
            moveAction.ReadValue<Vector2>().x,
            0.0f,
            moveAction.ReadValue<Vector2>().y);

        // 入力が0なら処理を終わる
        if (moveDistance == Vector3.zero)
        {
            rigidbody3d.linearVelocity = Vector3.zero;
            return;
        }

        transform.rotation = Quaternion.LookRotation(moveDistance);

        rigidbody3d.linearVelocity  = moveForward * moveSpeed
            + new Vector3(0.0f,rigidbody3d.linearVelocity.y,0.0f);
    }
    
}

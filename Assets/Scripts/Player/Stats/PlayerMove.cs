
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] Rigidbody rigidbody3d;
    [SerializeField] float rotationSpeed;

    public void Move(Vector2 direction)
    {
        // カメラ基準で移動方向を計算
        Camera mainCamera = Camera.main;

        Vector3 cameraForward = mainCamera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        Vector3 cameraRight = mainCamera.transform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();

        // カメラ基準での移動方向
        Vector3 moveDirection = (cameraRight * direction.x + cameraForward * direction.y).normalized;

        // 移動
        rigidbody3d.linearVelocity = new Vector3(moveDirection.x, 0f, moveDirection.z) * moveSpeed;

        float rotation = direction.x * rotationSpeed;
        rigidbody3d.angularVelocity = new Vector3(0f, rotation, 0f);
    }
}

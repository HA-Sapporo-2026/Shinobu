
using UnityEngine;

public class CameraTargetController : MonoBehaviour
{
    [Header("追従対象")]
    [SerializeField] private Transform player;

    [Header("位置設定")]
    [SerializeField] private float height = 1.2f;

    [Header("回転設定")]
    [SerializeField] private float rotationSmoothTime = 0.3f;

    private float rotationVelocity;

    private void LateUpdate()
    {
        if (player == null) return;

        // プレイヤーの位置に追従
        transform.position =
            player.position + Vector3.up * height;

        // プレイヤーのY軸回転を取得
        float targetAngle = player.eulerAngles.y;

        // 滑らかに回転
        float currentAngle = Mathf.SmoothDampAngle(
            transform.eulerAngles.y,
            targetAngle,
            ref rotationVelocity,
            rotationSmoothTime
        );

        transform.rotation =
            Quaternion.Euler(0f, currentAngle, 0f);
    }
}

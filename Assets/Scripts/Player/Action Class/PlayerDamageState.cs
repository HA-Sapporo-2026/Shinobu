
using UnityEngine;

public class PlayerDamageState : IState
{
    readonly Transform transform;

    readonly Rigidbody rigidbody3d;

    readonly float damageTime;

    readonly float knockbackDistance;

    readonly float rotationSpeed;

    int health;

    float damageTimer;

    Transform target;

    Vector3 startPosition;

    Vector3 knockbackDirection;

    public PlayerDamageState(
        Transform transform,
        Rigidbody rigidbody3d,
        float damageTime,
        float knockbackDistance,
        float rotationSpeed,
        int health)
    {
        this.transform = transform;
        this.rigidbody3d = rigidbody3d;
        this.damageTime = damageTime;
        this.knockbackDistance = knockbackDistance;
        this.rotationSpeed = rotationSpeed;
        this.health = health;
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    public void Enter()
    {
        // HP減少
        health--;

        if (health <= 0)
        {
            Debug.Log("死");
        }

        damageTimer = 0.0f;

        // ノックバック開始位置
        startPosition = rigidbody3d.position;

        if (target == null)
            return;

        // 敵から離れる方向
        knockbackDirection =
            (transform.position - target.position).normalized;

        // 水平方向だけにする
        knockbackDirection.y = 0;

        knockbackDirection.Normalize();
    }

    public void Exit()
    {
        rigidbody3d.linearVelocity = Vector3.zero;
    }

    public void Update(StateMachine stateMachine)
    {
        damageTimer += Time.deltaTime;

        // ノックバックの進行度
        float progress = Mathf.Clamp01(damageTimer / damageTime);

        // 移動先を計算
        Vector3 destination =
            startPosition + knockbackDirection * knockbackDistance;

        // ノックバック移動
        rigidbody3d.MovePosition(
            Vector3.Lerp(startPosition, destination, progress)
        );

        // ノックバック方向を向く
        if (knockbackDirection != Vector3.zero)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(knockbackDirection);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // ダメージ状態終了
        if (damageTimer >= damageTime)
        {
            stateMachine.ChangeState<PlayerMoveState>();
        }
    }
}

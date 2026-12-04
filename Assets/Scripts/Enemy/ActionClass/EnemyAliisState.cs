using UnityEngine;

public class EnemyAliisState : IState
{
    readonly EnemyViewing enemyViewing;
    readonly Rigidbody rigidbody3d;
    readonly float jumpHeight;
    readonly float jumpTime;

    float jumpPower;
    float gravity;

    public EnemyAliisState(
        Transform transform,
        Rigidbody rigidbody3d,
        EnemyViewing enemyViewing,
        float jumpTime,
        float jumpHeight)
    {
        this.enemyViewing = enemyViewing;
        this.jumpTime = jumpTime;
        this.rigidbody3d = rigidbody3d;
        this.jumpHeight = jumpHeight;
    }

    public void Enter()
    {
        rigidbody3d.linearVelocity = Vector3.zero;

        // ジャンプの初速度
        jumpPower = (2.0f * jumpHeight) / jumpTime;

        // ジャンプ用の重力
        gravity = (-2.0f * jumpHeight) / (jumpTime * jumpTime);

        // ジャンプ開始時に一度だけ上方向の速度を設定
        Vector3 velocity = rigidbody3d.linearVelocity;
        velocity.y = jumpPower;
        rigidbody3d.linearVelocity = velocity;
    }

    public void Exit()
    {
    }

    public void Update(StateMachine stateMachine)
    {
        // 重力によって徐々に速度を減少させる
        Vector3 velocity = rigidbody3d.linearVelocity;

        velocity.y += gravity * Time.deltaTime;

        rigidbody3d.linearVelocity = velocity;
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyMoveState : IState
{
    readonly Transform transform;

    readonly Vector3[] waypoint;

    readonly Rigidbody rigidbody3d;

    readonly EnemyViewing enemyViewing;

    readonly float moveSpeed;

    readonly float searchAngle;

    readonly float searchDistance;

    readonly float time;

    int counter = 0;

    int roundTrip = 1;

    bool arrivalFlag = true;

    float timer = 0;

    Quaternion startRotation;

    HashSet<Collider> collider;

    public EnemyMoveState(Transform transform, Vector3[] waypoint, Rigidbody rigidbody3d, float moveSpeed,
         EnemyViewing enemyViewing, float searchAngle, float searchDistance, float time)
    {
        this.transform = transform;
        this.waypoint = waypoint;
        this.rigidbody3d = rigidbody3d;
        this.moveSpeed = moveSpeed;
        this.enemyViewing = enemyViewing;
        this.searchAngle = searchAngle;
        this.searchDistance = searchDistance;
        this.time = time;
    }

    public void Enter()
    {
        startRotation = transform.rotation;

        if (transform.position == waypoint[counter])
        {
            counter++;

            if (counter >= waypoint.Length - 1 || counter <= 0)
            {
                roundTrip *= -1;
            }
        }
    }

    public void Exit()
    {
        rigidbody3d.linearVelocity = Vector3.zero;
    }

    public void Update(StateMachine stateMachine)
    {
        collider = enemyViewing.ColliderGet(searchAngle, searchDistance);
        // プレイヤーの判定
        Collider playerCollider =
            collider?.FirstOrDefault(c => c.gameObject.name == "Player");
        if (playerCollider != null)
        {
            stateMachine.ChangeState<EnemyChaseState>();
        }

        Vector3 position = transform.position;

        Vector3 target = waypoint[counter];

        position.y = 0;

        target.y = 0;

        if (timer < time && !arrivalFlag)
        {
            // 目標方向への回転を計算
            Quaternion targetRotation = Quaternion.LookRotation((target - position).normalized);

            // 開始時の回転から目標回転へ、timerの進行状況に応じて補間
            float t = timer / time; // 0 ~ 1 の値
            rigidbody3d.rotation = Quaternion.Lerp(startRotation, targetRotation, t);

            timer += Time.deltaTime;
            return;
        }

        rigidbody3d.rotation = Quaternion.LookRotation((target - position).normalized);

        rigidbody3d.linearVelocity =
            (waypoint[counter] - transform.position).normalized * moveSpeed;

        if (Mathf.Abs(transform.position.magnitude - waypoint[counter].magnitude) < 0.04f
            && arrivalFlag)
        {
            counter += roundTrip;

            rigidbody3d.linearVelocity = Vector3.zero;

            if (counter >= waypoint.Length - 1 || counter <= 0)
            {
                roundTrip *= -1;
            }

            arrivalFlag = false;

            // 新しいウェイポイントでの回転アニメーション用に、現在の回転を保存
            startRotation = transform.rotation;
            timer = 0.0f;

            return;
        }

        if (Mathf.Abs(transform.position.magnitude - waypoint[counter].magnitude) > 0.05f)
        {
            arrivalFlag = true;
        }
    }
}


using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerStepAction : IState
{
    readonly Transform transform;

    readonly Rigidbody rigidbody3d;

    readonly float stepDistance;

    readonly float wallCollisionToleranceRange;

    readonly float stepTime;

    readonly PlayerAlterEgoManager playerAlterEgoManager;

    readonly float alterEgoTime;

    float alterEgoTimer;

    Vector3 stepPosition;

    RaycastHit[] hits;

    float speed;

    float stepTimer;

    const int MaxRaycastHits = 10;

    
    public PlayerStepAction(Transform transform, Rigidbody rigidbody3d, float stepDistance, float wallCollisionToleranceRange, float stepTime, PlayerAlterEgoManager playerAlterEgoManager, float alterEgoTime)
    {
        this.rigidbody3d = rigidbody3d;
        this.transform = transform;
        this.stepDistance = stepDistance;
        this.wallCollisionToleranceRange = wallCollisionToleranceRange;
        this.stepTime = stepTime;
        this.playerAlterEgoManager = playerAlterEgoManager;
        this.alterEgoTime = alterEgoTime;

        hits = new RaycastHit[MaxRaycastHits];
    }


    public void Enter()
    {
        // 現在のマウス座標をスクリーン座標で取得
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // スクリーン中央座標（使用していないが参考用に保持）
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        // カメラからマウス位置へのレイを取得（3D空間での方向を計算）
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        // レイの方向をY=0の平面に投影（地面に平行な方向にする）
        Vector3 rayDirection = ray.direction;
        rayDirection.y = 0f;
        Vector3 stepDirection = rayDirection.normalized;

        // レイキャストの発射位置（プレイヤーの位置 + 高さオフセット）
        Vector3 position = transform.position;
        position.y += 0.5f;

        // 指定距離内の全ての衝突物体を取得
        int hitCounter = Physics.RaycastNonAlloc(position, stepDirection, hits, stepDistance);

        // 最も近いヒット距離を記録
        float nearestHitDistance = float.PositiveInfinity;

        for(int i = 0; i < hitCounter; i++)
        {
            Collider hitCollider = hits[i].collider;

            // 自分自身や子オブジェクトのColliderは検知対象から除外する
            if (hitCollider.transform == transform || hitCollider.transform.IsChildOf(transform))
            {
                continue;
            }

            // Rayの終点を最も近いColliderのヒット位置にする
            if (hits[i].distance < nearestHitDistance)
            {
                nearestHitDistance = hits[i].distance;
            }
        }

        if (nearestHitDistance != float.PositiveInfinity)
        {
            // 何かに衝突した場合
            if (nearestHitDistance <= wallCollisionToleranceRange)
            {
                // 壁に近すぎるので移動しない
                stepPosition = rigidbody3d.position;
            }
            else
            {
                // 壁までの距離を考慮して移動距離を制限
                stepPosition = rigidbody3d.position + stepDirection * nearestHitDistance;
            }
        }
        else
        {
            // 何にも衝突しなかった場合は最大距離まで移動
            stepPosition = rigidbody3d.position + stepDirection * stepDistance;
        }

        if (stepDirection.sqrMagnitude > 0f)
        {
            transform.rotation = Quaternion.LookRotation(stepDirection);
        }

        if (transform.position == stepPosition)
        {
            rigidbody3d.position = stepPosition;
            stepTimer = stepTime;
            return;
        }


        speed = Vector3.Distance(transform.position, stepPosition) / stepTime;

        stepTimer = 0f;
        alterEgoTimer = 0f;
    }

    public void Exit()
    {

    }

    public void Update(StateMachine stateMachine)
    {
        stepTimer += Time.deltaTime;

        alterEgoTimer += Time.deltaTime;

        rigidbody3d.linearVelocity =
           (stepPosition - transform.position).normalized * speed;

        if (alterEgoTime < alterEgoTimer)
        {
            alterEgoTimer = 0.0f;

            playerAlterEgoManager.AlterEgoGenerate(transform.position, (stepPosition - transform.position));
        }

        if (stepTime < stepTimer)
        {
            transform.position = stepPosition;

            stateMachine.ChangeState<PlayerController>();
        }
    }
}


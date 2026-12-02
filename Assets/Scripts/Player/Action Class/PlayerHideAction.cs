using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHideAction : IState
{
    readonly Transform transform;

    readonly int rayPoints;

    readonly float rayOriginYOffset;

    readonly float wallDistance;

    readonly InputAction hideAction;

    readonly Rigidbody rigidbody3d;

    bool hideFlag = false;

    RaycastHit[] hits = new RaycastHit[10];

    public PlayerHideAction(Transform transform, int rayPoints, float rayOriginYOffset, float wallDistance, InputAction hideAction
        ,Rigidbody rigidbody3d)
    {
        this.transform = transform;
        this.rayPoints = rayPoints;
        this.rayOriginYOffset = rayOriginYOffset;
        this.wallDistance = wallDistance;
        this.hideAction = hideAction;
        this.rigidbody3d = rigidbody3d;
    }

    public void Enter()
    {
        hideFlag = CheckHideCondition();
    }

    public void Exit()
    {
        transform.gameObject.SetActive(true);
        hideFlag = false;
        
    }


    public void Update(StateMachine stateMachine)
    {
        // hideAction が押されていない、または隠れ条件を満たさなくなった場合は隠れ状態を解除
        if (!hideAction.IsPressed() || !hideFlag)
        {
            transform.gameObject.SetActive(true);
            stateMachine.ChangeState<PlayerController>();
            return;
        }

        // 隠れ状態を維持
        transform.gameObject.SetActive(false);
        rigidbody3d.angularVelocity = new Vector3(0f, 0f, 0f);
        rigidbody3d.linearVelocity = Vector3.zero;
    }

    private bool CheckHideCondition()
    {
        // レイキャストの発射位置
        Vector3 origin = transform.position + Vector3.up * rayOriginYOffset;

        for (int i = 0; i < rayPoints; i++)
        {
            float rayAngle = Mathf.Lerp(-360 / 2f, 360 / 2f, i / (float)(rayPoints - 1));
            Vector3 direction = Quaternion.AngleAxis(rayAngle, Vector3.up) * transform.forward;

            int hitCount = Physics.RaycastNonAlloc(origin, direction, hits, wallDistance);

            if (hitCount == 0)
            {
                continue;
            }

            // ヒットした中で最も近い有効な障害物を探す
            for (int j = 0; j < hitCount; j++)
            {
                Collider hitCollider = hits[j].collider;

                if (hitCollider == null)
                {
                    continue;
                }

                // 自分自身や子オブジェクトのColliderは除外
                if (hitCollider.transform == transform || hitCollider.transform.IsChildOf(transform))
                {
                    continue;
                }

                // 有効な障害物が見つかった
                return true;
            }
        }

        return false;
    }
}
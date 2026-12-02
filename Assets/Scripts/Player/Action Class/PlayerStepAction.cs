using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerStepAction : IState
{
    readonly Transform transform;

    readonly Rigidbody rigidbody3d;

    readonly float stepDistance;

    readonly float wallCollisionToleranceRange = 0.5f;

    readonly float stepTime;

    readonly PlayerAlterEgoManager playerAlterEgoManager;

    readonly float alterEgoTime;

    float alterEgoTimer;

    Vector3 stepPosition;

    RaycastHit[] hits;

    float speed;

    float stepTimer;

    public PlayerStepAction(Transform transform, Rigidbody rigidbody3d, float stepDistance)
    {
        this.rigidbody3d = rigidbody3d;
        this.transform = transform;
        this.stepDistance = stepDistance;
    }

    public void Enter()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        Vector2 direction = (mousePosition - screenCenter).normalized;

        Vector3 stepDirection = new Vector3(direction.x, 0f, direction.y);

        Vector3 position = transform.position;

        position.y += 0.5f;

        int hitCounter = Physics.RaycastNonAlloc(position, stepDirection,hits,stepDistance);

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
            if (nearestHitDistance <= wallCollisionToleranceRange)
            {
                stepPosition = rigidbody3d.position;
            }
            else
            {
                stepPosition = rigidbody3d.position + stepDirection *
                    (stepDistance - (stepDistance - nearestHitDistance));
            }
        }
        else
        {
            stepPosition = rigidbody3d.position + stepDirection * stepDistance;
        }

        if (stepDirection.sqrMagnitude > 0f)
        {
            transform.rotation = Quaternion.LookRotation(stepDirection);
        }

        Vector3 startPosition = transform.position;

        if (transform.position == stepPosition)
        {
            rigidbody3d.position = stepPosition;
        }

        speed = (transform.position.magnitude - stepPosition.magnitude) / stepTime;
    }

    public void Exit()
    {

    }

    public void Update(StateMachine stateMachine)
    {
        stepTimer += Time.deltaTime;

        alterEgoTimer += Time.deltaTime;

        rigidbody3d.linearVelocity =
           (transform.position - stepPosition).normalized * speed;

        if (alterEgoTime < alterEgoTimer)
        {
            alterEgoTimer = 0.0f;

            playerAlterEgoManager.AlterEgoGenerate(transform.position, (transform.position - stepPosition));
        }

        if (stepTime < stepTimer)
        {
            transform.position = stepPosition;

            stateMachine.ChangeState<PlayerController>();
        }
    }
}


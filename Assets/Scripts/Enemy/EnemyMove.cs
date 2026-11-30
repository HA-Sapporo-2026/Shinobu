using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyMove : IState
{
    readonly Transform transform;

    readonly Vector3[] waypoint;

    readonly Rigidbody rigidbody3d;

    readonly EnemyViewing enemyViewing;

    readonly float moveSpeed;

    int counter = 0;

    int roundTrip = 1;

    bool distanceFlag = false;

    HashSet<Collider> collider;

    public EnemyMove(Transform transform,Vector3[] waypoint, Rigidbody rigidbody3d,float moveSpeed,
         EnemyViewing enemyViewing)
    {
        this.transform = transform;
        this.waypoint = waypoint;
        this.rigidbody3d = rigidbody3d;
        this.moveSpeed = moveSpeed;
        this.enemyViewing = enemyViewing;
    }

    public void Enter()
    {
        
    }

    public void Exit()
    {
        
    }

    public void Update(StateMachine stateMachine)
    {
        rigidbody3d.linearVelocity = (waypoint[counter] - transform.position).normalized * moveSpeed;

        Vector3 position = transform.position;

        Vector3 target = waypoint[counter];

        position.y = 0;

        target.y = 0;

        rigidbody3d.rotation = Quaternion.LookRotation((target - position).normalized);

        if (Mathf.Abs(transform.position.magnitude - waypoint[counter].magnitude)< 0.05f 
            && distanceFlag)
        {
            counter += roundTrip;
            
            rigidbody3d.linearVelocity = Vector3.zero;

            if (counter >= waypoint.Length - 1 || counter <= 0)
            {
                roundTrip *= -1;
            }

            distanceFlag = false;
        }

        if (Mathf.Abs(transform.position.magnitude - waypoint[counter].magnitude) > 0.05f)
        {
            distanceFlag = true;
        }

        collider = enemyViewing.ColliderGet(90,5);

        // プレイヤーの判定
        Collider playerCollider = collider?.FirstOrDefault(c => c.gameObject.name == "Player");
        if (playerCollider != null)
        {
            Debug.Log("プレイヤー検知");

            stateMachine.ChangeState<EnemyChase>();
        }

    }

}


using UnityEngine;

public class EnemyMove : IState
{
    Transform transform;

    Vector3[] waypoint;

    Rigidbody rigidbody3d;

    float moveSpeed;

    int counter = 0;

    int roundTrip = 1;

    bool distanceFlag = false;

    public EnemyMove(Transform transform,Vector3[] waypoint, Rigidbody rigidbody3d,float moveSpeed)
    {
        this.transform = transform;
        this.waypoint = waypoint;
        this.rigidbody3d = rigidbody3d;
        this.moveSpeed = moveSpeed;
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
    }

}


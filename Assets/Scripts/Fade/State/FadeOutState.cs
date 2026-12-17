using UnityEngine;
using UnityEngine.Rendering;

public class FadeOutState : IState
{
    readonly RectTransform rectTransform;

    readonly float startMoveSpeed;

    readonly float startPosition;

    readonly float stopPosition;

    readonly float acceleration;

    bool leftAndRight;

    float moveSpeed;

    public FadeOutState(RectTransform rectTransform, 
        float startMoveSpeed,float startPosition,float stopPosition,float acceleration)
    {
        this.rectTransform  = rectTransform;
        this.startMoveSpeed = startMoveSpeed;
        this.startPosition  = startPosition;
        this.stopPosition   = stopPosition;
        this.acceleration   = acceleration;
    }
                                                    
    public void Enter()
    {                                               
        leftAndRight = moveSpeed < 0;

        moveSpeed = startMoveSpeed;

        rectTransform.gameObject.SetActive(true);

        Vector2 anchored = rectTransform.anchoredPosition;

        anchored.x = stopPosition;

        rectTransform.anchoredPosition = anchored;
    }

    public void Exit()
    {

    }

    public void Update(StateMachine stateMachine)
    {
        if (leftAndRight)
        {
            moveSpeed -= acceleration;
        }
        else
        {
            moveSpeed += acceleration;
        }

        Vector2 anchored = rectTransform.anchoredPosition;

        anchored.x -= moveSpeed * Time.deltaTime;

        if (Mathf.Abs(anchored.x) >= Mathf.Abs(startPosition))
        {
            anchored.x = startPosition;

            stateMachine.ChangeState<WaitingState>();
        }
    }
}

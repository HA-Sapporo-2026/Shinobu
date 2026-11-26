using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyStateWhatOnceWas : MonoBehaviour
{
    StateMachine stateMachine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();
        //stateMachine.Regiser(new IdleState(moveAction));
        //stateMachine.Regiser(new MoveState(moveAction, transform));

        //stateMachine.ChangeState<IdleState>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

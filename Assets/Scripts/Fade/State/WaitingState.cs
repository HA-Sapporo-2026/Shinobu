using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaitingState : IState
{
    public void Enter()
    {
        Debug.Log("WaitingState Enter");
    }

    public void Exit()
    {
        Debug.Log("WaitingState Exit");
    }

    public void Update(StateMachine stateMachine)
    {
        
    }
}

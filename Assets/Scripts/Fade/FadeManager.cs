using UnityEngine;

public class FadeManager : SingletonMonoBehaviour<FadeManager>
{
    StateMachine stateMachine;

    [SerializeField] FadeStats fadeStats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = new StateMachine();

        stateMachine.Register(new FadeInState(
            fadeStats.RectTransform,
            fadeStats.StartMoveSpeed,
            fadeStats.StartPosition,
            fadeStats.StopPosition,
            fadeStats.Acceleration
            ));

        stateMachine.Register(new FadeOutState(
           fadeStats.RectTransform,
           fadeStats.StartMoveSpeed,
           fadeStats.StartPosition,
           fadeStats.StopPosition,
           fadeStats.Acceleration
           ));

        stateMachine.Register(new WaitingState());

        stateMachine.SetInitialState<WaitingState>();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine?.Update();
    }

    public void FadeIn()
    {
        stateMachine.ChangeState<FadeInState>();
    }
}

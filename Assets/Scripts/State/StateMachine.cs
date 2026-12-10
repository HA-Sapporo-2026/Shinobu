using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

/// <summary>
/// 状態を制御するクラス
/// 子として持つStateの更新・切り替えを行う
/// </summary>
public class StateMachine
{
    /// <summary>
    /// 自身が制御する状態(State)のリスト
    /// </summary>
    readonly HashSet<IState> states = new();

    /// <summary>
    /// 現在動作している状態(State)
    /// </summary>
    IState currentState;

    public void Update()
    {
        currentState?.Update(this);
    }

    public void Register(IState state)
    {
        states.Add(state);
    }

    public void SetInitialState<TState>() where TState : IState
    {
        ChangeState<TState>();
    }

    public void ChangeState<TState>() where TState : IState
    {
        // 切り替えたい状態が登録されているかを確認する
        IState newState = states.First(x => x.GetType() == typeof(TState));

        // 現在の状態の終了処理を呼ぶ
        currentState?.Exit();

        // 新しい状態に切り替える
        currentState = newState;

        //　新しい状態の開始処理をを呼ぶ
        currentState?.Enter();
    }

    public TState GetState<TState>() where TState : IState
    {
        return (TState)states.First(x => x.GetType() == typeof(TState));
    }

    public void ChangeState<TState>(IState state) where TState : EnemyRotation 
    {
        // 切り替えたい状態が登録されているかを確認する
        IState newState = states.First(x => x.GetType() == typeof(TState));

        // 現在の状態の終了処理を呼ぶ
        currentState?.Exit();

        // 新しい状態に切り替える
        currentState = newState;

        //　新しい状態の開始処理をを呼ぶ
        currentState?.Enter();
    }
}

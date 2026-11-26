using UnityEngine;

/// <summary>
/// 特定の状態を表現する
/// </summary>
public interface IState
{
    /// <summary>
    /// 入った時
    /// </summary>
    void Enter();
    /// <summary>
    /// 出た時
    /// </summary>
    void Exit();
    /// <summary>
    /// 更新処理
    /// </summary>
    void Update(StateMachine stateMachine);
}

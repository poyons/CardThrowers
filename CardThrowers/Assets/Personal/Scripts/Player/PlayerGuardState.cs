using System;
using UnityEngine;

/// <summary>
/// プレイヤーのガード状態を保持し、外部からのガード要求を中継するコンポーネント。
/// </summary>
//これはプレイヤーにつけるスクリプト
public class PlayerGuardState : MonoBehaviour
{
    [Header("ガード状態")]
    public bool isGuarding = false;

    /// <summary>
    /// 鎖キャンセルなどからガード開始が要求されたときに発火するイベント。
    /// </summary>
    public Action OnForceStartGuard;

    /// <summary>
    /// 鎖発動中のガードキャンセルなど、外部からガード状態へ移行させる際に呼び出す。
    /// </summary>
    public void RequestGuardFromCancel()
    {
        isGuarding = true;
        OnForceStartGuard?.Invoke();
        Debug.Log($"{name}: 鎖をキャンセルしてガードに移行！");
    }
}
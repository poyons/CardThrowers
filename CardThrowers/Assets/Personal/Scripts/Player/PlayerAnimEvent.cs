using System;
using UnityEngine;

/// <summary>
/// ロボット用 Animator のパラメータ制御と Animation Event の通知を行うコンポーネント。
/// </summary>
public class PlayerAnimEvent : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Animator _animator;

    [Header("Animator パラメータ名")]
    [SerializeField] private string _setCardTriggerName = "SetCard";
    [SerializeField] private string _enterChargeBoolName = "isEnterCharge";
    [SerializeField] private string _enterShotTriggerName = "EnterShot";
    [SerializeField] private string _releaseChainBoolName = "isReleaseChain";

    private int _setCardHash;
    private int _enterChargeHash;
    private int _enterShotHash;
    private int _releaseChainHash;

    /// <summary>
    /// 投げる・撃つアニメーションの該当フレーム（Animation Event）で発火するイベント。
    /// </summary>
    public event Action OnShotAnimationEvent;

    /// <summary>
    /// カードセット演出の該当フレーム（Animation Event）で発火するイベント。
    /// </summary>
    public event Action OnSetCardAnimationEvent;

    /// <summary>
    /// チェーンのアニメーション
    /// </summary>
    public event Action OnChainAnimationEvent;

    /// <summary>
    /// Animator の参照とパラメータハッシュを初期化する。
    /// </summary>
    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }

        _setCardHash = Animator.StringToHash(_setCardTriggerName);
        _enterChargeHash = Animator.StringToHash(_enterChargeBoolName);
        _enterShotHash = Animator.StringToHash(_enterShotTriggerName);
        _releaseChainHash = Animator.StringToHash(_releaseChainBoolName );
    }

    /// <summary>
    /// カードセットアニメーション（RobotAnim_SetCard）へ遷移するトリガーを引く。
    /// </summary>
    public void TriggerSetCard()
    {
        if (_animator == null) return;
        _animator.SetTrigger(_setCardHash);
    }

    /// <summary>
    /// チャージ状態（RobotAnim_EnterCharge）の Bool 値を切り替える。
    /// </summary>
    /// <param name="isCharging">チャージ中なら true、解除するなら false。</param>
    public void SetEnterCharge(bool isCharging)
    {
        if (_animator == null) return;
        _animator.SetBool(_enterChargeHash, isCharging);
    }

    /// <summary>
    /// 投げる・撃つアニメーション（RobotAnim_EnterShot）へ遷移するトリガーを引く。
    /// </summary>
    public void TriggerEnterShot()
    {
        if (_animator == null) return;
        _animator.SetTrigger(_enterShotHash);
    }
    /// <summary>
    /// チェーンの発射アニメーション
    /// </summary>
    /// <param name="isReleasing"></param>
    public void BoolChainShot(bool isReleasing)
    {
        if (_animator == null) return;
        _animator.SetBool(_releaseChainHash,isReleasing);
    }

    /// <summary>
    /// Animation Clip の Animation Event から呼ばれる発射タイミング通知メソッド。
    /// </summary>
    public void AnimEvent_FireShot()
    {
        OnShotAnimationEvent?.Invoke();
    }

    /// <summary>
    /// Animation Clip の Animation Event から呼ばれるカードセット完了通知メソッド。
    /// </summary>
    public void AnimEvent_CardSetComplete()
    {
        OnSetCardAnimationEvent?.Invoke();
    }

    public void AnimEvent_ReleaseChain()
    {
        OnChainAnimationEvent?.Invoke();
    }
}
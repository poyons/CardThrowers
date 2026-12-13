using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ガードクールタイムの進行度（0 → 1）をゲージへ反映するUIコンポーネント。
/// </summary>
public class GuardCooldownUI : MonoBehaviour
{
    [Header("設定")]
    [SerializeField, Tooltip("ガード制御スクリプト")] private PlayerGuard _playerGuard;
    [SerializeField, Tooltip("ガードクールタイムゲージ用 Image")] private Image _cooldownUI;

    /// <summary>
    /// 参照が未設定なら親階層から PlayerGuard を探す。
    /// </summary>
    private void Awake()
    {
        if (_playerGuard == null)
        {
            _playerGuard = GetComponentInParent<PlayerGuard>();
        }
    }

    /// <summary>
    /// ガードクールタイムの進行率（0 → 1）をゲージの fillAmount に反映する。
    /// </summary>
    private void Update()
    {
        if (_playerGuard == null || _cooldownUI == null) return;

        float duration = _playerGuard.GuardCooldownDuration;
        if (duration <= 0f || !_playerGuard.IsOnCooldown)
        {
            _cooldownUI.fillAmount = 1f;
            return;
        }

        float remaining = _playerGuard.RemainingCooldown;
        _cooldownUI.fillAmount = Mathf.Clamp01(1f - (remaining / duration));
    }
}
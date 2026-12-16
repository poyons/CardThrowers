using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チェーンのクールタイム進行度（0 → 1）をゲージへ反映するUIコンポーネント。
/// </summary>
public class ChainCTUI : MonoBehaviour
{
    [Header("設定")]
    [SerializeField, Tooltip("チェーン制御スクリプト")] private PlayerChain _playerChain;
    [SerializeField, Tooltip("チェーンクールタイムゲージ用 Image")] private Image _cooldownUI;

    /// <summary>
    /// 参照が未設定なら親階層から PlayerChain を探す。
    /// </summary>
    private void Awake()
    {
        if (_playerChain == null)
        {
            _playerChain = GetComponentInParent<PlayerChain>();
        }
    }

    /// <summary>
    /// チェーンのクールタイム進行率（0 → 1）をゲージの fillAmount に反映する。
    /// </summary>
    private void Update()
    {
        if (_playerChain == null || _cooldownUI == null) return;

        float duration = _playerChain.CooldownDuration;
        if (duration <= 0f || !_playerChain.IsOnCooldown)
        {
            _cooldownUI.fillAmount = 1f;
            return;
        }

        float remaining = _playerChain.RemainingCooldown;
        _cooldownUI.fillAmount = Mathf.Clamp01(1f - (remaining / duration));
    }
}
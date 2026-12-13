using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 攻撃クールタイムの進行度（0〜1）をゲージへ反映するUIコンポーネント。
/// </summary>
public class ShotCooldownUI : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] private PlayerShooter _shooterScripts;
    [SerializeField] private Image _cooldownUI;

    private void Awake()
    {
        if (_shooterScripts == null)
        {
            _shooterScripts = GetComponentInParent<PlayerShooter>();
        }
    }

    /// <summary>
    /// クールタイムの進行率（0 → 1）をゲージの fillAmount に反映する。
    /// </summary>
    private void Update()
    {
        if (_shooterScripts == null || _cooldownUI == null) return;

        float duration = _shooterScripts.ShotCooldownDuration;
        if (duration <= 0f || !_shooterScripts.IsOnCooldown)
        {
            _cooldownUI.fillAmount = 1f;
            return;
        }

        // 残り時間が減るほど 0 → 1 へ溜まっていく
        float remaining = _shooterScripts.RemainingCooldown;
        _cooldownUI.fillAmount = Mathf.Clamp01(1f - (remaining / duration));
    }
}
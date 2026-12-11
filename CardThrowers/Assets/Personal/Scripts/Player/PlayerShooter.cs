using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 投げる・撃つアニメーションのタイミングに連動して弾を発射するコンポーネント。
/// </summary>
public class PlayerShooter : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Transform _aimOrigin;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private PlayerAnimEvent _robotAnimator;
    [SerializeField] private PlayerLook _playerLook;

    [Header("弾設定")]
    [SerializeField] private float _bulletSpeed = 25f;
    [SerializeField] private float _bulletLifeTime = 3f;

    /// <summary>
    /// 必要な参照を補完する。
    /// </summary>
    private void Awake()
    {
        if (_aimOrigin == null && Camera.main != null)
        {
            _aimOrigin = Camera.main.transform;
        }

        if (_robotAnimator == null)
        {
            _robotAnimator = GetComponentInChildren<PlayerAnimEvent>();
        }

        if (_playerLook == null)
        {
            _playerLook = GetComponentInChildren<PlayerLook>();
        }
    }

    /// <summary>
    /// アニメーションイベントの購読を開始する。
    /// </summary>
    private void OnEnable()
    {
        if (_robotAnimator != null)
        {
            _robotAnimator.OnShotAnimationEvent += HandleShotAnimationEvent;
        }
    }

    /// <summary>
    /// アニメーションイベントの購読を解除する。
    /// </summary>
    private void OnDisable()
    {
        if (_robotAnimator != null)
        {
            _robotAnimator.OnShotAnimationEvent -= HandleShotAnimationEvent;
        }
    }

    /// <summary>
    /// 入力を監視し、投げる・撃つアニメーションを開始する。
    /// </summary>
    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

        if (_playerLook != null && !_playerLook.IsCursorLocked)
        {
            _playerLook.LockCursor(true);
            return;
        }

        if (_robotAnimator != null)
        {
            _robotAnimator.TriggerEnterShot();
        }
        else
        {
            // アニメーター未設定時のフォールバック
            FireBullet();
        }
    }

    /// <summary>
    /// アニメーションイベント通知を受けて弾を生成・発射する。
    /// </summary>
    private void HandleShotAnimationEvent()
    {
        FireBullet();
    }

    /// <summary>
    /// 実際の弾オブジェクト生成と初速付与を行う。
    /// </summary>
    private void FireBullet()
    {
        if (_bulletPrefab == null || _firePoint == null || _aimOrigin == null) return;

        GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, _aimOrigin.rotation);
        if (bullet.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = _aimOrigin.forward * _bulletSpeed;
        }

        Destroy(bullet, _bulletLifeTime);
    }
}
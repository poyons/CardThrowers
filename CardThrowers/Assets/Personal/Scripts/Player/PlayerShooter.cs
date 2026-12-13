using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 左クリック長押しでチャージし、離したタイミングで EnterShot 演出と発射・クールタイム管理を行うコンポーネント。
/// </summary>
public class PlayerShooter : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Transform _aimOrigin;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private PlayerShotCharge _shotCharge;
    [SerializeField] private PlayerAnimation _robotAnimator;
    [SerializeField] private PlayerLook _playerLook;

    [Header("発射・クールタイム設定")]
    [SerializeField] private float _minBulletSpeed = 12f;
    [SerializeField] private float _maxBulletSpeed = 40f;
    [SerializeField] private float _bulletLifeTime = 3f;
    [SerializeField, Tooltip("投げるクールタイム（秒）")] public float shotCooldown = 1.2f;
    [SerializeField, Tooltip("チャージキャンセル時のクールタイム（秒）")] private float _cancelCooldown = 1.0f;


    private float _releasedChargeAmount;
    private float _cooldownTimer;
    private float _currentCooldownDuration;

    /// <summary>
    /// 現在クールタイム中かどうかを取得する。
    /// </summary>
    public bool IsOnCooldown => _cooldownTimer > 0f;

    /// <summary>
    /// 残りのクールタイム秒数を取得する。
    /// </summary>
    public float RemainingCooldown => Mathf.Max(0f, _cooldownTimer);

    /// <summary>
    /// 現在適用されているクールタイム全体の秒数を取得する。
    /// </summary>
    public float ShotCooldownDuration => _currentCooldownDuration > 0f ? _currentCooldownDuration : shotCooldown;

    /// <summary>
    /// 現在チャージ中かどうかを取得する。
    /// </summary>
    public bool IsCharging => _shotCharge != null && _shotCharge.IsCharging;

    /// <summary>
    /// 必要なコンポーネント参照を補完する。
    /// </summary>
    private void Awake()
    {
        if (_aimOrigin == null && Camera.main != null)
        {
            _aimOrigin = Camera.main.transform;
        }

        if (_shotCharge == null)
        {
            _shotCharge = GetComponent<PlayerShotCharge>();
        }

        if (_robotAnimator == null)
        {
            _robotAnimator = GetComponentInChildren<PlayerAnimation>();
        }

        if (_playerLook == null)
        {
            _playerLook = GetComponentInChildren<PlayerLook>();
        }

        _currentCooldownDuration = shotCooldown;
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
    /// クールタイムの減算と、左クリックのチャージ開始・リリースを監視する。
    /// </summary>
    private void Update()
    {
        UpdateCooldown();

        var mouse = Mouse.current;
        if (mouse == null) return;

        // カーソルがロックされていない場合はクリックで再ロック
        if (mouse.leftButton.wasPressedThisFrame && _playerLook != null && !_playerLook.IsCursorLocked)
        {
            _playerLook.LockCursor(true);
            return;
        }

        // 左クリックを押した瞬間：クールタイム中でなければチャージ開始
        if (mouse.leftButton.wasPressedThisFrame && !IsOnCooldown)
        {
            StartChargeShot();
            if (_shotCharge != null) _shotCharge.ShowUI();
        }

        // 左クリックを離した瞬間：チャージ中なら確定して EnterShot へ
        if (mouse.leftButton.wasReleasedThisFrame && IsCharging)
        {
            ReleaseAndThrowShot();
            if (_shotCharge != null) _shotCharge.StartGaugeUI();
        }
    }

    /// <summary>
    /// 残りクールタイムを毎フレーム減算する。
    /// </summary>
    private void UpdateCooldown()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
            if (_cooldownTimer < 0f)
            {
                _cooldownTimer = 0f;
            }
        }
    }

    /// <summary>
    /// チャージを開始し、チャージ中のアニメーション状態へ切り替える。
    /// </summary>
    private void StartChargeShot()
    {
        if (_shotCharge != null)
        {
            _shotCharge.BeginCharge();
        }

        if (_robotAnimator != null)
        {
            _robotAnimator.SetEnterCharge(true);
        }

    }

    /// <summary>
    /// チャージ量を確定し、クールタイム開始と EnterShot アニメーション再生を行う。
    /// </summary>
    private void ReleaseAndThrowShot()
    {
        _releasedChargeAmount = _shotCharge != null ? _shotCharge.EndCharge() : 50f;
        _currentCooldownDuration = shotCooldown;
        _cooldownTimer = shotCooldown;


        if (_robotAnimator != null)
        {
            _robotAnimator.SetEnterCharge(false);
            _robotAnimator.TriggerEnterShot();
        }
        else
        {
            ThrowBullet(_releasedChargeAmount);
        }
    }

    /// <summary>
    /// 発射せずにチャージを中断し、アニメーションを戻してキャンセル用クールタイムを開始する。
    /// </summary>
    public void CancelChargeShot()
    {
        if (!IsCharging) return;

        _shotCharge.EndCharge();
        _shotCharge.StartGaugeUI();

        _currentCooldownDuration = _cancelCooldown;
        _cooldownTimer = _cancelCooldown;

        if (_robotAnimator != null)
        {
            _robotAnimator.SetEnterCharge(false);
        }


    }

    /// <summary>
    /// アニメーションイベント通知を受けて、確定したチャージ量で弾を放つ。
    /// </summary>
    private void HandleShotAnimationEvent()
    {

        ThrowBullet(_releasedChargeAmount);
    }

    /// <summary>
    /// チャージ量（0〜100）に応じた速度で弾を生成・発射する。
    /// </summary>
    /// <param name="chargeAmount">放つ瞬間のチャージ量。</param>
    private void ThrowBullet(float chargeAmount)
    {
        if (_bulletPrefab == null || _firePoint == null || _aimOrigin == null) return;

        float rate = Mathf.Clamp01(chargeAmount / 100f);
        float speed = Mathf.Lerp(_minBulletSpeed, _maxBulletSpeed, rate);

        GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, _aimOrigin.rotation);
        if (bullet.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = _aimOrigin.forward * speed;
        }

        Destroy(bullet, _bulletLifeTime);
    }

    /// <summary>
    /// クールタイムを外部から即座にリセットする。
    /// </summary>
    public void ResetCooldown()
    {
        _cooldownTimer = 0f;
    }
}
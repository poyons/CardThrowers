using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 右クリック押下で一定時間シールドを展開し、制限時間内のジャストガード判定とクールタイム管理を行うコンポーネント。
/// </summary>
public class PlayerGuard : MonoBehaviour
{
    [Header("参照")]
    [SerializeField, Tooltip("シールド表示・当たり判定用オブジェクト")] private GameObject _shield;
    [SerializeField, Tooltip("クールタイムリセット・チャージ中断用の攻撃スクリプト")] private PlayerShooter _playerShooter;
    [SerializeField, Tooltip("プレイヤー全体のガード状態管理")] private PlayerGuardState _guardState;

    [Header("数値設定")]
    [SerializeField, Tooltip("シールドが展開されている時間（秒）")] private float _shieldDuration = 0.5f;
    [SerializeField, Tooltip("ジャストガード受付時間（秒）")] private float _justGuardDuration = 0.2f;
    [SerializeField, Tooltip("シールド終了後のクールタイム（秒）")] private float _guardCooldown = 1.0f;
    [SerializeField, Tooltip("ガード対象として扱うタグ")] private string _cardTag = "Card";

    private bool _isGuard = false;
    private float _guardTime = 0f;
    private float _shieldTimer = 0f;
    private float _cooldownTimer = 0f;
    private bool _justGuardedThisTurn = false;

    /// <summary>
    /// 現在ガード中かどうかを取得する。
    /// </summary>
    public bool IsGuarding => _isGuard;

    /// <summary>
    /// 現在ガードのクールタイム中かどうかを取得する。
    /// </summary>
    public bool IsOnCooldown => _cooldownTimer > 0f;

    /// <summary>
    /// 残りのガードクールタイム秒数を取得する。
    /// </summary>
    public float RemainingCooldown => Mathf.Max(0f, _cooldownTimer);

    /// <summary>
    /// ガードクールタイム全体の秒数を取得する。
    /// </summary>
    public float GuardCooldownDuration => _guardCooldown;

    /// <summary>
    /// コンポーネント参照の初期補完を行う。
    /// </summary>
    private void Awake()
    {
        if (_playerShooter == null)
        {
            _playerShooter = GetComponentInParent<PlayerShooter>();
        }

        if (_guardState == null)
        {
            _guardState = GetComponentInParent<PlayerGuardState>();
        }

        if (_shield != null)
        {
            _shield.SetActive(false);
        }
    }

    /// <summary>
    /// 外部からの強制ガードイベントを購読する。
    /// </summary>
    private void OnEnable()
    {
        if (_guardState != null)
        {
            _guardState.OnForceStartGuard += StartGuard;
        }
    }

    /// <summary>
    /// 外部からの強制ガードイベント購読を解除する。
    /// </summary>
    private void OnDisable()
    {
        if (_guardState != null)
        {
            _guardState.OnForceStartGuard -= StartGuard;
        }
    }

    /// <summary>
    /// クールタイム減算、右クリック入力、およびシールド持続時間のカウントを行う。
    /// </summary>
    private void Update()
    {
        UpdateCooldown();

        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.wasPressedThisFrame && !IsOnCooldown)
        {
            StartGuard();
        }

        if (_isGuard)
        {
            _guardTime += Time.deltaTime;
            _shieldTimer -= Time.deltaTime;

            if (_shieldTimer <= 0f)
            {
                StopGuard();
            }
        }
    }

    /// <summary>
    /// 残りガードクールタイムを毎フレーム減算する。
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
    /// シールドを展開し、0.5秒後に自動で消えるようにタイマーを開始する。
    /// </summary>
    public void StartGuard()
    {
        if (IsOnCooldown) return;

        if (_playerShooter != null && _playerShooter.IsCharging)
        {
            _playerShooter.CancelChargeShot();
        }

        _isGuard = true;
        _guardTime = 0f;
        _shieldTimer = _shieldDuration;
        _justGuardedThisTurn = false;

        if (_guardState != null)
        {
            _guardState.isGuarding = true;
        }

        if (_shield != null)
        {
            _shield.SetActive(true);
        }
    }

    /// <summary>
    /// シールドを非表示にしてガードを終了し、クールタイムを開始する。
    /// </summary>
    public void StopGuard()
    {
        _isGuard = false;
        _guardTime = 0f;
        _shieldTimer = 0f;

        // ジャストガード成功時はCTなし、それ以外はCT発生
        _cooldownTimer = _justGuardedThisTurn ? 0f : _guardCooldown;

        if (_guardState != null)
        {
            _guardState.isGuarding = false;
        }

        if (_shield != null)
        {
            _shield.SetActive(false);
        }
    }

    /// <summary>
    /// 攻撃オブジェクトが接触した際のガード／ジャストガード判定を行う。
    /// </summary>
    /// <param name="other">接触したコライダー。</param>
    private void OnTriggerEnter(Collider other)
    {
        if (!_isGuard) return;
        if (!other.CompareTag(_cardTag)) return;

        if (_guardTime <= _justGuardDuration)
        {
            Debug.Log("JustGuard!!");
            _justGuardedThisTurn = true;

            if (_playerShooter != null)
            {
                _playerShooter.ResetCooldown();
            }
        }
        else
        {
            Debug.Log("Guard!!");
        }

        Destroy(other.gameObject);
    }
}
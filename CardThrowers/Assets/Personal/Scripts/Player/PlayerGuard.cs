using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 右クリック長押しによるガード、制限時間内のジャストガード判定、およびクールタイム管理を行うコンポーネント。
/// </summary>
public class PlayerGuard : MonoBehaviour
{
    [Header("参照")]
    [SerializeField, Tooltip("シールド表示・当たり判定用オブジェクト")] private GameObject _shield;
    [SerializeField, Tooltip("クールタイムリセット・チャージ中断用の攻撃スクリプト")] private PlayerShooter _playerShooter;
    [SerializeField, Tooltip("プレイヤー全体のガード状態管理")] private PlayerGuardState _guardState;

    [Header("数値設定")]
    [SerializeField, Tooltip("ジャストガード受付時間（秒）")] private float _justGuardDuration = 0.2f;
    [SerializeField, Tooltip("ガード解除後のクールタイム（秒）")] private float _guardCooldown = 1.0f;
    [SerializeField, Tooltip("ガード対象として扱うタグ")] private string _cardTag = "Card";

    private bool _isGuard = false;
    private float _guardTime = 0f;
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
    /// クールタイム減算、右クリックの入力監視、およびガード経過時間の計測を行う。
    /// </summary>
    private void Update()
    {
        UpdateCooldown();

        var mouse = Mouse.current;
        if (mouse == null) return;

        // クールタイム中でなければガード開始
        if (mouse.rightButton.wasPressedThisFrame && !IsOnCooldown)
        {
            StartGuard();
        }

        if (mouse.rightButton.wasReleasedThisFrame && _isGuard)
        {
            StopGuard();
        }

        if (_isGuard)
        {
            _guardTime += Time.deltaTime;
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
    /// ガードを開始し、チャージ中であれば中断させてジャストガード用タイマーをリセットする。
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
    /// ガードを終了し、シールドを非表示にしてクールタイムを開始する。
    /// </summary>
    public void StopGuard()
    {
        _isGuard = false;
        _guardTime = 0f;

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
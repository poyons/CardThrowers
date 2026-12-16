using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 鉄鎖を射出・引き戻しし、敵の不揃いカード奪取や射出中のガードキャンセル（フェイント）を制御するコンポーネント。
/// </summary>
public class PlayerChain : MonoBehaviour
{
    /// <summary>
    /// 鎖の進行状態を表す列挙型。
    /// </summary>
    public enum ChainState
    {
        Ready,      // 発射可能
        Extending,  // 射出中（伸びている）
        Retracting, // 引き戻し中
        Cooldown    // クールタイム中
    }

    [Header("参照")]
    [SerializeField] private Transform _aimOrigin;      // Main Camera
    [SerializeField] private Transform _chainOrigin;    // 腰や銃口など鎖の出発点
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private PlayerMove _playerMover;
    [SerializeField] private PlayerGuardState _guardState;
    [SerializeField] private PlayerAnimation _playerAnim;

    [Header("鎖の性能設定")]
    [SerializeField] private float _maxDistance = 14f;
    [SerializeField] private float _extendSpeed = 35f;
    [SerializeField] private float _retractSpeed = 45f;
    [SerializeField] private float _hitRadius = 0.25f;
    [SerializeField] private float _cooldownDuration = 5f;
    [SerializeField] private LayerMask _hitLayers = ~0; // 当たり判定レイヤー

    private ChainState _currentState = ChainState.Ready;
    private Vector3 _currentTipPosition;
    private Vector3 _shootDirection;
    private float _currentLength;
    private float _cooldownTimer;
    private bool _hasHitTarget;

    /// <summary>
    /// 現在クールタイム中かどうかを取得する。
    /// </summary>
    public bool IsOnCooldown => _currentState == ChainState.Cooldown;

    /// <summary>
    /// 残りのクールタイム秒数を取得する。
    /// </summary>
    public float RemainingCooldown => _currentState == ChainState.Cooldown ? Mathf.Max(0f, _cooldownTimer) : 0f;

    /// <summary>
    /// クールタイム全体の秒数を取得する。
    /// </summary>
    public float CooldownDuration => _cooldownDuration;

    /// <summary>
    /// 現在の鎖の状態を取得する。
    /// </summary>
    public ChainState CurrentState => _currentState;

    /// <summary>
    /// 鎖が射出中または引き戻し中で稼働中かどうかを取得する。
    /// </summary>
    public bool IsActive => _currentState == ChainState.Extending || _currentState == ChainState.Retracting;

    private void OnEnable()
    {
        if(_playerAnim != null)
        {
            
        }
    }


    /// <summary>
    /// 必要なコンポーネント参照と LineRenderer の初期状態を設定する。
    /// </summary>
    private void Awake()
    {
        if (_playerMover == null) _playerMover = GetComponent<PlayerMove>();
        if (_guardState == null) _guardState = GetComponent<PlayerGuardState>();
        if (_aimOrigin == null && Camera.main != null) _aimOrigin = Camera.main.transform;
        if (_chainOrigin == null) _chainOrigin = transform;
        if (_playerAnim==null)_playerAnim = GetComponent<PlayerAnimation>();

        if (_lineRenderer != null)
        {
            _lineRenderer.positionCount = 2;
            _lineRenderer.enabled = false;
        }
    }

    /// <summary>
    /// 毎フレームの入力処理、状態更新、鎖の描画更新を行う。
    /// </summary>
    private void Update()
    {
        HandleInput();
        UpdateChainState();
        UpdateVisual();
    }

    /// <summary>
    /// 鎖の射出入力と、稼働中のガードキャンセル入力を処理する。
    /// </summary>
    private void HandleInput()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;

        // 1. 鎖の射出入力（Eキー または マウス中ボタン）
        bool firePressed = (kb != null && kb.eKey.wasPressedThisFrame) ||
                           (mouse != null && mouse.middleButton.wasPressedThisFrame);

        if (firePressed && _currentState == ChainState.Ready)
        {
            // ガード中は撃てない仕様にする場合
            if (_guardState != null && _guardState.isGuarding) return;
            StartChain();
            return;
        }

        // 2. 鎖発動中のガードキャンセル（右クリック）＝フェイント仕様
        bool guardPressed = (mouse != null && mouse.rightButton.wasPressedThisFrame);
        if (guardPressed && IsActive)
        {
            CancelChainIntoGuard();
        }
    }

    /// <summary>
    /// 照準方向へ鎖の射出を開始し、移動制限とライン表示を有効化する。
    /// </summary>
    private void StartChain()
    {
        if (_aimOrigin == null) return;

        _currentState = ChainState.Extending;
        _currentLength = 0f;
        _hasHitTarget = false;
        _shootDirection = _aimOrigin.forward;
        _currentTipPosition = _chainOrigin.position;

        // 発動中は移動不可
        if (_playerMover != null)
        {
            _playerMover.canMove = false;
        }

        if (_lineRenderer != null)
        {
            _lineRenderer.enabled = true;
        }
    }

    /// <summary>
    /// 現在の ChainState に応じたフレーム更新処理を実行する。
    /// </summary>
    private void UpdateChainState()
    {
        switch (_currentState)
        {
            case ChainState.Extending:
                UpdateExtending();
                break;

            case ChainState.Retracting:
                UpdateRetracting();
                break;

            case ChainState.Cooldown:
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0f)
                {
                    _currentState = ChainState.Ready;
                }
                break;
        }
    }

    /// <summary>
    /// 鎖を伸ばしながら前フレームからの移動区間で SphereCast ヒット判定を行う。
    /// </summary>
    private void UpdateExtending()
    {
        float step = _extendSpeed * Time.deltaTime;
        Vector3 startPos = _chainOrigin.position;
        Vector3 prevTip = startPos + _shootDirection * _currentLength;

        _currentLength += step;
        Vector3 nextTip = startPos + _shootDirection * _currentLength;

        // 前フレーム位置から今フレーム位置までの間でヒット判定（高速でもすり抜けない）
        Vector3 segment = nextTip - prevTip;
        float dist = segment.magnitude;
        if (dist > 0f && Physics.SphereCast(prevTip, _hitRadius, segment.normalized, out RaycastHit hit, dist, _hitLayers, QueryTriggerInteraction.Ignore))
        {
            // 自分自身は無視
            if (hit.transform.root != transform.root)
            {
                _currentTipPosition = hit.point;
                OnChainHit(hit.collider);
                BeginRetract();
                return;
            }
        }

        _currentTipPosition = nextTip;

        // 最大射程に達したら引き戻しへ
        if (_currentLength >= _maxDistance)
        {
            BeginRetract();
        }
    }

    /// <summary>
    /// 鎖を原点位置へ引き戻し、到着したら終了処理へ進める。
    /// </summary>
    private void UpdateRetracting()
    {
        Vector3 originPos = _chainOrigin.position;
        _currentTipPosition = Vector3.MoveTowards(_currentTipPosition, originPos, _retractSpeed * Time.deltaTime);

        if (Vector3.Distance(_currentTipPosition, originPos) <= 0.15f)
        {
            FinishChain();
        }
    }

    /// <summary>
    /// 鎖がオブジェクトにヒットした際の奪取判定およびログ出力を行う。
    /// </summary>
    private void OnChainHit(Collider targetCollider)
    {
        if (_hasHitTarget) return;
        _hasHitTarget = true;

        var stealable = targetCollider.GetComponentInParent<IChainStealable>();
        if (stealable != null)
        {
            bool stolen = stealable.TryStealUnpairedCard(this);
            Debug.Log(stolen ? "鎖ヒット：カード奪取成功！" : "鎖ヒット：ガードされたか奪えるカードが0枚！");
        }
        else
        {
            Debug.Log($"鎖が {targetCollider.name} にヒット（奪取対象外）");
        }
    }

    /// <summary>
    /// 引き戻し状態へ遷移する。
    /// </summary>
    private void BeginRetract()
    {
        _currentState = ChainState.Retracting;
    }

    /// <summary>
    /// 鎖の稼働を即座に中止し、ガード状態へ移行する。
    /// </summary>
    private void CancelChainIntoGuard()
    {
        // 即座に鎖を格納し、移動制限を解除してガードへ移行
        FinishChain();

        if (_guardState != null)
        {
            _guardState.RequestGuardFromCancel();
        }
    }

    /// <summary>
    /// 鎖の稼働を終了して移動制限・描画を解除し、クールタイムへ移行する。
    /// </summary>
    private void FinishChain()
    {
        if (_playerMover != null)
        {
            _playerMover.canMove = true;
        }

        if (_lineRenderer != null)
        {
            _lineRenderer.enabled = false;
        }

        _currentState = ChainState.Cooldown;
        _cooldownTimer = _cooldownDuration;
    }

    /// <summary>
    /// LineRenderer の始点と先端位置を毎フレーム更新する。
    /// </summary>
    private void UpdateVisual()
    {
        if (_lineRenderer != null && _lineRenderer.enabled)
        {
            _lineRenderer.SetPosition(0, _chainOrigin.position);
            _lineRenderer.SetPosition(1, _currentTipPosition);
        }
    }

    /// <summary>
    /// ジャストガード成功時などに外部から呼ぶクールタイム即座完了。
    /// </summary>
    public void ResetCooldown()
    {
        if (_currentState == ChainState.Cooldown)
        {
            _cooldownTimer = 0f;
            _currentState = ChainState.Ready;
        }
    }

    /// <summary>
    /// サドンデス時のスピードアップ補正用。
    /// </summary>
    public void SetSpeedMultiplier(float multiplier)
    {
        _extendSpeed *= multiplier;
        _retractSpeed *= multiplier;
    }
}
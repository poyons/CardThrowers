using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

/// <summary>
/// 投擲・射撃用のチャージゲージ（0〜100）を管理し、UIへ反映するコンポーネント。
/// </summary>
public class PlayerShotCharge : MonoBehaviour
{
    [Header("設定")]
    [SerializeField, Tooltip("ゲージ")] private Image _chargeGauge;
    [SerializeField, Tooltip("ゲージの親子関係になっているゲームオブジェクト")]
    private List<GameObject> _gauge;

    [SerializeField, Tooltip("ゲージの数値をいれるテキスト")] private TextMeshProUGUI _chargeText;

    [Header("数値設定")]
    [SerializeField, Tooltip("チャージしている時間")] private float _chargeTime = 0f;
    [SerializeField, Tooltip("チャージしている量")] private float _chargeAmount = 0f;
    [SerializeField, Tooltip("1秒あたりのチャージ変化速度")] private float _chargeSpeed = 120f;
    [SerializeField, Tooltip("開始チャージ量の最小％")] private float _minStartPercent = 10f;
    [SerializeField, Tooltip("開始チャージ量の最大％")] private float _maxStartPercent = 85f;

    [Header("アニメーション設定")]
    [SerializeField, Tooltip("シェイク時間")]
    private float _shakeDuration = 0.5f;

    [SerializeField, Tooltip("シェイクの強さ")]
    private float _shakeStrength = 7f;

    [SerializeField, Tooltip("シェイクの振動数")]
    private int _shakeVibrato = 100;

    [SerializeField, Tooltip("シェイクのランダム度")]
    private float _shakeRandomness = 90f;

    [SerializeField, Tooltip("シェイク終了後の待機時間")]
    private float _hideDelay = 0.5f;

    private float _minChargeAmount = 0f;
    private float _maxChargeAmount = 100f;
    private bool _isCharging = false;
    private bool _isFalling = false;

    /// <summary>
    /// 現在のチャージ量（0〜100）を取得する。
    /// </summary>
    public float ChargeAmount => _chargeAmount;

    /// <summary>
    /// 現在チャージ中かどうかを取得する。
    /// </summary>
    public bool IsCharging => _isCharging;

    /// <summary>
    /// 初期状態のUI表示を反映する。
    /// </summary>
    private void Awake()
    {
        UpdateGaugeUI();
        HideUI();
    }

    /// <summary>
    /// チャージ中であればゲージの増減とUI更新を行う。
    /// </summary>
    private void Update()
    {
        if (!_isCharging) return;

        _chargeTime += Time.deltaTime;

        if (!_isFalling)
        {
            // 0 → 100 へ上昇
            _chargeAmount += _chargeSpeed * Time.deltaTime;
            if (_chargeAmount >= _maxChargeAmount)
            {
                _chargeAmount = _maxChargeAmount;
                _isFalling = true; // 100到達で下降モードへ切り替え
            }
        }
        else
        {
            // 100 → 0 へ下降
            _chargeAmount -= _chargeSpeed * Time.deltaTime;
            if (_chargeAmount <= _minChargeAmount)
            {
                _chargeAmount = _minChargeAmount;
                _isFalling = false; // 0到達で再び上昇モードへ戻す
            }
        }

        UpdateGaugeUI();
    }

    /// <summary>
    /// ランダムな開始パワーを決めてチャージを開始する。
    /// </summary>
    public void BeginCharge()
    {
        float minStart = Mathf.Min(_minStartPercent, _maxStartPercent);
        float maxStart = Mathf.Max(_minStartPercent, _maxStartPercent);
        float randomPercent = Random.Range(minStart, maxStart);

        _chargeTime = 0f;
        _chargeAmount = Mathf.Lerp(_minChargeAmount, _maxChargeAmount, randomPercent / 100f);
        _isFalling = false;
        _isCharging = true;

        UpdateGaugeUI();
    }

    /// <summary>
    /// チャージを終了し、確定したチャージ量を返す。
    /// </summary>
    /// <returns>リリース時のチャージ量。</returns>
    public float EndCharge()
    {
        _isCharging = false;
        float result = _chargeAmount;
        UpdateGaugeUI();
        return result;
    }

    /// <summary>
    /// ゲージ画像と数値をUIに反映する。
    /// </summary>
    public void UpdateGaugeUI()
    {
        if (_chargeGauge != null)
        {
            _chargeGauge.fillAmount = Mathf.InverseLerp(_minChargeAmount, _maxChargeAmount, _chargeAmount);
        }

        if (_chargeText != null)
        {
            _chargeText.text = $"{Mathf.RoundToInt(_chargeAmount)}%";
        }
    }
    /// <summary>
    /// UIの非表示
    /// </summary>
    public void HideUI()
    {
        _chargeGauge.enabled = false ;
        _chargeText.enabled=false ;
        for (int i = 0; i < _gauge.Count; i++)
        {
            _gauge[i].SetActive(false);
        }
    }
    /// <summary>
    /// UIの表示
    /// </summary>
    public void ShowUI()
    {
        _chargeGauge.enabled = true ;
        _chargeText.enabled = true ;

        for (int i = 0; i < _gauge.Count; i++)
        {
            _gauge[i].SetActive(true);
        }
    }
    /// <summary>
    /// ゲージのアニメーション
    /// </summary>
    public void StartGaugeUI()
{
    _chargeGauge.rectTransform.DOKill();
    _chargeText.rectTransform.DOKill();

    Sequence sequence = DOTween.Sequence();

    // ゲージをシェイク
    sequence.Append(
        _chargeGauge.rectTransform.DOShakeAnchorPos(
            _shakeDuration,
            _shakeStrength,
            _shakeVibrato,
            _shakeRandomness
        )
    );

    // テキストをシェイク
    sequence.Join(
        _chargeText.rectTransform.DOShakeAnchorPos(
            _shakeDuration,
            _shakeStrength,
            _shakeVibrato,
            _shakeRandomness
        )
    );

    // _gaugeの中もシェイク
    for (int i = 0; i < _gauge.Count; i++)
    {
        RectTransform rect = _gauge[i].GetComponent<RectTransform>();

        sequence.Join(
            rect.DOShakeAnchorPos(
                _shakeDuration,
                _shakeStrength,
                _shakeVibrato,
                _shakeRandomness
            )
        );
    }

    // シェイク終了後に待機
    sequence.AppendInterval(_hideDelay);

    // UIを非表示
    sequence.AppendCallback(() =>
    {
        HideUI();
    });
}
}
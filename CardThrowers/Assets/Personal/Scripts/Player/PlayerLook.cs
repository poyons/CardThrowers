using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// カメラにつけるスクリプト
/// </summary>
[RequireComponent(typeof(Camera))]
public class PlayerLook : MonoBehaviour
{
    [Header("視点設定")]
    [SerializeField] private float _mouseSensitivity = 0.05f;

    [Header("上下の視点制限")]
    [SerializeField] private float _minVerticalAngle = -75f;
    [SerializeField] private float _maxVerticalAngle = 75f;

    [Header("左右回転の制限（シューティングは基本OFF）")]
    [SerializeField] private bool _limitHorizontalAngle = false;
    [SerializeField] private float _minHorizontalAngle = -90f;
    [SerializeField] private float _maxHorizontalAngle = 90f;

    private Camera playerCamera;
    private Transform player;
    private float verticalRotation;
    private float horizontalRotation;
    private float initialHorizontalRotation;

    public Transform AimTransform => transform;
    public bool IsCursorLocked => Cursor.lockState == CursorLockMode.Locked;

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
        player = transform.parent;

        if (player == null)
        {
            Debug.LogError("PlayerLook: カメラの親にPlayerを設定してください。", this);
            enabled = false;
            return;
        }

        initialHorizontalRotation = player.eulerAngles.y;
    }

    private void Start()
    {
        verticalRotation = transform.localEulerAngles.x;
        if (verticalRotation > 180f)
        {
            verticalRotation -= 360f;
        }

        verticalRotation = Mathf.Clamp(verticalRotation, _minVerticalAngle, _maxVerticalAngle);
        horizontalRotation = 0f;

        LockCursor(true);
    }

    private void Update()
    {
        Look();
    }

    private void Look()
    {
        if (Mouse.current == null || playerCamera == null || !IsCursorLocked)
        {
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        // 左右：親のPlayerを回転
        horizontalRotation += mouseDelta.x * _mouseSensitivity;
        if (_limitHorizontalAngle)
        {
            horizontalRotation = Mathf.Clamp(horizontalRotation, _minHorizontalAngle, _maxHorizontalAngle);
        }

        player.rotation = Quaternion.Euler(
            0f,
            initialHorizontalRotation + horizontalRotation,
            0f
        );

        // 上下：カメラ自身を回転
        verticalRotation -= mouseDelta.y * _mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, _minVerticalAngle, _maxVerticalAngle);

        transform.localRotation = Quaternion.Euler(
            verticalRotation,
            0f,
            0f
        );
    }

    public void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
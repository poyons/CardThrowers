using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float gravity = -20;
    [SerializeField] float moveSpeed = 5f;

    Vector2 move;

    [Header("状態制御")]
    public bool canMove = true;
    public float speedMultiplier = 1.0f;

    private CharacterController _controller;
    private float _verticalVelocity = 0f;

    public float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }
    private void Update()
    {
        //ReadMoveInputから入力されたキーを取得
        Vector2 moveInput = canMove ? ReadMoveInput() : Vector2.zero;

        Vector3 moveDir = (transform.right * moveInput.x + transform.forward * moveInput.y);

        float currentSpeed = moveSpeed * Mathf.Max(0f, speedMultiplier);

        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }
        _verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = moveDir * currentSpeed;
        velocity.y = _verticalVelocity;

        _controller.Move(velocity * Time.deltaTime);
    }

    /// <summary>
    /// 現在のキーバインドを確認
    /// </summary>
    private Vector2 ReadMoveInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return Vector2.zero;

        float x = 0f;
        float y = 0f;

        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;

        return new Vector2(x, y);

    }
    private void OnMove(InputValue value)
    {
        move = value;
    }
}

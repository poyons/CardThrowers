using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("ˆÚ“®İ’è")]
    [SerializeField]float moveSpeed = 5f;

    Vector2 move;

    private void Update()
    {
        Move();
    }

    private void Move()
    {

    }
    private void OnMove(InputValue value)
    {
        move=value
    }
}

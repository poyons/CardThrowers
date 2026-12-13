using UnityEngine;

public class TestTransform : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float resetInterval = 2f;

    private Rigidbody _rb;
    private Vector3 _firstPos;
    private float _resetTime;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _firstPos = transform.position;
    }

    private void FixedUpdate()
    {
        Vector3 horizontalMove = transform.forward * moveSpeed;
        _rb.linearVelocity = new Vector3(horizontalMove.x, _rb.linearVelocity.y, horizontalMove.z);

        _resetTime += Time.fixedDeltaTime;
        if (_resetTime > resetInterval)
        {
            _rb.position = _firstPos;
            _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
            _resetTime = 0f;
        }
    }
}
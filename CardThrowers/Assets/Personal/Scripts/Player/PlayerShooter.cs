using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// プレイヤーにつけるスクリプト
/// </summary>
public class PlayerShooter : MonoBehaviour
{
    [Header("参照")]
    public Transform aimOrigin;
    public Transform firePoint;
    public GameObject bulletPrefab;
    public PlayerLook playerLook;

    [Header("弾設定")]
    public float bulletSpeed = 25f;
    public float bulletLifeTime = 3f;

    void Awake()
    {
        if (playerLook == null)
        {
            playerLook = GetComponent<PlayerLook>();
        }
        if (aimOrigin == null && Camera.main != null)
        {
            aimOrigin = Camera.main.transform;
        }
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

        // カーソルが外れていたらクリックでロックし直す
        if (playerLook != null && !playerLook.IsCursorLocked)
        {
            playerLook.LockCursor(true);
            return;
        }

        Fire();
    }
    /// <summary>
    /// 発射
    /// </summary>
    private void Fire()
    {
        if (bulletPrefab == null || firePoint == null || aimOrigin == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, aimOrigin.rotation);
        if (bullet.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = aimOrigin.forward * bulletSpeed;
        }
    }

}


using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void FireBullet()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(
            Mouse.current.position.ReadValue()
        );

        Vector2 facingDirection = ((Vector2)mousePosition - (Vector2)transform.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position + (Vector3)(facingDirection * 0.5f),
            Quaternion.identity
        );

        Rigidbody2D rigidBody = bullet.GetComponent<Rigidbody2D>();
        rigidBody.linearVelocity = facingDirection * bulletSpeed;
    }

    private void OnAttack(InputValue inputValue)
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if(inputValue.isPressed)
        {
            FireBullet();
        }
    }
}

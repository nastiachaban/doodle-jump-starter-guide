using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float jumpSpeed = 12f;
    public GameObject bulletPrefab;
    public float bulletSpeed = 15f;

    Rigidbody2D rb;
    Collider2D playerCollider;
    Camera mainCamera;
    float direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            direction = 0f;
            return;
        }

        direction = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) direction -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) direction += 1f;
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Vector3 position = new Vector3(transform.position.x, playerCollider.bounds.max.y + 0.3f, 0f);
                GameObject bullet = Instantiate(bulletPrefab, position, Quaternion.identity);
                bullet.GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * bulletSpeed;
            }
        }

        float cameraBottom = mainCamera.transform.position.y - mainCamera.orthographicSize;
        if (playerCollider.bounds.max.y < cameraBottom)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform") && collision.GetContact(0).normal.y > 0.5f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        }
    }
}

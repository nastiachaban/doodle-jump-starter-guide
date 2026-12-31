using UnityEngine;
using UnityEngine.SceneManagement;

public class Monster : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float shootingRange = 12f;
    public float bulletSpeed = 6f;

    Transform player;
    float shootTimer = 4f;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>().transform;
    }

    void Update()
    {
        if (player == null) return;

        if (Vector2.Distance(transform.position, player.position) > shootingRange)
        {
            shootTimer = 4f;
            return;
        }

        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed;
            shootTimer = 4f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

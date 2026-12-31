using UnityEngine;
using UnityEngine.SceneManagement;

public class Bullet : MonoBehaviour
{
    public bool enemyBullet;

    void Start()
    {
        Destroy(gameObject, 6f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (enemyBullet && other.GetComponent<PlayerController>() != null)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else if (!enemyBullet && other.GetComponent<Monster>() != null)
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}

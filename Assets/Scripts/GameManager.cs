using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject platformPrefab;
    public float platformSpacing = 4.5f;
    public GameObject[] monsterPrefabs;

    float lastPlatformX = 0f;

    void OnEnable()
    {
        // OnEnable also runs after scripts reload during an existing play session.
        if (Application.isPlaying && GetComponent<GameHUD>() == null)
            gameObject.AddComponent<GameHUD>();
    }

    void Start()
    {
        for (int i = 0; i < 50; i++)
        {
            // Start above the starting platform, which is at Y = -3.5.
            SpawnPlatform(-3.5f + (i + 1) * platformSpacing);
            if ((i + 1) % 4 == 0)
            {
                GameObject monster = monsterPrefabs[Random.Range(0, monsterPrefabs.Length)];
                Vector3 position = new Vector3(Random.Range(-6f, 6f), -3.5f + (i + 1.5f) * platformSpacing, 0f);
                Instantiate(monster, position, Quaternion.identity, transform);
            }
        }
    }

    void SpawnPlatform(float yPosition)
    {
        float xPosition;
        do
        {
            xPosition = Random.Range(-6f, 6f);
        }
        while (Mathf.Abs(xPosition - lastPlatformX) < 3.5f);

        lastPlatformX = xPosition;
        Vector3 position = new Vector3(xPosition, yPosition, 0f);
        Instantiate(platformPrefab, position, Quaternion.identity, transform);
    }
}

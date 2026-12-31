using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Attached to the scene's GameManager and restored after script reloads if needed.
[DisallowMultipleComponent]
public class GameHUD : MonoBehaviour
{
    Transform player;
    float startingHeight;
    float highestClimb;
    float runningTimeScale;
    bool paused;
    GUIStyle scoreStyle;
    GUIStyle buttonStyle;
    GUIStyle pausedStyle;

    void Awake()
    {
        runningTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        PlayerController controller = FindFirstObjectByType<PlayerController>();
        if (controller != null)
        {
            player = controller.transform;
            startingHeight = player.position.y;
        }
    }

    void Update()
    {
        if (player != null)
            highestClimb = Mathf.Max(highestClimb, player.position.y - startingHeight);

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();
    }

    void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : runningTimeScale;
    }

    void Restart()
    {
        Time.timeScale = runningTimeScale;
        paused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDestroy()
    {
        if (paused) Time.timeScale = runningTimeScale;
    }

    void OnGUI()
    {
        // Use a consistent logical width across portrait and landscape windows.
        float scale = Screen.width / 732f;
        Matrix4x4 previousMatrix = GUI.matrix;
        Color previousColor = GUI.color;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        if (scoreStyle == null)
        {
            scoreStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 36,
                fontStyle = FontStyle.Italic,
                alignment = TextAnchor.MiddleLeft
            };
            scoreStyle.normal.textColor = new Color(0.08f, 0.09f, 0.08f);
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 24,
                alignment = TextAnchor.MiddleCenter
            };
            pausedStyle = new GUIStyle(scoreStyle)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter
            };
        }

        Fill(new Rect(0, 0, 732, 64), new Color(0.86f, 0.89f, 0.85f));
        Color grid = new Color(0.69f, 0.79f, 0.80f, 0.65f);
        for (int x = 0; x < 732; x += 18)
            Fill(new Rect(x, 0, 1, 62), grid);
        for (int y = 8; y < 64; y += 18)
            Fill(new Rect(0, y, 732, 1), grid);
        // A slightly irregular ink edge, like the reference's paper divider.
        for (int x = 0; x < 732; x += 12)
            Fill(new Rect(x, 60 + Mathf.Sin(x * 0.13f), 12, 4), new Color(0.08f, 0.09f, 0.08f));

        GUI.color = Color.white;
        GUI.Label(new Rect(18, 4, 360, 52), Mathf.FloorToInt(highestClimb * 100f).ToString(), scoreStyle);
        if (paused) GUI.Label(new Rect(330, 4, 180, 52), "Paused", pausedStyle);
        if (GUI.Button(new Rect(520, 10, 72, 42), new GUIContent(paused ? "Play" : "II", paused ? "Resume game" : "Pause game"), buttonStyle))
            TogglePause();
        if (GUI.Button(new Rect(604, 10, 112, 42), "Restart", buttonStyle))
            Restart();

        GUI.color = previousColor;
        GUI.matrix = previousMatrix;
    }

    static void Fill(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
    }
}

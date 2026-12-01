using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public WaveSpawner spawner;        // si rempli, le niveau fonctionne par vagues
    public GameObject exitBlocker;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public string nextSceneName;       // laisse vide pour le dernier niveau
    public float restartDelay = 4f;
    public float panelDistance = 2f;

    int enemiesAlive;
    bool levelCleared;
    bool playerDead;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (spawner == null)
        {
            enemiesAlive = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None).Length;
            Debug.Log("Ennemis à vaincre : " + enemiesAlive);
        }

        foreach (Health h in FindObjectsByType<Health>(FindObjectsSortMode.None))
        {
            if (h.isPlayer) h.onDeath.AddListener(PlayerDied);
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    public void EnemyDied()
    {
        if (playerDead || levelCleared) return;

        if (spawner != null)
        {
            spawner.EnemyDied();
            return;
        }

        enemiesAlive--;
        Debug.Log("Ennemis restants : " + enemiesAlive);
        if (enemiesAlive <= 0) LevelCleared();
    }

    public void AllWavesCleared()
    {
        if (playerDead || levelCleared) return;
        LevelCleared();
    }

    void LevelCleared()
    {
        levelCleared = true;
        if (exitBlocker != null) exitBlocker.SetActive(false);
        if (string.IsNullOrEmpty(nextSceneName)) ShowPanel(victoryPanel);
    }

    void PlayerDied()
    {
        if (playerDead) return;
        playerDead = true;
        ShowPanel(gameOverPanel);
        Invoke(nameof(Restart), restartDelay);
    }

    void ShowPanel(GameObject panel)
    {
        if (panel == null) return;
        Transform cam = Camera.main.transform;
        Vector3 flatForward = new Vector3(cam.forward.x, 0f, cam.forward.z).normalized;
        panel.transform.position = cam.position + flatForward * panelDistance;
        panel.transform.rotation = Quaternion.LookRotation(flatForward);
        panel.SetActive(true);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitReached()
    {
        if (levelCleared && !string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
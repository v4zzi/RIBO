using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    [Header("Comportamiento al caer")]
    [SerializeField] private bool showGameOverPanel = false;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private float restartDelay = 0.5f;

    private bool playerDied = false;

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (playerDied) return;

        if (other.CompareTag("Player"))
        {
            playerDied = true;

            if (showGameOverPanel && gameOverPanel != null)
            {
                if (hudPanel != null) hudPanel.SetActive(false);
                gameOverPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                Invoke(nameof(RestartScene), restartDelay);
            }
        }
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
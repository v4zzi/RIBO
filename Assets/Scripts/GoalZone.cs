using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalZone : MonoBehaviour
{
    [Header("Modo de Meta")]
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private string nextSceneName = "Level2";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI de Victoria Final")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject hudPanel;

    private bool goalTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (goalTriggered) return;

        if (other.CompareTag("Player"))
        {
            goalTriggered = true;

            if (!isFinalLevel && !string.IsNullOrEmpty(nextSceneName))
            {
                LoadNextLevel();
            }
            else
            {
                if (hudPanel != null) hudPanel.SetActive(false);
                if (victoryPanel != null) victoryPanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }



    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
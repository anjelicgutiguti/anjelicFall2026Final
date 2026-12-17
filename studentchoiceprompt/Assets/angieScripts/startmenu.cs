using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameMenu : MonoBehaviour
{
    public GameObject startMenu;
    public GameObject gameOverMenu;
    public GameObject victoryMenu;

    public TextMeshProUGUI deathMessage;

    public bool IsPlaying = false;

    void Start()
    {
        startMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        victoryMenu.SetActive(false);

        IsPlaying = false;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        Debug.Log("Game Start clicked");

        startMenu.SetActive(false);

        IsPlaying = true;
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void GameOver(string reason)
    {
        if (!IsPlaying)
            return;

        IsPlaying = false;

        // REASON = TIME AND OR DEATH BY MONSTER

        deathMessage.text = reason;
        gameOverMenu.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Victory()
    {
        if (!IsPlaying)
            return;

        IsPlaying = false;

        victoryMenu.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}

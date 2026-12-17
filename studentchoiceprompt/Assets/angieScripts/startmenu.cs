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

    public AudioSource backgroundMusic;
    public AudioSource soundEffects;

    public AudioClip berrySound;
    public AudioClip deathSound;
    public AudioClip victorySound;
    public AudioSource entitySound;

    void Start()
    {
        startMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        victoryMenu.SetActive(false);

        backgroundMusic.Play();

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
        entitySound.Play();
    }

    public void GameOver(string reason)
    {
        
        
        backgroundMusic.Stop();
        soundEffects.PlayOneShot(deathSound);
        entitySound.Stop();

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

        IsPlaying = false;

        backgroundMusic.Stop();
        soundEffects.PlayOneShot(victorySound);
        entitySound.Stop();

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

    public void PlayBerrySound()
    {
        soundEffects.PlayOneShot(berrySound);
    }
}

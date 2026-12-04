
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject titlePanel;
    public GameObject settingsPanel;

    [Header("Gameplay")]
    public GameObject player;
    public EnemyController enemyController;
    public NavMeshAgent enemyAgent;

    [Header("Audio")]
    public AudioSource backgroundMusic;

    [Header("Settings Sliders")]
    public Slider enemySpeedSlider;
    public Slider musicVolumeSlider;

    void Start()
    {
        // Display the main menu
        titlePanel.SetActive(true);
        settingsPanel.SetActive(false);

        // Prevent gameplay before pressing Play
        player.SetActive(false);
        enemyController.enabled = false;

        // Match the sliders to the current settings
        enemySpeedSlider.SetValueWithoutNotify(enemyAgent.speed);

        if (backgroundMusic != null)
        {
            musicVolumeSlider.SetValueWithoutNotify(
                backgroundMusic.volume);
        }
    }

    // Called when the Play button is pressed
    public void PlayGame()
    {
        player.SetActive(true);
        enemyController.enabled = true;

        titlePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    // Open the settings menu
    public void OpenSettings()
    {
        titlePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    // Return to the title screen
    public void BackToTitle()
    {
        settingsPanel.SetActive(false);
        titlePanel.SetActive(true);
    }

    // Change the enemy's movement speed
    public void SetEnemySpeed(float speed)
    {
        enemyAgent.speed = speed;
    }

    // Change the background music volume
    public void SetMusicVolume(float volume)
    {
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = volume;
        }
    }

    // Close the game
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private GameObject winPanel;

    [Header("Pause Settings")]
    [SerializeField] private float slowMotionScale = 0.05f;

    private bool isPaused = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void PauseGame()
    {
        isPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = slowMotionScale;

        playerMovement.enabled = false;
        playerWeapon.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {  
        isPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        playerMovement.enabled = true;
        playerWeapon.enabled = true;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }

    public void WinGame()
    {
        winPanel.SetActive(true);

        playerMovement.enabled = false;
        playerWeapon.enabled = false;

        Time.timeScale = 0.05f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReloadLevel()
    {
        Time.timeScale = 1f;
        StartCoroutine(ReloadLevelRoutine());
    }

    IEnumerator ReloadLevelRoutine()
    {
        yield return new WaitForSecondsRealtime(1f);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }
}
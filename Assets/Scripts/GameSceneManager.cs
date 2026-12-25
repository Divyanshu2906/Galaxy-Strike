
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;

    [Header("Player References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerWeapon playerWeapon;

    [Header("Game Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    [Header("Pause Settings")]
    [SerializeField] private float slowMotionScale = 0f;

    private bool isPaused = false;
    private bool gameEnded = false;

    private void Update()
    {
        if (gameEnded) return;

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
        if (gameEnded) return;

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
        if (gameEnded) return;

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
        if (gameEnded) return;

        gameEnded = true;

        winPanel.SetActive(true);

        playerMovement.enabled = false;
        playerWeapon.enabled = false;

        Time.timeScale = slowMotionScale;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoseGame()
    {
        Debug.Log($"LoseGame called, gameEnded={gameEnded}", this);
        if (gameEnded) return;

        gameEnded = true;

        losePanel.SetActive(true);

        playerMovement.enabled = false;
        playerWeapon.enabled = false;

        Time.timeScale = slowMotionScale;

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

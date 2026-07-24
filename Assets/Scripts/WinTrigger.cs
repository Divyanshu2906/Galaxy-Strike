using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private GameSceneManager gameSceneManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameSceneManager.WinGame();
        }
    }
}
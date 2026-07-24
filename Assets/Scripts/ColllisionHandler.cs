using Unity.VisualScripting;
using UnityEngine;

public class ColllisionHandler : MonoBehaviour
{
    [SerializeField] GameObject destroyVFX; 
    GameSceneManager gameSceneManager;

    void Start()
    {
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }
    private void OnTriggerEnter(Collider other)
    {

        if(other.CompareTag("Finish")){
            return;
        }
        
        gameSceneManager.ReloadLevel();
        Instantiate(destroyVFX, transform.position, destroyVFX.transform.rotation);
        Destroy(gameObject);
    }
}


using UnityEngine;
using System.Collections.Generic;

public class EnemyVisibilityTrigger : MonoBehaviour
{
    [Header("Enemy Ships")]
    [SerializeField] private GameObject[] enemyShips;

    private Dictionary<GameObject, Renderer[]> enemyRenderers = new Dictionary<GameObject, Renderer[]>();

    private HashSet<GameObject> revealedShips = new HashSet<GameObject>();

    private void Awake()
    {
        foreach (GameObject ship in enemyShips)
        {
            if (ship == null)
                continue;

            Renderer[] renderers = ship.GetComponentsInChildren<Renderer>(true);

            enemyRenderers.Add(ship, renderers);

            foreach (Renderer rend in renderers)
            {
                rend.enabled = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        foreach (GameObject ship in enemyShips)
        {
            if (ship == null || revealedShips.Contains(ship))
                continue;


            if (other.transform == ship.transform ||
                other.transform.IsChildOf(ship.transform))
            {
                foreach (Renderer rend in enemyRenderers[ship])
                {
                    rend.enabled = true;
                }

                revealedShips.Add(ship);

                Debug.Log(ship.name + " is now visible!");
            }
        }
    }
}

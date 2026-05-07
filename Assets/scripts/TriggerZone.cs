using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Raw: " + other.name + " | Tag: " + other.tag);

        GameObject root = other.transform.root.gameObject;

        Debug.Log("Root: " + root.name + " | Root Tag: " + root.tag);

        if (root.CompareTag("Player"))
        {
            GameObject[] collectibles = GameObject.FindGameObjectsWithTag("Collectible");

            if (collectibles.Length == 0)
            {
                Debug.Log("Congratulations! You collected everything!");
            }
            else
            {
                Debug.Log("You still need to collect all items.");
            }
        }
    }
}

using UnityEngine;

public class PraticalScript : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            Debug.Log("Collected: " + other.gameObject.name);
            Destroy(other.gameObject);
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

public class week4Practical : MonoBehaviour
{
    int collcount = 0;
    int totalScore = 0;

    GameObject currentDoor;
    GameObject currentCollectible;

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed");

            // DOOR INTERACTION
            if (currentDoor != null)
            {
                Debug.Log("Trying to open door");
                currentDoor.GetComponent<Door>().ToggleDoor();
            }

            // COLLECTIBLE INTERACTION (Add this back in!)
            if (currentCollectible != null)
            {
                Collectibles collectible = currentCollectible.GetComponent<Collectibles>();
                
                collcount++;
                totalScore += collectible.score;

                print("Collected: " + collcount);
                print("Score: " + totalScore);

                collectible.Collect();
                currentCollectible = null; 
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // COLLECTIBLE
        if (other.CompareTag("Collectible"))
        {
            currentCollectible = other.gameObject;
        }

        // GOAL AREA
        if (other.CompareTag("GoalArea") && collcount >= 7)
        {
            print("Player entered goal area!");
            print("Total Score: " + totalScore);
            print("Total Collectibles: " + collcount);
        }

        // DOOR
        if (other.CompareTag("Door"))
        {
            currentDoor = other.gameObject;
            Debug.Log("Near door");
        }
    }

    void OnTriggerExit(Collider other)
    {
        // EXIT COLLECTIBLE
        if (other.gameObject == currentCollectible)
        {
            currentCollectible = null;
        }

        // EXIT DOOR
        if (other.gameObject == currentDoor)
        {
            currentDoor = null;
        }
    }
}
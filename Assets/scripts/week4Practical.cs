using Unity.VisualScripting;
using UnityEngine;

public class week4Practical : MonoBehaviour
{
    int collcount = 0;
    int totalScore = 0;

    GameObject currentCollectible;

    //When the player "touch" the area
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            currentCollectible = other.gameObject;
        }

        if (other.CompareTag("GoalArea") && collcount >= 7)
        {
            print("Player entered goal area!");
            print("Total Score: " + totalScore);
            print("Total Collectibles: " + collcount);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == currentCollectible)
        {
            currentCollectible = null;
        }
    }

    void OnInteract()
    {
        if (currentCollectible != null)
        {
            //Refer to the Collectibles script where is the score for each collectible in the group
            Collectibles collectible = currentCollectible.GetComponent<Collectibles>();

            collcount++;
            totalScore += collectible.score;

            print("Collected: " + collcount);
            print("Score: " + totalScore);

            Destroy(currentCollectible);
        }
    }
}

using UnityEngine;

public class PraticalScript : MonoBehaviour
{
    int collcount = 0;
    GameObject currentCollectible; //When a player touches an object, make it checked and save into the variable 

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Collectible")
        {
            currentCollectible = collision.gameObject;
            // collcount ++;
            // print("Player has collected " + collcount + " collectibles.");
            // Destroy(collision.gameObject);
        }

    }

    //If you leave after touching the thing, it'll forget unless u really collected it
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject == currentCollectible)
        {
            currentCollectible = null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "GoalArea" && collcount >= 7)
        {
            print("Player entered Trigger zone with the " + collcount + "collectibles");
        }
    }

    //When player click on the interact button, it will run this function
    void OnInteract()
    {
        //print("Player want to interact with something"); => Testing see whether the key works
        if (currentCollectible != null)
        { //Check whether the capsule is collide to something
            collcount++;
            print("Player has collected " + collcount + " collectibles.");
            Destroy(currentCollectible);
        }
        else
        {
            print("Nothing is collected");
        }
    }


}
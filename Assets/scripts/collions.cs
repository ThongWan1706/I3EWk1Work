using UnityEngine;

public class collions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision)
    {
        //When they hits an object, this message will appear in the console (with the name)
        print("Collided Detected with " + collision.gameObject.name);

        //Check if it collide the floor, a floor will never collide with the floor and hence the floor will not disappear
        //This would work when you assign it to both the floor and the prefab
        //if (collision.gameObject.name == "Plane"){
        // //The Destroy works once it collide, the object will deleted
        // Destroy(gameObject);
        // }
    }

    //This work when the collision stops
    // void OnCollisionExit(Collision collision)
    // {
    //     //When they hits an object, this message will appear in the console (with the name)
    //     print("Collided Detected with " + collision.gameObject.name);
    // }

    //This works when the collision stays (this thing is rested on the surface)
    // void OnCollisionStay(Collision collision)
    // {
    //     //When they hits an object, this message will appear in the console (with the name)
    //     print("Collided with " + collision.gameObject.name);
    // }
}

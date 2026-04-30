using UnityEngine;

public class newScript : MonoBehaviour
{
    //Assigning a variable in unity before the start function
    //Vector3 is a data type that holds x, y and z values in unity
    Vector3 move = new Vector3(0.05f, 0.05f, 0.05f); //for transform
    Vector3 startPosition = new Vector3(0.5f, 0.5f, 0.5f);
    Vector3 endPosition = new Vector3(5.2f, 5.2f, 5.2f);
    Vector3 rotate = new Vector3 (5f, 5f, 5f);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    //They also run one time
    {
        print("This is a new component");
        transform.position = startPosition; //Assign the position to the object

        //print out position value of the object in the console, it will refer to the object that have the script on it
        print(transform.position);

        //print out individual values of the position
        print(transform.position.x); //x-axis
        print(transform.position.y); //y-axis
        print(transform.position.z); //z-axis

        //print out rotation value of the object in the coonsole
        print(transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += move; //Let the object move constantly [Task1]
        transform.Rotate(rotate * Time.deltaTime * 50); 
        //Time.deltaTime help make movement and rotation happen at the same speed on every computer

        //Task 2: When the item reach a certain play, it'll return back
        if (transform.position.x >= endPosition.x || transform.position.x <= startPosition.x)
        //If the original position reaches 5.2, it'll bounce back
        {
            move = -move;
        }
    }
}

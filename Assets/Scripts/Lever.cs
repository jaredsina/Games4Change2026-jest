using UnityEngine;

public class Lever : MonoBehaviour
{
    bool isOn = false;
    bool isBusy = false;
    bool isPlayerNear = false;
    [SerializeField] float currentDistance = 0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private Transform player;
    [SerializeField] private float interactRange = 2f;

    private bool isActivated;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!PlayerInRange()) return;

        if (Input.GetKeyDown(interactKey))
        {

            Activate();
        }



    }

    bool PlayerInRange()
    {
        Vector2 playerPos = new Vector2(player.position.x, player.position.y); //It saves the players location in variable called playerPos
 Vector2 leverPos = new Vector2(transform.position.x, transform.position.y);//It saves the location of the lever in a variale called leverPos
        return Vector2.Distance(playerPos, leverPos) <= interactRange;//It returns true of false to the code if the distance is good of not
    }

    void Activate()
    {
        isActivated = !isActivated;
        Debug.Log("Lever is now" + (isActivated ? "ON" : "OFF")); //If true it will say that lever is true on of off for False
        //

    }
}

// if dino is > 12.5:
//     veloctiy.y -= 4
// if (dino is > 12.5){
//     velocity.y -= 4
// }
// if (player.x == 16){
//     bool isOn = true
//}



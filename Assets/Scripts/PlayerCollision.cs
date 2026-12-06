using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject door;
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    private float doorTimer = 0.0f;
    [SerializeField] private float doorOpenTime = 3.0f;
    Animator doorAnimator;
private new AudioSource audio; // Will hold the AudioSource component
private bool doorIsOpen; // To determine current state of door
private bool startDoorTimer = false;

// Battery Sound
[SerializeField] private AudioClip pickupCollectSound;
[SerializeField] private AudioClip correctSound;
[SerializeField] private AudioClip incorrectSound;

    //Spawn Point
    [SerializeField] private Transform spawnPoint;

    // Cows
    [SerializeField] private GameObject cow1;
    [SerializeField] private GameObject cow2;
    [SerializeField] private GameObject cow3;
    [SerializeField] private GameObject cow4;
    [SerializeField] private GameObject cow5;
    [SerializeField] private GameObject cow6; 
    [SerializeField] private Transform cowSpawn1;
    [SerializeField] private Transform cowSpawn2;
    [SerializeField] private Transform cowSpawn3;
    [SerializeField] private Transform cowSpawn4;
    [SerializeField] private Transform cowSpawn5;
    [SerializeField] private Transform cowSpawn6;
    
    //Arches
    [SerializeField] private GameObject Arch1;
    [SerializeField] private GameObject Arch2;
    [SerializeField] private GameObject Arch3;
    [SerializeField] private GameObject Arch4;

    private bool underArch1 = false;
    private bool underArch2 = false;
    private bool underArch3 = false;
    private bool underArch4 = false;

    private bool isRespawning = false; 

    void Start()

    {
       doorAnimator = door.GetComponent<Animator>(); 
       audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(startDoorTimer)
        {
         doorTimer += Time.deltaTime;
        }
        if (doorTimer > doorOpenTime)
        {
        ShutDoor(); // This is a custom method call
        doorTimer = 0.0f;
        }
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
    // Check if the player hits an object with the houseDoor tag
    if (hit.gameObject.CompareTag("houseDoor") && PickupCollect.pickupAmount >= 4)
        {
        // print("Hit the door!");
        OpenDoor(); // This is a custom method call

        PickupCollect.hud.enabled = false;
        }
        else if(hit.gameObject.CompareTag("houseDoor") && PickupCollect.pickupAmount < 4)
        {
            PickupCollect.hud.enabled = true;

            TextHints.message = "This door needs power to open...";

            TextHints.textOn = true;
        }

        if(hit.gameObject.CompareTag("water")  && !isRespawning)
        {
            isRespawning = true;

            TextHints.message = "Cant go there!";

            TextHints.textOn = true;

            StartCoroutine(Respawn(1.0f));

            Time.timeScale = 0;
        }
        if(hit.gameObject.CompareTag("Sign") && PickupCollect.pickupAmount >= 6)
        {
            SceneManager.LoadScene(2);
        }
        else if(hit.gameObject.CompareTag("Sign") && PickupCollect.pickupAmount < 6)
        {
            TextHints.message = "Recover all six cows.";
            TextHints.textOn = true;
        }

    }
    // Custom open door method
    void OpenDoor()
    {
    // print("Door opening.");
    // Set Animator parameter
    doorAnimator.SetBool("doorOpen", true);
    // Start the door timer
    startDoorTimer = true;
    }
    
    // Custom shut door method
    void ShutDoor()
    {
    // Debug.Log("Door shutting.");
    // Set Animator parameter
    doorAnimator.SetBool("doorOpen", false);
    // Stop the door timer
    startDoorTimer = false;
    }

    //pickup collection
    void OnTriggerEnter(Collider coll)
    {
        if(coll.gameObject.CompareTag("Cow1"))
        {
            PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            cow1.transform.position = cowSpawn1.position;
        }
    else if (coll.gameObject.CompareTag("Cow2"))
        {
           PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            cow2.transform.position = cowSpawn2.position; 
        }
    else if (coll.gameObject.CompareTag("Cow3"))
        {
           PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            cow3.transform.position = cowSpawn3.position; 
        }
    else if (coll.gameObject.CompareTag("Cow4"))
        {
           PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            cow4.transform.position = cowSpawn4.position; 
        }
    else if (coll.gameObject.CompareTag("Cow5"))
        {
           PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            cow5.transform.position = cowSpawn5.position; 
        }
    else if (coll.gameObject.CompareTag("Cow6"))
        {
           PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            cow6.transform.position = cowSpawn6.position; 
        }
    // Arch Puzzle
    if(coll.gameObject.CompareTag("Arch1"))
        {
            TextHints.message = "One";
            TextHints.textOn = true;
            audio.PlayOneShot(correctSound);
            underArch1 = true;
        }
    if(coll.gameObject.CompareTag("Arch2") && underArch1)
        {
            TextHints.message = "Two";
            TextHints.textOn = true;
            audio.PlayOneShot(correctSound);
            underArch2 = true;
        }
    else if (coll.gameObject.CompareTag("Arch2"))
        {
            TextHints.message = "Incorrect Order";
            audio.PlayOneShot(incorrectSound);
            TextHints.textOn = true;
        }
    if(coll.gameObject.CompareTag("Arch3") && underArch2)
        {
            TextHints.message = "Three";
            TextHints.textOn = true;
            audio.PlayOneShot(correctSound);
            underArch3 = true;
        }
    else if (coll.gameObject.CompareTag("Arch3"))
        {
            TextHints.message = "Incorrect Order";
            TextHints.textOn = true;
            audio.PlayOneShot(incorrectSound);
            underArch1 = false;
        }
    if(coll.gameObject.CompareTag("Arch4") && underArch3)
        {
            TextHints.message = "Correct Order";
            TextHints.textOn = true;
            audio.PlayOneShot(correctSound);
            underArch4 = true;
            cow2.SetActive(true);
        }
    else if (coll.gameObject.CompareTag("Arch4"))
        {
            TextHints.message = "Incorrect Order";
            TextHints.textOn = true;
            audio.PlayOneShot(incorrectSound);
            underArch1 = false;
            underArch2 = false;
        }
    if (PickupCollect.pickupAmount >= 6)
        {
            TextHints.message = "Return to base camp.";
            TextHints.textOn = true;
        }
    }

    private IEnumerator Respawn(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        transform.position = spawnPoint.position;

        isRespawning = false;

        Time.timeScale = 1;
    }
}

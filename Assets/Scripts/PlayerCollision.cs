using UnityEngine;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject door;
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    Animator doorAnimator;
private new AudioSource audio; // Will hold the AudioSource component
private bool doorIsOpen; // To determine current state of door
private bool startDoorTimer = false;

// Battery Sound
[SerializeField] private AudioClip pickupCollectSound;

    //Spawn Point
    [SerializeField] private Transform spawnPoint;

    private bool isRespawning = false; 

private float doorTimer = 0.0f;
[SerializeField] private float doorOpenTime = 3.0f;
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

            StartCoroutine(Respawn(2.0f));

            Time.timeScale = 0;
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
        if(coll.gameObject.CompareTag("pickup"))
        {
            PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            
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

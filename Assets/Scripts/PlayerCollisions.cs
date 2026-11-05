using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
 [SerializeField] private GameObject door;
    Animator doorAnimator;

    private bool startDoorTimer = false;
    
    private float doorTimer = 0.0f;

    [SerializeField] private float doorOpenTime = 3.0f;
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;

    private new AudioSource audio;

    private bool doorIsOpen;

    void OpenDoor()
    {
        if (!doorisopen)
        {
            audio.PlayOneShot(doorOpenSound);

            doorIsOpen = true;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorAnimator = Door.GetComponent<Animator>();

        audio GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(startDoorTimer)
        {
            doorTimer += Time.deltaTime;
        }

        if (doortimer > doorOpenTime)
        {
            ShutDoor();

            doorTimer = 0.0f;
        }
    }

    //Collision detection
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if(hit.gameObject.CompareTag("houseDoor"))
        {
            //print("1");
            OpenDoor();
        }
    }
    void OpenDoor()
    {
        doorAnimator.SetBool("doorOpen",true);

        startDoorTimer = true;
        if (!doorisopen)
        {
            audio.PlayOneShot(doorOpenSound);

            doorIsOpen = true;
        }
    

    }
    //void ShutDoor
   // {
   //     doorAnimator.SetBool("doorOpen",false);

  //      startDoorTimer = false;
}


   
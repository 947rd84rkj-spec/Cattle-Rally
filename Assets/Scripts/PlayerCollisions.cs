using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    [SerializeField] private float doorOpenTime = 3.0f;
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Collision detection
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if(hit.gameObject.CompareTag("Cow"))
        {
            //print("1");
            UnderArch();
        }
    }
    private void UnderArch()
    {
        
    }

}

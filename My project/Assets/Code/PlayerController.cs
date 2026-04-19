using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
	// drag is very high when not moving, but when moving it is very low. This is to make the player stop immediately when not moving, but to allow for smooth movement when moving
	// the player moves very fast when moving, but when not moving it stops immediately. This is to make the player feel responsive and to allow for fast movement when needed
	// the player can move in all directions, but when moving diagonally it moves faster. This is to make the player feel more responsive and to allow for faster movement when needed.
	// the best ideas for a running out of time theme are to have a timer that counts down, and when it reaches zero, the player loses. This can be implemented by having a timer that starts at a certain value and counts down every second. When the timer reaches zero, the player loses and the game is over. Another idea is to have a timer that counts up, and when it reaches a certain value, the player wins. This can be implemented by having a timer that starts at zero and counts up every second. When the timer reaches a certain value, the player wins and the game is over.
	// the player must slash their way through enemies which gives them additional time to complete the level. This can be implemented by having enemies that drop time bonuses when defeated. The player can collect these bonuses to increase their remaining time and continue playing. This adds an element of strategy, as the player must decide whether to take the risk of engaging enemies for the potential reward of more time, or to focus on completing the level as quickly as possible.
	// Use this for initialization
	// also being airborne makes the player more directional and slows speed that isnt going in the direction they are facing 
	Rigidbody rb;
    [SerializeField] float moveSpeed = 10f;
	float jumpForce = 5f;
    readonly float groundCheckDistance = 0.1f;
    readonly float groundCheckRadius = 0.4f;
    readonly float groundCheckOffset = 0.7f;
    public bool isGrounded = false;
    readonly float dragGrounded = 1f;
	GameObject Tablet;
	bool istabletup = false;
    //readonly float dragAirborne = 0.3f;
	// acceleration is maxed and the player can reach max speed very quickly, but when not moving it stops immediately. This is to make the player feel responsive and to allow for fast movement when needed, while also allowing for precise control when not moving.
	// the player forces for moving are applied in a footstep manner, meaning that the player will only apply forces when the player is grounded, and when the player is airborne, the player will not apply forces for moving, but will still apply forces for jumping. This is to make the player feel more grounded and to allow for more precise control when on the ground, while also allowing for more freedom of movement when in the air.
	float footstepInterval = 0.4f; // the interval between footstep sounds, in seconds
	Vector3 lastPosition; // the last position of the player, used to calculate the distance traveled for footstep sounds
	//public float footstepmutli = 50f;
	//stay organized
	AudioSource audioSource;
	public AudioClip footstepSound;
	public AudioClip[] jumpSound;
    public bool allowcamera = true;
    void Start () {
		rb = GetComponent<Rigidbody>();
		audioSource = GetComponent<AudioSource>();
		lastPosition = transform.position;
        Tablet = GameObject.Find("tablet");
    }

	// Update is called once per frame
	void Update() {
		footstepInterval -= Time.deltaTime;


		// forces wait until the footstep is played to apply

		if (Input.GetKey(KeyCode.W))
		{
			rb.AddForce(transform.forward * (moveSpeed), ForceMode.Acceleration);
		}
		if (Input.GetKey(KeyCode.S))
		{
			rb.AddForce(-transform.forward * (moveSpeed), ForceMode.Acceleration);
		}
		if (Input.GetKey(KeyCode.A))
		{
			rb.AddForce(-transform.right * (moveSpeed), ForceMode.Acceleration);
		}
		if (Input.GetKey(KeyCode.D))
		{
			rb.AddForce(transform.right * (moveSpeed), ForceMode.Acceleration);
		}
		if (Input.GetKeyDown(KeyCode.Tab))
		{
			istabletup = !istabletup;
		}
		float distanceTraveled = Vector3.Distance(transform.position, lastPosition);
		bool isMoving = distanceTraveled > 0.8f; // adjust this threshold as needed
		if ((isMoving && footstepInterval <= 0f) && (Input.GetKey(KeyCode.W) ||Input.GetKey(KeyCode.A) ||Input.GetKey(KeyCode.S) ||Input.GetKey(KeyCode.D)))

            {
				lastPosition = transform.position;

            audioSource.pitch = Random.Range(0.8f, 1.4f);
            audioSource.PlayOneShot(footstepSound);
				

            footstepInterval = 0.4f;


			}
		
		if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
		{
			rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(jumpSound[Random.Range(0, jumpSound.Length)]);
		}
		
		if (!isGrounded)
		{
			//rb.drag = dragAirborne;
			// minutly subtract velocity that isnt in the direction the player is facing, this makes the player more directional when airborne and allows for more control over movement while in the air

			rb.AddForce(transform.right * -(rb.transform.InverseTransformDirection(rb.velocity).x)/20, ForceMode.Acceleration);

			

           // print((transform.right * -(rb.transform.InverseTransformDirection(rb.velocity).x) / 20));
        }
		else 
        {
            rb.drag = dragGrounded;
        }
		isGrounded = Physics.CheckSphere(transform.position + Vector3.down * groundCheckOffset, groundCheckRadius, LayerMask.GetMask("Ground"));
        if (istabletup)
        {// lerp only the Y position of the board to the player's position plus an offset, this makes the board follow the player smoothly while still allowing for some freedom of movement
            Tablet.transform.position = new Vector3(Tablet.transform.position.x, Mathf.Lerp(Tablet.transform.position.y, transform.position.y, Time.deltaTime * 5), Tablet.transform.position.z);
        }
        else // ts dont work cause it wants to stay at its global position wtf
        {
            Tablet.transform.position = new Vector3(Tablet.transform.position.x, Mathf.Lerp(Tablet.transform.position.y, Tablet.transform.position.y - 5, Time.deltaTime * 5), Tablet.transform.position.z);
        }
        
    }
	void OnTriggerEnter(Collider other)
	{
		if (other.tag == "FellOff")
        {
			transform.position = new Vector3(0, 3, 0);
        }
    }
}

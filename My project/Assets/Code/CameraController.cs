using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CameraController : MonoBehaviour {
    
    readonly float groundCheckRadius = 0.5f;
    readonly float groundCheckOffset = 0.6f;
    // camera controller is used for the fpv camera, it follows the player and rotates based on mouse input. The camera is a child of the player, so it moves with the player. The camera rotates based on mouse input, but it is clamped to prevent it from rotating too far up or down. The camera also has a smooth follow effect, so it doesn't snap to the player's position immediately, but instead follows smoothly. This is implemented by using a lerp function to interpolate between the camera's current position and the player's position.
    // the camera will soften jumps and falls by smoothing the camera's movement. This can be implemented by using a lerp function to interpolate between the camera's current position and the player's position, but with a delay. This will create a smoothing effect that will make jumps and falls feel less jarring and more natural.
    float mouseSensitivity = 100f;
    public Transform playerBody;
    public Transform cameraBody;
    float xRotation = 0f;
    public float yRotation = 0f;
    float smoothTime = 0.1f;
    float smoothVelocityX = 0f;
    float smoothVelocityY = 0f;
    float bottomout = 0.3f; // the camera will hit this and stop suddenly to simulate hitting the ground
    float topout = 0.2f; // the camera will hit this and stop suddenly to simulate hitting the ground
    float normalposition = .0f; // the camera's normal position, which is the player's position plus an offset
    Vector3 normalPos;
    // do not smooth Z axis, as it is not needed for a first person camera
    // the camera will increase in fov as the player moves faster, this can be implemented by using the player's velocity to increase the camera's fov. This will create a sense of speed and excitement as the player moves faster, and will also help to create a more immersive experience.
    float baseFov = 60f;
    float maxFov = 90f;
    float fovIncreaseSpeed = 1.2f;
    float playerSpeed = 0f; //  not including vertical velocity, as it is not needed for a first person camera
    float playerFall = 0f; // the player's vertical velocity, which can be used to determine if the player is falling or jumping. this is also used to determine how hard the camera should hit the bottomout and topout positions, as the harder the fall or jump, the harder the camera should hit the bottomout and topout positions. this can be implemented by using the player's vertical velocity to determine how hard the camera should hit the bottomout and topout positions, and then using a simple distance check to determine if the camera is within a certain distance of the bottomout or topout positions, and if it is, then it will stop moving in that direction.
						   // limtis
    float toplimit = -50f;
    float bottomlimit = 70f;
    PlayerController playerController;
    public  float looksave = 0f;
    Camera cam;
    bool freemouse = false;
    // Use this for initialization
    void Start () {
        playerBody = transform.parent;
        cameraBody = transform;
        Cursor.lockState = CursorLockMode.Locked;
        normalPos = cameraBody.localPosition;
        playerController = playerBody.GetComponent<PlayerController>();
        cam = cameraBody.GetComponent<Camera>();
    }
    // camera pivoting is implemented by rotating the camera around the player based on mouse input. This can be done by using the mouse's X and Y input to rotate the camera around the player. The camera's rotation is clamped to prevent it from rotating too far up or down, which can be implemented by using Mathf.Clamp to limit the rotation angles. The camera's position is also smoothed to create a more natural movement, which can be implemented by using a lerp function to interpolate between the camera's current position and the player's position.
    // Update is called once per frame
    void Update () {
        if (playerController.allowcamera&&freemouse)
        {
            playerBody.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime);
            cameraBody.Rotate(Vector3.right * -Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime);
            Cursor.lockState = CursorLockMode.Locked;
            //print("canmovecamera");
            xRotation += -Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
            xRotation = Mathf.Clamp(xRotation, toplimit, bottomlimit);
        }
        else
        {
            //print("cannotmovecamera&canmovemouse");
            Cursor.lockState = CursorLockMode.None;
        }
        if (Input.GetKeyDown(KeyCode.LeftBracket)) { freemouse = !freemouse; }
        // compute player speed (horizontal) and player fall velocity
        playerSpeed = new Vector3(playerBody.GetComponent<Rigidbody>().velocity.x, 0, playerBody.GetComponent<Rigidbody>().velocity.z).magnitude;
        playerFall = playerBody.GetComponent<Rigidbody>().velocity.y;

        // combine speed-based FOV and right-click zoom into one target FOV, then smooth toward it.
        float zoomOffset = (playerController.allowcamera && Input.GetMouseButton(1)) ? -40f : 0f;
        float minFov = baseFov - 40f;
        float targetFov = baseFov + (playerSpeed * fovIncreaseSpeed) + zoomOffset;
        targetFov = Mathf.Clamp(targetFov, minFov, maxFov);
        float lerpFactor = (zoomOffset < 0f) ? 20f : 5f; // faster when zooming in, slower otherwise
        if (cam != null)
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * lerpFactor);

        // smoothly follow the player, but with a delay to soften jumps and falls 
        // the camera will hit the bottomout and topout positions and stop suddenly to simulate hitting the ground, this is done by checking the camera's position against the bottomout and topout positions, and if it is within a certain distance, it will stop moving in that direction. This can be implemented by using a simple distance check and a boolean flag to indicate whether the camera is currently hitting the bottomout or topout positions.
        
        if (playerFall > 0.8f)
        {
            if (!playerController.isGrounded)
            {
                //print("jumping");
                // the camera moves downward softly as the player jumps, and then smoothly returns to the normal position as the player reaches the peak of the jump. This can be implemented by using a lerp function to interpolate between the camera's current position and the normal position, but with a delay that is based on the player's vertical velocity. The higher the player's vertical velocity, the longer the delay, which will create a more pronounced effect for higher jumps.
                cameraBody.localPosition = new Vector3(cameraBody.localPosition.x, Mathf.Lerp(cameraBody.localPosition.y, topout, Time.deltaTime / smoothTime - 40), cameraBody.localPosition.z);
            }
        }
        else if (playerFall < -0.1f) {
            //print("falling");
            // the player will have the camera raise while falling then snap to a lower position with a factor of playerfall, and then smoothly return to the normal position as the player lands. This can be implemented by using a lerp function to interpolate between the camera's current position and the normal position, but with a delay that is based on the player's vertical velocity. The higher the player's vertical velocity, the longer the delay, which will create a more pronounced effect for higher falls.
            cameraBody.localPosition = new Vector3(cameraBody.localPosition.x, Mathf.Lerp(cameraBody.localPosition.y, normalposition - (bottomout * Mathf.Clamp(-playerFall/3, 0, 3)), Time.deltaTime / smoothTime), cameraBody.localPosition.z);
        }
        else{
            if (Physics.CheckSphere(playerBody.position + Vector3.down * groundCheckOffset, groundCheckRadius, LayerMask.GetMask("Ground")) || playerFall== 0)
                cameraBody.localPosition = new Vector3(cameraBody.localPosition.x, Mathf.Lerp(cameraBody.localPosition.y, 0.6f, Time.deltaTime / smoothTime), cameraBody.localPosition.z);
        }
        // clamp the camera's rotation to prevent it from rotating too far up or down
        transform.rotation = Quaternion.Euler(Mathf.Clamp(xRotation, toplimit, bottomlimit), playerBody.rotation.eulerAngles.y, 0);
        
    }
}

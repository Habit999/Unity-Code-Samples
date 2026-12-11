using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class JSMovementScript : MonoBehaviour
{
    //Jack's re-created movement script for player movement.

    #region Player Movement Variables - Serialized, change game feel
    [SerializeField] public float maxSpeed = 15f; // Maximum player movement speed when not sprinting
    [SerializeField] public float maxSprintSpeed = 25f;//Maximum player movement speed when sprinting
    [SerializeField] public float acceleration = 5f; // Player acceleration
    [SerializeField] public float strafeStrength = 0.5f; // Strength of strafe movement reduction
    [SerializeField] public float jumpForce = 750f; // Jump force (kinda arbitrary?)
    [SerializeField] public float mouseSensitivity = 750f; // Mouse sensitivity, can probably be stored in controls
    [SerializeField] public float floatiness = 1.5f; // Gravity reduction, floaty jump
    [SerializeField] public float wallFallSpeed = 1f; //wallrun falling speed
    [SerializeField] public float airResistance = 0.5f; // Air resistance mutliplier, floaty jump
    [SerializeField] public float rayLength = 0.8f; // how much you can turn away from a wall before you lose grip
    #endregion

    #region Misc Storage Variables - !Serialized
    private Rigidbody rb;
    float originalMaxSpeed;
    private Camera playerCamera;
    TMP_Text PlaystateLabel;
    string playstateLabelString = "";
    #endregion

    #region Misc Movement Related Variable Holders - !Serialized
    bool playerAlignedToCamera = true;
    bool canJump = true;
    bool wallRunContinue = false;
    Collider currentWallToRun;
    #endregion


    enum PlayerMovementState {isGrounded, isInAir, isFreeFalling, isWallrunning, isStunned, isSliding }
    PlayerMovementState currentPlayerMovementState = PlayerMovementState.isGrounded;

    void Start() //Initialises Fixed Storage Variables which are referenced later in Update code
    {
        rb = GetComponent<Rigidbody>(); //grab the rigidbody of the player, no need to serialize as this script will always be attached to an object with a rigidbody
        playerCamera = GetComponentInChildren<Camera>();
        originalMaxSpeed = maxSpeed; //set the original maxspeed of the player that was set, so it can revert to this value when the player isn't sprinting anymore
        Cursor.lockState = CursorLockMode.Locked; //Lock the cursor to the screen because you're controlling the player and the mouse will change the rotation for movement
        PlaystateLabel = FindObjectOfType<TMP_Text>();
    } 

    bool IsGrounded()
    {
        if (Physics.Raycast(gameObject.transform.position, Vector3.down, 1.1f)) //perform a raycast to see if we're standing on something
        {
            currentPlayerMovementState = PlayerMovementState.isGrounded;
            return true;
        }
        else if (currentPlayerMovementState != PlayerMovementState.isWallrunning) 
        {
            if (Mathf.Abs(rb.velocity.x + rb.velocity.z) < 0.1)
            {
                currentPlayerMovementState = PlayerMovementState.isFreeFalling;
            }
            else 
            {
                currentPlayerMovementState = PlayerMovementState.isInAir;
            }
            return false;
        }
        return false;
    }

    bool IsNextToWall(out string direction)
    {
        if (Physics.Raycast(gameObject.transform.position, gameObject.transform.right, rayLength))
        {
            Debug.DrawRay(gameObject.transform.position, (gameObject.transform.right * rayLength), Color.red, 0.1f);
            direction = "right";
            return true;
        } 
        else if (Physics.Raycast(gameObject.transform.position, -gameObject.transform.right, rayLength)) 
        {
            Debug.DrawRay(gameObject.transform.position, (-gameObject.transform.right * rayLength), Color.blue, 0.1f);
            direction = "left";
            return true;
        } 
        else 
        {
            direction = null;
            currentPlayerMovementState = PlayerMovementState.isInAir;
            return false;
        }
    }

    void MoveCamera(Vector3 Rotation)
    {
        // Reset camera rotation around the z-axis if grounded or in the air
        //if (currentPlayerMovementState == PlayerMovementState.isGrounded || currentPlayerMovementState == PlayerMovementState.isInAir)
        //{
        //    Vector3 currentRotation = playerCamera.transform.localRotation.eulerAngles;
        //    currentRotation.z = 0f;
        //    //playerCamera.transform.localRotation = Quaternion.Euler(currentRotation);
        //}

        // Apply rotation
        Vector3 newRotation = playerCamera.transform.localRotation.eulerAngles + Rotation;
        float currentXRotation = newRotation.x;

        // Clamp rotation to limit looking up and down to 90 degrees downwards from looking straight ahead
        if (currentXRotation > 180f) // Convert angles larger than 180 to negative values
        {
            currentXRotation -= 360f;
        }
        float clampedXRotation = Mathf.Clamp(currentXRotation, -80f, 80f);
        //float clampedXRotation = Mathf.Clamp(currentXRotation, -80f, 80f);
        newRotation.x = clampedXRotation;

        playerCamera.transform.localRotation = Quaternion.Euler(newRotation);
    }

    void AlignPlayerToCamera()
    {
        Vector3 cameraForward = playerCamera.transform.forward;
        cameraForward.y = 0; // ensure no rotation around y-axis
        transform.rotation = Quaternion.LookRotation(cameraForward);
        playerAlignedToCamera = true;
    }

    void Update() //Movement code and calculations
    {
        PlaystateLabel.text = playstateLabelString;
        #region Grab the inputs and perform the movement calculations
        float horizontalMovement = Input.GetAxis("Horizontal"); //strafe
        float verticalMovement = Input.GetAxis("Vertical"); //forward / backwards
        Vector3 moveDirection = new Vector3(horizontalMovement, 0f, verticalMovement).normalized; //vector normalized to see what direction the player wants to move
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime; //get mouse left / right
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime; //get mouse up / down (SHOULD NOT AFFECT MOVEMENT)
        Vector3 desiredVelocity = transform.forward * verticalMovement + transform.right * horizontalMovement * strafeStrength; // Calculate desired velocity
        desiredVelocity *= maxSpeed; 
        Vector3 currentVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z); // Calculate current velocity
        Vector3 accelerationVector = (desiredVelocity - currentVelocity) * acceleration; // Calculate acceleration
        #endregion
        playstateLabelString = $"State: {currentPlayerMovementState.ToString()}\r\nCurrent Velocity:{currentVelocity.ToString()}\r\nSpeedometer:{Mathf.Abs(rb.velocity.x + rb.velocity.z).ToString().Trim('.')} m/s";


        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            maxSpeed = originalMaxSpeed;
        }
        MoveCamera(Vector3.left * mouseY);  // allow the camera to look up and down, but not roll

        IsGrounded();
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            maxSpeed = maxSprintSpeed;
            playstateLabelString += "\r\nSprinting";
        }
        AlignPlayerToCamera();
        

        switch (currentPlayerMovementState)
        {
            case PlayerMovementState.isGrounded:
                currentWallToRun = null;
                wallRunContinue = false;
                transform.Rotate(Vector3.up * mouseX); //rotate the player in the direction of the horizontal mouse movement, this will also move the camera
                rb.AddForce(accelerationVector); // Apply acceleration
                if (Input.GetButtonDown("Jump"))
                {
                    playstateLabelString += "\r\nJUMP!";
                    rb.AddForce(Vector3.up * jumpForce);
                    currentPlayerMovementState = PlayerMovementState.isInAir;
                }
                rb.velocity *= 1f - (airResistance /2 ) * Time.deltaTime;
                return;
            case PlayerMovementState.isInAir:
                currentWallToRun = null;
                wallRunContinue = false;
                rb.useGravity = true;
                transform.Rotate(Vector3.up * mouseX); //rotate the player in the direction of the horizontal mouse movement, this will also move the camera
                rb.AddForce(accelerationVector); // Apply acceleration
                rb.AddForce(Vector3.up * floatiness); // Apply gravity (reduced for floaty feel)d
                if (Mathf.Abs(currentVelocity.x + currentVelocity.z) < 0.5) 
                {
                    currentPlayerMovementState = PlayerMovementState.isFreeFalling;
                }
                rb.velocity *= 1f - airResistance * Time.deltaTime;
                return; 
            case PlayerMovementState.isFreeFalling:
                transform.Rotate(Vector3.up * mouseX);
                currentWallToRun = null;
                rb.useGravity = true;
                rb.AddForce(Vector3.down * wallFallSpeed); //downfall accelerator
                rb.velocity *= 1f - airResistance * Time.deltaTime;
                return;
            case PlayerMovementState.isWallrunning:
                string direction;
                IsNextToWall(out direction);
                if (Input.GetButtonDown("Jump"))
                {
                    playstateLabelString += "\r\nWALLRUN JUMP!";
                    rb.AddForce(Vector3.up * jumpForce);
                    if (direction != null) 
                    {
                        rb.AddForce(accelerationVector * 2f);
                    }
                    currentPlayerMovementState = PlayerMovementState.isInAir;
                    return;
                }
                playerAlignedToCamera = false;
                transform.Rotate(Vector3.up * mouseX);

                if (currentWallToRun != null)
                {
                    // Retrieve the normal vector of the wall
                    Vector3 wallNormal = currentWallToRun.transform.forward; // Example: assuming wall normal is along the forward direction of the wall
                    Vector3 desiredVelocityOnWall = Vector3.ProjectOnPlane(desiredVelocity, wallNormal).normalized * maxSpeed;
                    Vector3 accelerationVectorOnWall = (desiredVelocityOnWall - currentVelocity) * acceleration;
                    rb.AddForce(accelerationVectorOnWall);
                    playstateLabelString += $"\r\nWall Normal:{wallNormal}";
                    playstateLabelString += $"\r\nDesVelOnWall:{desiredVelocityOnWall}";
                    playstateLabelString += $"\r\nAccVelOnWall:{accelerationVectorOnWall}";
                }

                rb.AddForce(Vector3.down * wallFallSpeed);
                rb.velocity *= 1f - airResistance * Time.deltaTime;
                return;
            case PlayerMovementState.isStunned:
                return;
            default:
                return;
        } 
    }

    public void OnTriggerEnter(Collider collider) //player collision
    {
        if (collider.gameObject.GetComponent<WallType>()) //player has hit a wall runnable wall
        {
            currentWallToRun = collider;
            currentPlayerMovementState = PlayerMovementState.isWallrunning;
            rb.useGravity = false; //turn off gravity, wallslide speed will determine how fast you fall
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (currentWallToRun == null) //player has hit anything other than a wall runnable wall
        {
            currentPlayerMovementState = PlayerMovementState.isFreeFalling;
        }
    }


    //public void OnCollisionStay(Collision collision)
    //{
    //    if (collision.gameObject.GetComponent<WallType>()) //player has hit a wall runnable wall
    //    {
    //        currentWallToRun = collision;
    //    }
    //}

    //public void OnTriggerStay(Collider collision)
    //{
    //    if (collision.gameObject.GetComponent<WallType>()) //player has hit a wall runnable wall
    //    {
    //        wallRunContinue = true;

    //    }
    //}

    //public void OnTriggerExit(Collider collision)
    //{
    //    if (!IsGrounded())
    //    {
    //        currentPlayerMovementState = PlayerMovementState.isInAir;
    //    }
    //}
}
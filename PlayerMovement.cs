using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Transform cam;
    public bool screenLock = true;

    [Header("Movement")]
    private float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public float slideSpeed;

    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;

    [Header("Lerp Tuning")]
    public float baseLerpSpeed = 4f;
    public float slopeLerpFactor = 1.5f;

    

    // ground drag removed

    [Header("Jumping")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [Header("Crouching")]
    public float crouchSpeed;
    public float crouchYScale;
    private float startYScale;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public bool grounded;

    // state flags used by other scripts
    public bool climbing;
    public bool freeze;
    public bool restricted;
    public bool unlimited;
    public bool dashing;
    public bool wallrunning;
    public float maxYSpeed;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitingSlope;
    

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;
    public Vector3 velocity = Vector3.zero;
    public float gravityMultiplier = 4f;
    public float baseGravityMultiplier = 4f;

    CharacterController controller;
    private CapsuleCollider capsule;

    public MovementState state;
    public enum MovementState
    {
        walking,
        sprinting,
        crouching,
        sliding,
        air
    }

    public bool sliding;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
            Debug.LogError("CharacterController component not found!");

        capsule = GetComponent<CapsuleCollider>();
        if (orientation == null)
            orientation = transform;

        if (playerHeight <= 0f)
            playerHeight = controller != null ? controller.height : (capsule != null ? capsule.height : transform.localScale.y);

        readyToJump = true;
        moveSpeed = walkSpeed;
        desiredMoveSpeed = walkSpeed;
        lastDesiredMoveSpeed = walkSpeed;

        startYScale = transform.localScale.y;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            screenLock = !screenLock;
        }

        if (screenLock)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        transform.rotation = Quaternion.Euler(0, cam.rotation.eulerAngles.y, 0);

        // ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        MyInput();
        SpeedControl();
        StateHandler();

        // apply gravity
        if (grounded && velocity.y < 0)
        {
            velocity.y = -2f; // small downward velocity to keep grounded
        }
        else
        {
            velocity.y += Physics.gravity.y * gravityMultiplier * Time.deltaTime;
        }

        // cap vertical speed when a max is set (used by dash)
        if (maxYSpeed > 0f && velocity.y > maxYSpeed)
        {
            velocity.y = maxYSpeed;
        }

        // ground drag removed
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // when to jump
        if (Input.GetKeyDown(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }

        // start crouch
        if (Input.GetKeyDown(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
        }

        // stop crouch
        if (Input.GetKeyUp(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }
    }

    private void StateHandler()
    {
        // Mode - Sliding
        if (sliding)
        {
            state = MovementState.sliding;

            if (OnSlope() && velocity.y < 0.1f)
                desiredMoveSpeed = slideSpeed;

            else
                desiredMoveSpeed = sprintSpeed;
        }

        // Mode - Crouching
        else if (Input.GetKey(crouchKey))
        {
            state = MovementState.crouching;
            desiredMoveSpeed = crouchSpeed;
        }

        // Mode - Sprinting
        else if(grounded && Input.GetKey(sprintKey))
        {
            state = MovementState.sprinting;
            desiredMoveSpeed = sprintSpeed;
        }

        // Mode - Walking
        else if (grounded)
        {
            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        // Mode - Air
        else
        {
            state = MovementState.air;
            desiredMoveSpeed = moveSpeed;
        }

        // check if desiredMoveSpeed has changed drastically
        if(Mathf.Abs(desiredMoveSpeed - lastDesiredMoveSpeed) > 4f && moveSpeed != 0)
        {
            StopAllCoroutines();
            StartCoroutine(SmoothlyLerpMoveSpeed());
        }
        else
        {
            moveSpeed = desiredMoveSpeed;
        }

        lastDesiredMoveSpeed = desiredMoveSpeed;
    }

    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        // smoothly lerp movementSpeed to desired value
        float time = 0;
        float difference = Mathf.Abs(desiredMoveSpeed - moveSpeed);
        float startValue = moveSpeed;

        while (time < difference)
        {
            moveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);

            if (OnSlope())
            {
                float slopeAngle = Vector3.Angle(Vector3.up, slopeHit.normal);
                float slopeAngleIncrease = 1 + (slopeAngle / 90f);

                time += Time.deltaTime * baseLerpSpeed * slopeLerpFactor * slopeAngleIncrease;
            }
            else
                time += Time.deltaTime * baseLerpSpeed;

            yield return null;
        }

        moveSpeed = desiredMoveSpeed;
    }

    private void MovePlayer()
    {
        // Skip normal movement calculation if sliding - let the Sliding script handle it
        if (!sliding)
        {
            // preserve dash momentum while dashing instead of overwriting it
            if (!dashing)
            {
                // calculate movement direction
                moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

                // on slope
                if (OnSlope() && !exitingSlope)
                {
                    Vector3 slopeDir = GetSlopeMoveDirection(moveDirection);
                    velocity.x = slopeDir.x * moveSpeed;
                    velocity.z = slopeDir.z * moveSpeed;

                    if (velocity.y > 0)
                        velocity.y = 0;
                }

                // on ground
                else if (grounded)
                {
                    velocity.x = moveDirection.normalized.x * moveSpeed;
                    velocity.z = moveDirection.normalized.z * moveSpeed;
                }

                // in air
                else
                {
                    velocity.x += moveDirection.normalized.x * moveSpeed * airMultiplier * Time.deltaTime;
                    velocity.z += moveDirection.normalized.z * moveSpeed * airMultiplier * Time.deltaTime;
                }
            }
        }

        // move the character controller (always, whether sliding or not)
        if (controller != null)
            controller.Move(velocity * Time.deltaTime);
    }

    private void SpeedControl()
    {
        // Don't limit speed while sliding - let the slide script control it
        if (sliding)
            return;

        // Don't limit dash speed while dashing
        if (dashing)
            return;

        // limiting speed on slope
        if (OnSlope() && !exitingSlope)
        {
            Vector3 flatVel = new Vector3(velocity.x, 0f, velocity.z);
            if (flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                velocity.x = limitedVel.x;
                velocity.z = limitedVel.z;
            }
        }

        // limiting speed on ground or in air
        else
        {
            Vector3 flatVel = new Vector3(velocity.x, 0f, velocity.z);

            // limit velocity if needed
            if (flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                velocity.x = limitedVel.x;
                velocity.z = limitedVel.z;
            }
        }
    }

    private void Jump()
    {
        exitingSlope = true;

        // reset y velocity and apply jump force
        velocity.y = 0f;
        velocity.y = Mathf.Sqrt(jumpForce * -2f * Physics.gravity.y);
    }
    private void ResetJump()
    {
        readyToJump = true;

        exitingSlope = false;
    }

    public bool OnSlope()
    {
        if(Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }

        return false;
    }

    public Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        return Vector3.ProjectOnPlane(direction, slopeHit.normal).normalized;
    }
}

using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class ThirdPersonMovement : MonoBehaviour
{
    public CharacterController controller;
    public Transform cam;

    public float speed = 6f;
    public float walkSpeed = 6f;
    public float runSpeed = 15f;
    public float gravity = -13f;
    public float jumpHeight = 3;
    Vector3 velocity;
    bool isGrounded;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    public float turnSmoothTime = 0.1f;
    public float turnSmoothVelocity;

    public bool screenLock = true;

    [Header("Crouching")]
    public float crouchHeight = 1f;
    private float originalHeight;
    public float crouchSpeed = 3f;
    private bool isCrouching = false;



    // Update is called once per frame
    void Update()
    {
        //jump
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
        }

        //gravity
        velocity.y += gravity * Time.deltaTime;
        //movement
        bool runPressed = Input.GetKey("left shift");
        controller.Move(velocity * Time.deltaTime);

        if (isCrouching)
        {
            speed = crouchSpeed;
        }
        else if (runPressed)
        {
            speed = runSpeed;
        }
        else
        {
            speed = walkSpeed;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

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
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
	    Cursor.visible = false;
        originalHeight = controller.height;
    }

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            if (isCrouching == false)
            {
                isCrouching = true;
                controller.height = crouchHeight;
                speed = crouchSpeed;
                Debug.Log("Crouching");
            }
        }

        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            if (isCrouching == true)
            {
                isCrouching = false;
                controller.height = originalHeight;
                speed = walkSpeed;
                Debug.Log("Standing up");
            }
        }
    }



}

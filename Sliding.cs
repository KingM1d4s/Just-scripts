using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sliding : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform playerObj;
    private PlayerMovement pm;
    private CharacterController controller;

    [Header("Sliding")]
    public float maxSlideTime;
    public float slideForce;
    private float slideTimer;

    public float slideYScale;
    private float startYScale;
    public float slideHeightOffset = 0.5f;  // how much to lower the character
    private float startYPosition;
    private float startControllerHeight;
    public float slideControllerHeight = 1f;  // CharacterController height while sliding

    [Header("Input")]
    public KeyCode slideKey = KeyCode.LeftControl;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 slideDirection;  // stored direction when sliding starts


    private void Start()
    {
        pm = GetComponent<PlayerMovement>();
        controller = GetComponent<CharacterController>();

        startYScale = playerObj.localScale.y;
        if (controller != null)
            startControllerHeight = controller.height;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(slideKey) && (horizontalInput != 0 || verticalInput != 0) && pm.grounded)
            StartSlide();

        if (Input.GetKeyUp(slideKey) && pm.sliding)
            StopSlide();
    }

    private void FixedUpdate()
    {
        if (pm.sliding)
            SlidingMovement();
    }

    private void StartSlide()
    {
        pm.sliding = true;

        // Store the initial slide direction
        slideDirection = (orientation.forward * verticalInput + orientation.right * horizontalInput).normalized;

        playerObj.localScale = new Vector3(playerObj.localScale.x, slideYScale, playerObj.localScale.z);
        
        // Lower the character position
        startYPosition = transform.position.y;
        transform.position = new Vector3(transform.position.x, transform.position.y - slideHeightOffset, transform.position.z);

        // Reduce CharacterController height
        if (controller != null)
            controller.height = slideControllerHeight;

        slideTimer = maxSlideTime;
    }

    private void SlidingMovement()
    {
        // Use the stored slide direction - cannot change directions while sliding
        Vector3 slideDir = slideDirection;

        // sliding normal
        if(!pm.OnSlope() || pm.velocity.y > -0.1f)
        {
            // Apply slide force in the stored direction
            // Calculate current horizontal speed
            float currentHorizontalSpeed = new Vector3(pm.velocity.x, 0, pm.velocity.z).magnitude;
            
            // Maintain or increase speed towards slideForce
            if (currentHorizontalSpeed < slideForce)
            {
                currentHorizontalSpeed += slideForce * Time.deltaTime;
            }
            
            // Set velocity in slide direction, preserve Y (gravity)
            pm.velocity = slideDir * currentHorizontalSpeed + Vector3.up * pm.velocity.y;

            slideTimer -= Time.deltaTime;
        }

        // sliding down a slope
        else
        {
            Vector3 slopeDir = pm.GetSlopeMoveDirection(slideDir);
            
            // Calculate current horizontal speed
            float currentHorizontalSpeed = new Vector3(pm.velocity.x, 0, pm.velocity.z).magnitude;
            if (currentHorizontalSpeed < slideForce)
            {
                currentHorizontalSpeed += slideForce * Time.deltaTime;
            }
            
            // Set velocity in slope direction, preserve Y (gravity)
            pm.velocity = slopeDir * currentHorizontalSpeed + Vector3.up * pm.velocity.y;
        }

        if (slideTimer <= 0)
            StopSlide();
    }

    private void StopSlide()
    {
        pm.sliding = false;

        playerObj.localScale = new Vector3(playerObj.localScale.x, startYScale, playerObj.localScale.z);
        
        // Restore the character position
        transform.position = new Vector3(transform.position.x, startYPosition, transform.position.z);

        // Restore CharacterController height
        if (controller != null)
            controller.height = startControllerHeight;
        
        StartCoroutine(SlideCooldown());
    }

    private IEnumerator SlideCooldown()
    {
        yield return new WaitForSeconds(0.5f);
        pm.sliding = false;
    }
}

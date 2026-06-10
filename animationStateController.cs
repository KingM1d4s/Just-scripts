using UnityEngine;

public class animationStateController : MonoBehaviour
{
    Animator animator;
    int isWalkingHash;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        isWalkingHash = Animator.StringToHash("isWalking");
    }

    // Update is called once per frame
    void Update()
    {
        bool isRunning = animator.GetBool("isRunning");
        bool isWalking = animator.GetBool(isWalkingHash);
        bool forwardPressed = Input.GetKey("w");
        bool leftPressed = Input.GetKey("a");
        bool rightPressed = Input.GetKey("d");
        bool backPressed = Input.GetKey("s");
        bool runPressed = Input.GetKey("left shift");

        //if player pressing z then character walk anim
        if (!isWalking && forwardPressed)
        {
            animator.SetBool(isWalkingHash, true);
        }
        if (!isWalking && rightPressed)
        {
            animator.SetBool(isWalkingHash, true);
        }
        if (!isWalking && leftPressed)
        {
            animator.SetBool(isWalkingHash, true);
        }
        if (!isWalking && backPressed)
        {
            animator.SetBool(isWalkingHash, true);
        }
        //if player not pressing z then character walk anim
        if (isWalking && !forwardPressed && !rightPressed && !leftPressed && !backPressed)
        {
            animator.SetBool(isWalkingHash, false);
        }
        //same stuff but for running
        if (!isRunning && forwardPressed && runPressed)
        {
            animator.SetBool("isRunning", true);
        }
        if (!isRunning && leftPressed && runPressed)
        {
            animator.SetBool("isRunning", true);
        }
        if (!isRunning && rightPressed && runPressed)
        {
            animator.SetBool("isRunning", true);
        }
        if (!isRunning && backPressed && runPressed)
        {
            animator.SetBool("isRunning", true);
        }
        if(isRunning && (!forwardPressed && !rightPressed && !leftPressed && !backPressed || !runPressed))
        {
            animator.SetBool("isRunning", false);
        }
    }
}

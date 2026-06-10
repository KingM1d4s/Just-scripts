using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LedgeGrabbing : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement pm;
    public Transform orientation;
    public Transform cam;

    [Header("Ledge Grabbing")]
    public float moveToLedgeSpeed = 10f;
    public float maxLedgeGrabDistance = 2f;

    public float minTimeOnLedge = 0.2f;
    private float timeOnLedge;

    public bool holding;

    [Header("Ledge Jumping")]
    public KeyCode jumpKey = KeyCode.Space;
    public float ledgeJumpForwardForce = 10f;
    public float ledgeJumpUpwardForce = 8f;

    [Header("Ledge Detection")]
    public float ledgeDetectionLength = 1f;
    public float ledgeSphereCastRadius = 0.5f;
    public LayerMask whatIsLedge;

    private Transform lastLedge;
    private Transform currLedge;

    private RaycastHit ledgeHit;

    [Header("Exiting")]
    public bool exitingLedge;
    public float exitLedgeTime = 0.2f;
    private float exitLedgeTimer;

    private void Update()
    {
        LedgeDetection();
        SubStateMachine();
    }

    private void SubStateMachine()
    {
        // HOLDING
        if (holding)
        {
            FreezeOnLedge();

            timeOnLedge += Time.deltaTime;

            // Allow jumping only after minimum hold time
            if (timeOnLedge > minTimeOnLedge)
            {
                if (Input.GetKeyDown(jumpKey))
                {
                    LedgeJump();
                }
            }
        }

        // EXITING
        else if (exitingLedge)
        {
            if (exitLedgeTimer > 0)
            {
                exitLedgeTimer -= Time.deltaTime;
            }
            else
            {
                exitingLedge = false;
            }
        }
    }

    private void LedgeDetection()
    {
        // Prevent re-grabbing
        if (holding || exitingLedge)
        return;

        Vector3 origin = transform.position + Vector3.up;

        bool ledgeDetected = Physics.SphereCast(
            origin,
            ledgeSphereCastRadius,
            cam.forward,
            out ledgeHit,
            ledgeDetectionLength,
            whatIsLedge
        );

        if (!ledgeDetected)
            return;

        // Must press jump key to grab ledge
        if (!Input.GetKeyDown(jumpKey))
            return;

        // Prevent grabbing same ledge repeatedly
        if (ledgeHit.transform == lastLedge)
            return;

        float distanceToLedge =
            Vector3.Distance(transform.position, ledgeHit.point);

        if (distanceToLedge < maxLedgeGrabDistance)
        {
            EnterLedgeHold();
        }
    }

    private void EnterLedgeHold()
    {
        holding = true;

        currLedge = ledgeHit.transform;
        lastLedge = ledgeHit.transform;

        timeOnLedge = 0f;

        pm.velocity = Vector3.zero;

        pm.freeze = false;
        pm.restricted = true;
        pm.unlimited = true;
    }

    private void FreezeOnLedge()
    {
        if (currLedge == null)
        {
            ExitLedgeHold();
            return;
        }

        Vector3 targetPosition = ledgeHit.point;
        Vector3 moveDirection = (targetPosition - transform.position);

        float distanceToLedge = moveDirection.magnitude;

        // Pull player toward ledge
        if (distanceToLedge > 0.75f)
        {
            pm.velocity = moveDirection.normalized * moveToLedgeSpeed;
        }
        else
        {
            // Freeze player at ledge
            pm.velocity = Vector3.zero;

            if (!pm.freeze)
                pm.freeze = true;
        }

        // Failsafe
        if (distanceToLedge > maxLedgeGrabDistance + 1f)
        {
            ExitLedgeHold();
        }
    }

    private void LedgeJump()
    {
        ExitLedgeHold();

        Vector3 forceToAdd =
            cam.forward * ledgeJumpForwardForce +
            orientation.up * ledgeJumpUpwardForce;

        pm.velocity = Vector3.zero;
        pm.velocity += forceToAdd;
    }

    private void ExitLedgeHold()
    {
        holding = false;

        exitingLedge = true;
        exitLedgeTimer = exitLedgeTime;

        timeOnLedge = 0f;

        pm.freeze = false;
        pm.restricted = false;
        pm.unlimited = false;

        Invoke(nameof(ResetLastLedge), 1f);
    }

    private void ResetLastLedge()
    {
        lastLedge = null;
    }
}
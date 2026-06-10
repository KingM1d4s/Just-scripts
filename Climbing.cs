using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Climbing : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    private PlayerMovement pm;
    public LayerMask whatIsWall;

    [Header("Climbing")]
    public float climbSpeed = 3f;

    public float climbDuration = 0.5f;  // max time per climb
    private float climbTimer;

    private bool climbing;

    [Header("Detection")]
    public float detectionLength = 1f;
    public float sphereCastRadius = 0.3f;
    public float maxWallLookAngle = 45f;
    private float wallLookAngle;

    private RaycastHit frontWallHit;
    private bool wallFront;

    // wall-face lockout
    private Transform lastWallClimbed;
    private Collider lastWallCollider;
    private Vector3 lastWallNormal;
    private bool lockedWallFace = false;
    public float faceAngleTolerance = 5f;
    [Header("Debug")]
    public bool debugLogs = true;

    public KeyCode climbKey = KeyCode.Space;

    private void Start()
    {
        pm = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        WallCheck();
        HandleClimbingState();

        if (climbing)
            PerformClimbingMovement();

        // unlock wall face when grounded again
        if (pm.grounded)
        {
            lockedWallFace = false;
            lastWallClimbed = null;
        }
    }

    private void WallCheck()
    {
        wallFront = Physics.SphereCast(
            transform.position,
            sphereCastRadius,
            orientation.forward,
            out frontWallHit,
            detectionLength,
            whatIsWall
        );

        if (wallFront)
        {
            wallLookAngle = Vector3.Angle(orientation.forward, -frontWallHit.normal);
            if (debugLogs) Debug.Log("WallCheck: front=" + wallFront + " hit=" + (frontWallHit.transform!=null?frontWallHit.transform.name:"null") + " angle=" + wallLookAngle + " lockedFace=" + lockedWallFace);
        }
    }

    private void HandleClimbingState()
    {
        bool spaceHeld = Input.GetKey(climbKey);

        if (debugLogs)
        {
            string hitName = frontWallHit.transform != null ? frontWallHit.transform.name : "null";
            Debug.Log($"HandleClimbingState: wallFront={wallFront} spaceHeld={spaceHeld} climbing={climbing} lockedWallFace={lockedWallFace} frontHit={hitName} lookAngle={wallLookAngle}");
        }

        // if we have a locked face but the player is now facing a different collider, unlock it
        if (lockedWallFace && frontWallHit.collider != null && lastWallCollider != null && frontWallHit.collider != lastWallCollider)
        {
            if (debugLogs) Debug.Log($"Unlocking lockedWallFace because different collider detected: last={lastWallCollider.name} current={frontWallHit.collider.name}");
            lockedWallFace = false;
            lastWallClimbed = null;
            lastWallCollider = null;
        }

        // --- BLOCK SAME WALL FACE ---
        bool sameWall = false;
        if (lockedWallFace)
        {
            Collider frontCollider = frontWallHit.collider;
            bool sameCollider = lastWallCollider != null && frontCollider == lastWallCollider;
            bool normalMatch = Vector3.Angle(lastWallNormal, frontWallHit.normal) < faceAngleTolerance;
            sameWall = sameCollider && normalMatch;

            if (debugLogs) Debug.Log($"SameWallCheck: locked={lockedWallFace} lastCollider={(lastWallCollider!=null?lastWallCollider.name:"null")} frontCollider={(frontCollider!=null?frontCollider.name:"null")} sameCollider={sameCollider} normalMatch={normalMatch} angle={Vector3.Angle(lastWallNormal, frontWallHit.normal)}");
        }

        // try to start or continue climbing
        // allow continuing an ongoing climb even if the look angle drifts
        if (wallFront && spaceHeld && !sameWall && (climbing || wallLookAngle < maxWallLookAngle))
        {
            if (!climbing)
            {
                StartClimbing();
            }

            // countdown timer
            climbTimer -= Time.deltaTime;

            // stop after 0.5s
                if (climbTimer <= 0f)
                {
                    if (debugLogs) Debug.Log("Climb ended: timer expired. Locking face: " + (frontWallHit.collider!=null?frontWallHit.collider.name:"null") + " id=" + (frontWallHit.collider!=null?frontWallHit.collider.GetInstanceID().ToString():"null"));
                    StopClimbing();
                    lockedWallFace = true;  // block re-climb on this face
                    // ensure collider reference is stored as the blocked face
                    lastWallCollider = frontWallHit.collider;
                }
        }
        else
        {
            // player let go or lost wall → stop
            if (climbing)
            {
                if (debugLogs) Debug.Log("Climb stopped: input lost or wall lost. Locking face if possible.");
                // stop climbing and lock this face so the player can't immediately re-climb the same wall
                StopClimbing();
                lockedWallFace = true;
                if (frontWallHit.collider != null)
                {
                    lastWallCollider = frontWallHit.collider;
                    if (debugLogs) Debug.Log("Locked face collider: " + lastWallCollider.name + " id=" + lastWallCollider.GetInstanceID());
                }
            }
        }
    }

    private void StartClimbing()
    {
        climbing = true;
        pm.climbing = true;

        climbTimer = climbDuration;

        // track the wall face
        lastWallClimbed = frontWallHit.transform;
        lastWallCollider = frontWallHit.collider;
        lastWallNormal = frontWallHit.normal;
        if (debugLogs) Debug.Log("StartClimbing on: " + (lastWallClimbed != null ? lastWallClimbed.name : "null") + " normal=" + lastWallNormal);
    }

    private void StopClimbing()
    {
        climbing = false;
        pm.climbing = false;
        if (debugLogs) Debug.Log("StopClimbing");
    }

    private void PerformClimbingMovement()
    {
        pm.velocity = new Vector3(pm.velocity.x, climbSpeed, pm.velocity.z);
    }
}
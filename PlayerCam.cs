using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    public float sensX = 120f;
    public float sensY = 120f;

    public Transform orientation;

    float xRotation;
    float yRotation;

    public bool screenLock = true;

    void Start()
    {
        if (orientation == null)
        {
            if (transform.parent != null)
                orientation = transform.parent;
            else
                orientation = null;
        }

        Vector3 angles = transform.eulerAngles;
        xRotation = angles.x;
        yRotation = orientation != null ? orientation.eulerAngles.y : angles.y;

        SetCursorState(screenLock);

        if (sensX == 0f) sensX = 120f;
        if (sensY == 0f) sensY = 120f;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensX * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensY * Time.deltaTime;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if (Input.GetKeyDown(KeyCode.R))
        {
            screenLock = !screenLock;
            SetCursorState(screenLock);
        }
    }

    void LateUpdate()
    {
        if (orientation != null && orientation != transform)
        {
            orientation.rotation = Quaternion.Euler(0f, yRotation, 0f);
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
    }

    void SetCursorState(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

}

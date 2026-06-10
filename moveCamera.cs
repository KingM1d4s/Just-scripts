using UnityEngine;

public class moveCamera : MonoBehaviour
{
    public Transform camPos;

    // Update is called once per frame
    void Update()
    {
        transform.position = camPos.position;
        transform.rotation = camPos.rotation;
    }
}

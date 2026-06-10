using Unity.VisualScripting;
using UnityEngine;

public class PressEIndicator : MonoBehaviour
{
    public GameObject Player;
    public GameObject PressEUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HideObject();
    }
    void HideObject()
        {
            PressEUI.SetActive(false);
        }
    void ShowObject()
    {
        PressEUI.SetActive(true);
    }
    
    void OnTriggerEnter(Collider Player)
    {
        ShowObject();
    }
    void OnTriggerExit(Collider Player)
    {
        HideObject();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}

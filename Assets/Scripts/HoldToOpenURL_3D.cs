using UnityEngine;
using UnityEngine.EventSystems;

public class HoldToOpenURL_3D : MonoBehaviour
{
    public string url = "https://anatom-ar.vercel.app/"; 
    public float holdTime = 5f; 

    private float holdTimer = 0f;
    private bool isHolding = false;

    void Update()
    {
        if (isHolding)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdTime)
            {
                isHolding = false;
                Application.OpenURL(url);
            }
        }

        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    isHolding = true;
                    holdTimer = 0f;
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isHolding = false;
            holdTimer = 0f;
        }
    }
}

using UnityEngine;

public class TargetShooter : MonoBehaviour
{
    public Camera cam;
    public float pushForce = 500f;

    void Update()
    {
        // Check for left mouse click
        if (Input.GetMouseButtonDown(0))
        {
            // Create a ray from the camera through the mouse position
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // If the ray hits a physics object
            if (Physics.Raycast(ray, out hit))
            {
                // Check if the object has a Rigidbody component
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                
                if (rb != null)
                {
                    // Push the object away from the camera click point
                    Vector3 direction = hit.point - cam.transform.position;
                    rb.AddForceAtPosition(direction.normalized * pushForce, hit.point);
                }
            }
        }
    }
}
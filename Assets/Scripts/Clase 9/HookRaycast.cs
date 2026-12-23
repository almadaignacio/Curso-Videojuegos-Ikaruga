using UnityEngine;

public class HookRaycast : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            // 1. Si el objeto tiene físicas, lo empujamos hacia adelante
            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-ray.direction * 10);
            }
        }
    }
}

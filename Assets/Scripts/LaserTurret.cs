using UnityEngine;

public class LaserTurret : MonoBehaviour
{
    public float range = 20f;
    public LayerMask targetLayer;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range, targetLayer))
        {
            Debug.DrawLine(transform.position, hit.point, Color.red);

            if (hit.collider.CompareTag("Destructible"))
            {
                Destroy(hit.collider.gameObject);
            }
        }
        else
        {
            Debug.DrawRay(transform.position, transform.forward * range, Color.green);
        }
    }
}
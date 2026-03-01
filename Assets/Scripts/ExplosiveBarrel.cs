using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    public float explosionForce = 700f;
    public float explosionRadius = 5f;
    public float minImpactForce = 5f;

    private bool hasExploded = false;

    void OnCollisionEnter(Collision collision)
    {
        if (hasExploded) return;

        if (collision.relativeVelocity.magnitude > minImpactForce)
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;

        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider obj in nearbyObjects)
        {
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }

        Destroy(gameObject);
    }
}
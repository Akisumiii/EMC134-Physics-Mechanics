using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BouncingBall : MonoBehaviour
{
    public float initialForce = 500f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(new Vector3(1, 0.5f, 1) * initialForce);
    }
}
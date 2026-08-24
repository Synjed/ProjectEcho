using UnityEngine;

public class ThrowableItem : MonoBehaviour
{
    [Header("Sound")]
    public float minimumImpactVelocity = 1.5f;

    [Header("Throw settings")]
    public float throwForce = 10f;
    public float upwardForce = 2f;

    private Rigidbody rb;

    private bool isHeld;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp(Transform holdPoint)
    {
        isHeld = true;

        rb.isKinematic = true;
        rb.useGravity = false;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Throw(Vector3 direction)
    {
        isHeld = false;

        transform.SetParent(null);

        rb.isKinematic = false;
        rb.useGravity = true;

        Vector3 force = direction.normalized * throwForce + Vector3.up * upwardForce;

        rb.AddForce(force, ForceMode.Impulse);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude < minimumImpactVelocity)
        {
            return;
        }

        SoundWaveEmitter emitter = GetComponent<SoundWaveEmitter>();

        if (emitter == null)
            return;

        ContactPoint contact = collision.GetContact(0);

        emitter.EmitWave(contact.point);
    }
}

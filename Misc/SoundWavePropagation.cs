using UnityEngine;

public class SoundWavePropagation : MonoBehaviour
{
    private Vector3 direction;

    private float speed;
    private float energy;
    private float reflectionLoss;
    private float maxDistance;
    private float distanceTravelled;

    private SoundType soundType;

    private bool hasReflected;

    public void Initialise(
        Vector3 propagationDirection,
        float propagationSpeed,
        float startingEnergy,
        float loss,
        float maximumDistance,
        SoundType type
        )
    {
        direction = propagationDirection.normalized;
        speed = propagationSpeed;
        reflectionLoss = loss;
        maxDistance = maximumDistance;
        soundType = type;
        distanceTravelled = 0f;
        hasReflected = false;
    }

    void Update()
    {
        float movement = speed * Time.deltaTime;
        CheckForSurface(movement);

        if (!hasReflected)
        {
            transform.position += direction * movement;
            distanceTravelled += movement;
        }
        if (distanceTravelled >= maxDistance)
        {
            Destroy(gameObject);
        }
    }
    private void CheckForSurface(float distance)
    {
        RaycastHit hit;
        if (Physics.Raycast(
            transform.position,
            direction,
            out hit,
            distance))
        {
            hasReflected = true;
            Reflect(hit);
        }
    }

    private void Reflect(RaycastHit hit)
    {
        Vector3 reflectedDirection = Vector3.Reflect(direction,  hit.normal);
        float reflectedEnergy = energy * (1f - reflectionLoss);
        if (reflectedEnergy <= 0.05f)
        {
            Destroy(gameObject);
            return;
        }
        transform.position = hit.point + hit.normal * 0.05f;
        direction = reflectedDirection.normalized;
        energy = reflectedEnergy;
        hasReflected = false;
    }
}
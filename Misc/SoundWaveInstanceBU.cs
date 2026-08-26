using UnityEngine;

public class SoundWaveInstanceBU : MonoBehaviour
{
    private SoundType soundType;

    private float soundStrength;
    private float speed;
    private float maxRadius;
    private float reflectionLoss;
    private float radius;

    private Vector3 direction;

    private bool isReflection;
    private bool hasReflected;

    public void Initialise(
        SoundType type,
        float strength,
        float waveSpeed,
        float maximumRadius,
        float loss
        )
    {
        soundType = type;
        soundStrength = strength;
        speed = waveSpeed;
        maxRadius = maximumRadius;
        reflectionLoss = loss;
        direction = Vector3.zero;
        isReflection = false;
        hasReflected = false;
    }

    public void InitialiseReflection(
        SoundType type,
        float strength,
        float waveSpeed,
        float maximumRadius,
        float loss,
        Vector3 reflectionDirection
        )
    {  soundType = type; 
        soundStrength = strength; 
        speed = waveSpeed; 
        maxRadius = maximumRadius; 
        reflectionLoss = loss; 
        direction = reflectionDirection.normalized; 
        isReflection = true; 
        hasReflected = false;  
    }
    void Update()
    {
        radius += speed * Time.deltaTime;

        if (isReflection)
        {
            transform.position += direction * speed * Time.deltaTime;
            CheckForReflection();
        }

        WaveManager.RegisterWave(
            transform.position,
            radius,
            soundStrength
            );

        if (radius >= maxRadius )
        {
            Destroy(gameObject);
        }

    }

    private void CheckForReflection()
    {
        if (hasReflected)
            return;

        RaycastHit hit;

        if (Physics.Raycast(transform.position,
            direction,
            out hit,
            speed * Time.deltaTime
            )
            )
        { hasReflected = true;
        Vector3 reflectedDirection = Vector3.Reflect(direction,  hit.normal);
            float reflectedStrength = soundStrength * (1f - reflectionLoss);
        if (reflectedStrength > 0.05f)
            {
                GameObject reflectionObject = Instantiate(gameObject, hit.point + hit.normal * 0.05f, Quaternion.identity );
                SoundWaveInstance reflection = reflectionObject.GetComponent<SoundWaveInstance>();
                if (reflection != null)
                {
                    reflection.InitialiseReflection(
                         soundType,
                         reflectedStrength,
                         speed,
                         maxRadius,
                         reflectionLoss,
                         reflectedDirection
                         );
                }
            }
        }
    }
}
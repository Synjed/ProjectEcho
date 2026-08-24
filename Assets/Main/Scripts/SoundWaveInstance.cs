using UnityEngine;

public class SoundWaveInstance : MonoBehaviour
{
    public float speed = 15f;

    public float maxRadius = 25f;

    float radius;

    void Update()
    {
        radius +=
            speed
            * Time.deltaTime;

        WaveManager.RegisterWave(
            transform.position,
            radius
        );

        if (
            radius
            >= maxRadius
        )
        {
            Destroy(
                gameObject
            );
        }
    }
}
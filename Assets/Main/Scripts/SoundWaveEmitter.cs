using UnityEngine;

public class SoundWaveEmitter : MonoBehaviour
{
    [Header("Wave")]
    public GameObject wavePrefab;

    [Header("Sound Properties")]
    public SoundType soundType = SoundType.Environmental;

    public float soundStrength = 1f;
    public float waveSpeed = 15f;
    public float maxRadius = 25f;
    public float reflectionLoss = 0.25f;

    public void EmitWave(Vector3 position)
    {
        if (wavePrefab == null)
        {
            Debug.LogWarning("Wave prefab not assigned, dummy");

            return;
        }

        GameObject waveObject = Instantiate(
            wavePrefab,
            position,
            Quaternion.identity
            );
        SoundWaveInstance wave = waveObject.GetComponent<SoundWaveInstance>();

        if (wave!= null)
        {
            wave.Initialise(
                soundType,
                soundStrength,
                waveSpeed,
                maxRadius,
                reflectionLoss
                );
        }
    }

    public void EmitWave(Transform source)
    {
        EmitWave(
            source.position
        );
    }
}
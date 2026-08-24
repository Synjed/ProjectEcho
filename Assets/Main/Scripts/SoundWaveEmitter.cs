using UnityEngine;

public class SoundWaveEmitter : MonoBehaviour
{
    public GameObject wavePrefab;

    public void EmitWave(
        Vector3 position
    )
    {
        if (wavePrefab == null)
        {
            Debug.LogWarning(
                "Wave Prefab not assigned."
            );

            return;
        }

        Instantiate(
            wavePrefab,
            position,
            Quaternion.identity
        );
    }

    public void EmitWave(
        Transform source
    )
    {
        EmitWave(
            source.position
        );
    }
}
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public const int MaxWaves = 32;

    static Vector4[] positions =
        new Vector4[MaxWaves];

    static float[] radii =
        new float[MaxWaves];

    static float[] strengths =
        new float[MaxWaves];

    static int count;

    void LateUpdate()
    {
        Shader.SetGlobalInt(
            "_WaveCount",
            count
        );

        Shader.SetGlobalVectorArray(
            "_WavePositions",
            positions
        );

        Shader.SetGlobalFloatArray(
            "_WaveRadii",
            radii
        );

        count = 0;
    }

    public static void RegisterWave(
        Vector3 position,
        float radius,
        float strength
    )
    {
        if (
            count
            >= MaxWaves
        )
            return;

        positions[count] =
            position;

        radii[count] =
            radius;

        strengths[count] =
            strength;

        count++;
    }
}
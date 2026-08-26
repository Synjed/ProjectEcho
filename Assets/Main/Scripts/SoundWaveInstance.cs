using UnityEngine;

public class SoundWaveInstance : MonoBehaviour
{
    [Header("Sound Properties")]
    private SoundType soundType;

    private float soundStrength;
    private float speed;
    private float maxRadius;
    private float reflectionLoss;
    private float radius;

    [Header("Propagation")]
    public int propagationCount = 32;
    public float minimumEnergy = 0.05f;
    private WaveSector[] sectors;

    private bool propagationCreated;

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
        radius = 0f;
        propagationCreated = false;
    }

    void Update()
    {
        radius += speed * Time.deltaTime;

        WaveManager.RegisterWave(transform.position, radius, soundStrength);

        if (!propagationCreated)
        {
            CreateSectors();
            propagationCreated = true;
        }

        UpdateSectors();

        if (radius >= maxRadius)
        {
            Destroy(gameObject);
        }
    }
    private void CreateSectors()
    {
        sectors = new WaveSector[propagationCount];
        for (int i = 0; i < propagationCount; i++)
        {
            Vector3 direction = GetDirection(i, propagationCount);
            sectors[i] = new WaveSector(transform.position, direction, soundStrength);
        }
    }

    private void UpdateSectors()
    {
        if (sectors == null)
        {
            return;
        }

        float movement = speed * Time.deltaTime;

        for (int i = 0; i<sectors.Length; i++)
        {
            WaveSector sector = sectors[i];
            if (!sector.active)
            {
                continue;
            }

            MoveSector(sector, movement);
        }
    }

    private void MoveSector(WaveSector sector, float movement)
    {
        RaycastHit hit;

        if (Physics.Raycast(sector.position, sector.direction, out hit, movement))
        {
            ReflectSector(sector, hit);
            return;
        }

        sector.position += sector.direction * movement;

        sector.distanceTravelled += movement;

        if (sector.distanceTravelled >= maxRadius)
        {
            sector.active = false;
        }
    }

    private void ReflectSector(WaveSector sector, RaycastHit hit)
    {
        float newEnergy = sector.energy * (1f - reflectionLoss);

        if (newEnergy <= minimumEnergy)
        {
            sector.active = false;
            return;
        }

        Vector3 reflectedDirection = Vector3.Reflect(sector.direction, hit.normal);

        sector.position = hit.point + hit.normal * 0.05f;

        sector.direction = reflectedDirection.normalized;

        sector.energy = newEnergy;
    }

    private Vector3 GetDirection(int index, int total)
    {
        float goldenRatio = (1f + Mathf.Sqrt(5f)) / 2f;
        float angle = 2f * Mathf.PI * index / goldenRatio;
        float y = 1f - (index / (float)(total - 1)) * 2f;
        float radius = Mathf.Sqrt(1f - y * y);
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;
        return new Vector3(x, y, z);
    }

    
    //This is a test visualisation tool - It should draw arrows for the sectors in absence of visualisation.
    /// <summary>
    private void OnDrawGizmos()
    {
        if (sectors == null)
        {
            return;
        }

        foreach(WaveSector sector in sectors)
        {
            if (!sector.active)
            {
                continue;
            }

            Gizmos.DrawLine(sector.position, sector.position + sector.direction * 0.5f);
        }
    }
}
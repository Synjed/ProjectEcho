using UnityEngine;

[System.Serializable]
public class WaveSector
{
    public Vector3 position;
    public Vector3 direction;
    public float energy;
    public float distanceTravelled;
    public bool active;

    public WaveSector(Vector3 startPosition, Vector3 startDirection, float startingEnergy)
    {
        position = startPosition;
        direction = startDirection.normalized;
        energy = startingEnergy;
        distanceTravelled = 0f;
        active = true;
    }
    
}

using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waves;
    public WaveController WaveController;
    private int currentWave;
    void Start()
    {
        WaveController.ChangeWave(waves[0]);
            currentWave = 0;
    }

    void Update()
    {
        if (WaveController.IsCompleted())
        {
            currentWave ++;
            if (currentWave <= waves.Length)
            {
                WaveController.ChangeWave(waves[currentWave]);
            }
        }
    }
}
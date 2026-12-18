using System;
using UnityEngine;
using Chapter.Singleton;

public class Observer : MonoBehaviour
{
    private WaveManager manager;
    private Subject player;
    private void Start()
    {
        Subscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if(player != null)
        {
            player.waveBeaten += HandleWaveComplete;
        }
    }

    private void Unsubscribe()
    {
        if (player != null)
        {
            player.waveBeaten -= HandleWaveComplete;
        }
    }

    private void HandleWaveComplete()
    {
        manager.ManageWave();
    }
}

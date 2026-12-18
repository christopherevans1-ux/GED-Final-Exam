using System;
using UnityEngine;

public class Subject : MonoBehaviour
{
    public event Action waveBeaten;

    public void NotifyWaveComplete()
    {
        waveBeaten?.Invoke();
    }
}

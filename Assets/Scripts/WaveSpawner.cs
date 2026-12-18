using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType
{
    Cube,
    Triangle,
    Rhombus
}

public class WaveSpawner : EnemySpawner
{
    [SerializeField] private GameObject cubeEnemy;
    [SerializeField] private GameObject triangleEnemy;
    [SerializeField] private GameObject rhombusEnemy;

    //code used from GED Final Project
    public override Enemy SpawnEnemy(EnemyType type, Vector3 position)
    {
        GameObject prefab = type switch
        {
            EnemyType.Cube => cubeEnemy,
            EnemyType.Triangle => triangleEnemy,
            EnemyType.Rhombus => rhombusEnemy,
            _ => throw new System.ArgumentException($"Unknown type: {type}")
        };

        var instance = Instantiate(prefab, position, Quaternion.identity);
        return instance.GetComponent<Enemy>();
    }
}

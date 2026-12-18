using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemySpawner : MonoBehaviour
{
    public abstract Enemy SpawnEnemy(EnemyType type, Vector3 position);
}

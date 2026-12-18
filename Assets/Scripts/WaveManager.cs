using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
namespace Chapter.Singleton
{
    public class WaveManager : Singleton<WaveManager>
    {
        private int waveNumber = 1;
        public float dificulty = 1;
        public GameObject player;
        [SerializeField] private int initialWaveSpawnNum = 8;
        private int currentEnemyCount = 0;
        public EnemySpawner spawner;
        public float timer = 0;
        public bool waveCleared = false;
        public TMP_Text scoreText;
        public int oldScore = 0;
        // Start is called before the first frame update
        void Start()
        {
            scoreText.text = ("Score: 0");
        }

        // Update is called once per frame
        void Update()
        {
            if(waveCleared == false)
            {
                SpawnWave();
            }
            if(waveCleared == true)
            {
                currentEnemyCount = 0;
            }
            updateScore();
        }

        public void SpawnWave()
        {
            // this is unoptimal but it works
            timer += Time.deltaTime;
            if(timer >= 1 && currentEnemyCount != initialWaveSpawnNum)
            {
                int rando = Random.Range(1, 3);
                if (rando == 1)
                {
                    Enemy spawnWave = spawner.SpawnEnemy(EnemyType.Cube, spawner.transform.position);
                }
                if (rando == 2)
                {
                    Enemy spawnWave = spawner.SpawnEnemy(EnemyType.Triangle, spawner.transform.position);
                }
                if (rando == 3)
                {
                    Enemy spawnWave = spawner.SpawnEnemy(EnemyType.Rhombus, spawner.transform.position);
                }
                currentEnemyCount++;
                timer = 0;
            }  
        }

        public void ManageWave()
        {
            if(player.GetComponent<Movement>().enemiesKilled == initialWaveSpawnNum)
            {
                waveCleared = true;
                player.GetComponent<Movement>().enemiesKilled = 0;
                initialWaveSpawnNum += 2;
                dificulty += 1.15f;
                waveCleared = false;
            }
        }

        public void updateScore()
        {
            if(oldScore != player.GetComponent<Movement>().playerScore) // dirty flag
            {
                scoreText.text = ("Score: " + player.GetComponent<Movement>().playerScore);
            }
        }
    }

}
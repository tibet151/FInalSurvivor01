using System.Collections;
using UnityEngine;
using TMPro;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public GameObject enemyPrefab;  
        public int count;                
        public float spawnInterval = 1f; 
    }

    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;
    private void SpawnBoss()
    {
        Instantiate(bossPrefab, bossSpawnPoint.position, bossSpawnPoint.rotation);
    }

    public Wave[] waves;          
    public Transform[] spawnPoints; 
    private int currentWave = 0;
    private bool spawning = false;
    public TMP_Text waveTextUI;

    void Start()
    {
        UpdateWaveText();
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        spawning = true;
        Wave wave = waves[currentWave];

        for (int i = 0; i < wave.count; i++)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(wave.enemyPrefab, spawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(wave.spawnInterval);
        }

        spawning = false;
    }

    void Update()
    {
        
        if (!spawning && GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            NextWave();
        }
    }

    void NextWave()
    {
        if (currentWave < waves.Length - 1)
        {
            currentWave++;
            UpdateWaveText();
            StartCoroutine(SpawnWave());
        }
        else
        {
            Debug.Log("All waves completed!");
            SpawnBoss(); 
        }
    }

    void UpdateWaveText()
    {
        if (waveTextUI != null)
        {
            waveTextUI.text = $"Wave {currentWave + 1}";
        }
    }
}

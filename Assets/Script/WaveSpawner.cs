using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int[] enemiesPerWave = { 1, 2, 3, 4 };
    public float firstWaveDelay = 2f;
    public float delayBetweenWaves = 3f;
    public float spawnInterval = 0.7f;

    int currentWave = -1;
    int enemiesAlive;

    void Start()
    {
        StartCoroutine(StartWave(0, firstWaveDelay));
    }

    IEnumerator StartWave(int index, float delay)
    {
        yield return new WaitForSeconds(delay);

        currentWave = index;
        int count = enemiesPerWave[index];
        enemiesAlive = count;
        Debug.Log("Vague " + (index + 1) + " : " + count + " ennemi(s)");

        for (int i = 0; i < count; i++)
        {
            SpawnOne(i);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnOne(int i)
    {
        Transform point = spawnPoints[i % spawnPoints.Length];
        Vector3 pos = point.position + new Vector3(Random.Range(-0.8f, 0.8f), 0f, Random.Range(-0.8f, 0.8f));

        NavMeshHit hit;
        if (NavMesh.SamplePosition(pos, out hit, 2f, NavMesh.AllAreas))
        {
            pos = hit.position;
        }
        Instantiate(enemyPrefab, pos, point.rotation);
    }

    public void EnemyDied()
    {
        enemiesAlive--;
        Debug.Log("Ennemis restants dans la vague : " + enemiesAlive);
        if (enemiesAlive > 0) return;

        if (currentWave + 1 < enemiesPerWave.Length)
        {
            StartCoroutine(StartWave(currentWave + 1, delayBetweenWaves));
        }
        else if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AllWavesCleared();
        }
    }
}
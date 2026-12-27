using System;
using UnityEngine;

/// <summary>
/// A gate that creates enemies, a few at a time, until it has created totalEnemies.
/// It also counts how many of them were destroyed.
/// </summary>
public class EnemySpawnGate : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyPrefab;
    [Tooltip("Where the enemies appear (on the NavMesh)")]
    [SerializeField] private Transform spawnPoint;
    [Tooltip("Enemies of the whole game")]
    [SerializeField] private int totalEnemies = 10;
    [Tooltip("Max enemies alive at the same time")]
    [SerializeField] private int maxAlive = 3;
    [Tooltip("Seconds between two enemies")]
    [SerializeField] private float spawnInterval = 4f;

    private int spawned;
    private float nextSpawnTime;

    /// <summary>Called every time one of the enemies is destroyed.</summary>
    public event Action EnemyKilled;

    public int Killed { get; private set; }
    public int TotalEnemies => totalEnemies;

    private void Start()
    {
        nextSpawnTime = Time.time + spawnInterval;
    }

    private void Update()
    {
        int alive = spawned - Killed;
        if (spawned >= totalEnemies || alive >= maxAlive || Time.time < nextSpawnTime)
        {
            return;
        }

        EnemyHealth enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        enemy.Died += OnEnemyDied;
        spawned++;
        nextSpawnTime = Time.time + spawnInterval;
    }

    private void OnEnemyDied()
    {
        Killed++;
        EnemyKilled?.Invoke();
    }
}

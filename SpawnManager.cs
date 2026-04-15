using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// SpawnManager — Idle Mode target spawner.
///
/// In Idle mode, enemies/targets walk across the screen in a straight line so
/// the player's tanks can shoot them for currency. This script handles that.
/// In Tower Defense mode the GameManager disables this component and activates
/// wave-based spawning instead.
///
/// HOW TO SET UP IN THE SCENE (Beginner Guide):
///   1. Add this script to the same "GameManagers" GameObject as CurrencyManager.
///   2. Create a simple enemy prefab (sprite + Enemy.cs + Rigidbody2D Kinematic).
///      Tag it "Enemy" (Edit > Project Settings > Tags and Layers > Tags).
///   3. Assign up to N enemy prefabs to [enemyPrefabs] in the Inspector.
///   4. Create two empty GameObjects off-screen on the LEFT and RIGHT edges of
///      the camera view. Assign them to [spawnPoint] and [despawnPoint].
///   5. Adjust [spawnInterval] to control how often a new target appears.
/// </summary>
public class SpawnManager : MonoBehaviour
{
    // ─── Inspector Fields ─────────────────────────────────────────────────────

    [Header("Prefabs")]
    [Tooltip("Array of enemy prefabs. A random one is chosen each spawn.")]
    public GameObject[] enemyPrefabs;

    [Header("Spawn Points")]
    [Tooltip("Off-screen LEFT edge — enemies spawn here.")]
    public Transform spawnPoint;

    [Tooltip("Off-screen RIGHT edge — enemies despawn when they reach here.")]
    public Transform despawnPoint;

    [Header("Spawn Settings")]
    [Tooltip("Seconds between each enemy spawn.")]
    [Min(0.1f)]
    public float spawnInterval = 3f;

    [Tooltip("Vertical jitter so enemies don't all walk in a single line.")]
    public float verticalVariance = 1.5f;

    [Tooltip("Max simultaneous live enemies in Idle mode.")]
    public int maxActiveEnemies = 10;

    // ─── Runtime State ────────────────────────────────────────────────────────

    private readonly List<GameObject> _activeEnemies = new();
    private Coroutine _spawnRoutine;

    // ─── Unity Messages ───────────────────────────────────────────────────────

    private void OnEnable()
    {
        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }

    // ─── Spawn Loop ───────────────────────────────────────────────────────────

    /// <summary>
    /// Continuously spawns enemies at [spawnInterval] while this component is enabled.
    /// </summary>
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            CleanDeadEntries();

            if (_activeEnemies.Count < maxActiveEnemies)
            {
                SpawnEnemy();
            }
        }
    }

    /// <summary>
    /// Instantiates a random enemy prefab at the spawn point with a vertical offset.
    /// </summary>
    private void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("[SpawnManager] No enemy prefabs assigned!");
            return;
        }

        if (spawnPoint == null || despawnPoint == null)
        {
            Debug.LogWarning("[SpawnManager] spawnPoint or despawnPoint not assigned!");
            return;
        }

        // Pick a random prefab
        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[index];

        // Apply vertical variance
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.y += Random.Range(-verticalVariance, verticalVariance);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);

        // Tell the Enemy where its despawn point is
        Enemy enemyScript = enemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetDestination(despawnPoint.position);
        }

        _activeEnemies.Add(enemy);
    }

    // ─── Utility ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Removes null entries from the list (enemies that have been destroyed).
    /// </summary>
    private void CleanDeadEntries()
    {
        _activeEnemies.RemoveAll(e => e == null);
    }

    /// <summary>
    /// Destroys all currently active enemies. Called by GameManager when
    /// switching from Idle mode to Tower Defense mode.
    /// </summary>
    public void ClearAllEnemies()
    {
        foreach (GameObject enemy in _activeEnemies)
        {
            if (enemy != null) Destroy(enemy);
        }
        _activeEnemies.Clear();
    }

    // ─── Gizmos ───────────────────────────────────────────────────────────────

    private void OnDrawGizmos()
    {
        if (spawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(spawnPoint.position, 0.3f);
        }

        if (despawnPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(despawnPoint.position, 0.3f);
        }
    }
}

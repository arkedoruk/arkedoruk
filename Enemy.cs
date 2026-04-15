using UnityEngine;

/// <summary>
/// Enemy — attach this to every enemy prefab (both Idle targets and TD waves).
///
/// HOW TO SET UP IN THE SCENE (Beginner Guide):
///   1. Create a new GameObject (e.g. "BasicEnemy").
///   2. Add a SpriteRenderer and assign a pixel-art enemy sprite.
///   3. Add a Rigidbody2D (Body Type = Kinematic — we move it manually).
///   4. Add a CircleCollider2D sized to roughly match the sprite.
///   5. Drag-and-drop this script onto the GameObject and save as a Prefab.
///   6. Tag the prefab "Enemy" (required by TankBase.FindNearestTarget).
///   7. Adjust [maxHealth], [moveSpeed], and [currencyReward] in the Inspector.
///
/// The SpawnManager calls SetDestination() right after instantiation so the
/// enemy knows where to walk. In Tower Defense mode, a WaveManager would call
/// SetDestination() with waypoints instead.
/// </summary>
public class Enemy : MonoBehaviour
{
    // ─── Inspector Fields ─────────────────────────────────────────────────────

    [Header("Stats")]
    [Tooltip("Starting health points.")]
    public float maxHealth = 50f;

    [Tooltip("Movement speed in world units per second.")]
    public float moveSpeed = 2f;

    [Tooltip("Currency granted to the player when this enemy is destroyed.")]
    public float currencyReward = 10f;

    [Header("Visual Feedback")]
    [Tooltip("Optional particle effect prefab spawned on death.")]
    public GameObject deathParticlePrefab;

    // ─── Runtime State ────────────────────────────────────────────────────────

    private float _currentHealth;
    private Vector3 _destination;
    private bool _hasDestination = false;

    // ─── Unity Messages ───────────────────────────────────────────────────────

    private void Awake()
    {
        _currentHealth = maxHealth;
    }

    private void Update()
    {
        if (_hasDestination)
        {
            MoveTowardDestination();
        }
    }

    // ─── Movement ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Called by SpawnManager (or a WaveManager) immediately after instantiation.
    /// </summary>
    public void SetDestination(Vector3 destination)
    {
        _destination = destination;
        _hasDestination = true;
    }

    private void MoveTowardDestination()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            _destination,
            moveSpeed * Time.deltaTime
        );

        // Reached the despawn/base point
        if (Vector3.Distance(transform.position, _destination) < 0.1f)
        {
            OnReachedDestination();
        }
    }

    // ─── Damage & Death ───────────────────────────────────────────────────────

    /// <summary>
    /// Inflicts damage on this enemy. Called by Bullet on collision.
    /// </summary>
    public void TakeDamage(float amount)
    {
        if (amount <= 0) return;

        _currentHealth -= amount;
        Debug.Log($"[Enemy] {name} took {amount} damage. HP: {_currentHealth}/{maxHealth}");

        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        // Award currency
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.Earn(currencyReward);
        }

        // Spawn optional death particle
        if (deathParticlePrefab != null)
        {
            Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    /// <summary>
    /// Called when the enemy reaches the base/despawn point without being killed.
    /// Override or extend for Tower Defense mode to deal base damage.
    /// </summary>
    private void OnReachedDestination()
    {
        // In Idle mode: just disappear (target walked off-screen).
        // In Tower Defense mode: deal damage to the base here.
        // GameManager.Instance?.DealBaseDamage(1);  // example extension point
        Destroy(gameObject);
    }

    // ─── Properties ───────────────────────────────────────────────────────────

    /// <summary>Current health as a 0–1 fraction (useful for health bars).</summary>
    public float HealthFraction => _currentHealth / maxHealth;
}

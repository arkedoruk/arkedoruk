using System.Collections;
using UnityEngine;

/// <summary>
/// TankBase — attach this to every tank prefab.
///
/// HOW TO SET UP IN THE SCENE (Beginner Guide):
///   1. Create a new GameObject (e.g. "BasicTank") and add a SpriteRenderer.
///   2. Assign a pixel-art tank sprite to the SpriteRenderer.
///   3. Drag-and-drop this script onto the GameObject.
///   4. Create a simple "Bullet" prefab (small circle sprite + Bullet.cs).
///   5. Assign the bullet prefab to the [bulletPrefab] field in the Inspector.
///   6. Create an empty child GameObject called "FirePoint" and position it at
///      the barrel tip; assign it to [firePoint] in the Inspector.
/// </summary>
public class TankBase : MonoBehaviour
{
    // ─── Stats (editable in the Inspector or via upgrade calls) ───────────────

    [Header("Combat Stats")]
    [Tooltip("Damage dealt per bullet.")]
    public float damage = 10f;

    [Tooltip("Bullets fired per second.")]
    public float fireRate = 1f;

    [Tooltip("How far the tank can detect targets (world units).")]
    public float range = 8f;

    // ─── References ───────────────────────────────────────────────────────────

    [Header("References")]
    [Tooltip("The bullet prefab that will be instantiated on each shot.")]
    public GameObject bulletPrefab;

    [Tooltip("Empty child Transform at the barrel tip.")]
    public Transform firePoint;

    // ─── Runtime state ────────────────────────────────────────────────────────

    private float _fireCooldown = 0f;   // counts DOWN to 0 before next shot
    private Transform _currentTarget;   // nearest enemy in range

    // ─── Unity Messages ───────────────────────────────────────────────────────

    private void Update()
    {
        _fireCooldown -= Time.deltaTime;

        _currentTarget = FindNearestTarget();

        if (_currentTarget != null)
        {
            AimAt(_currentTarget);

            if (_fireCooldown <= 0f)
            {
                Shoot(_currentTarget);
                _fireCooldown = 1f / fireRate;  // reset cooldown based on fire rate
            }
        }
    }

    // ─── Core Methods ─────────────────────────────────────────────────────────

    /// <summary>
    /// Finds the nearest GameObject tagged "Enemy" within [range].
    /// </summary>
    private Transform FindNearestTarget()
    {
        // FindGameObjectsWithTag is fine for small enemy counts; consider an
        // EnemyRegistry (simple List<Enemy>) for larger scenes.
        GameObject[] candidates = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float closestDistance = range;

        foreach (GameObject candidate in candidates)
        {
            float dist = Vector2.Distance(transform.position, candidate.transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                nearest = candidate.transform;
            }
        }

        return nearest;
    }

    /// <summary>
    /// Rotates the tank sprite to face the target.
    /// </summary>
    private void AimAt(Transform target)
    {
        Vector2 direction = (target.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    /// <summary>
    /// Spawns a bullet from firePoint toward the target.
    /// </summary>
    private void Shoot(Transform target)
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bullet = bulletGO.GetComponent<Bullet>();

        if (bullet != null)
        {
            bullet.Init(damage, target);
        }
    }

    // ─── Upgrade API (called by CurrencyManager / UI buttons) ─────────────────

    /// <summary>Increases damage by a flat amount.</summary>
    public void UpgradeDamage(float amount)
    {
        damage += amount;
        Debug.Log($"{name}: damage upgraded to {damage}");
    }

    /// <summary>Increases fire rate by a flat amount (bullets / sec).</summary>
    public void UpgradeFireRate(float amount)
    {
        fireRate += amount;
        Debug.Log($"{name}: fire rate upgraded to {fireRate}");
    }

    /// <summary>Increases detection range by a flat amount (world units).</summary>
    public void UpgradeRange(float amount)
    {
        range += amount;
        Debug.Log($"{name}: range upgraded to {range}");
    }

    // ─── Gizmos (scene view helpers) ──────────────────────────────────────────

    private void OnDrawGizmosSelected()
    {
        // Draw a yellow circle showing detection range in the Scene view.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}

using UnityEngine;

/// <summary>
/// GameManager — controls the top-level game state and handles the switch
/// between Idle (Production) mode and Tower Defense mode.
///
/// HOW TO SET UP IN THE SCENE (Beginner Guide):
///   1. Add this script to the "GameManagers" GameObject alongside CurrencyManager.
///   2. Assign the [spawnManager] reference in the Inspector.
///   3. Assign [idleCameraPos] and [tdCameraPos] as child empty GameObjects to
///      drive camera transitions (optional — leave null to skip camera move).
///   4. Wire up your UI "Switch to Defense" and "Switch to Idle" buttons to call
///      GameManager.Instance.EnterTowerDefenseMode() / EnterIdleMode().
///
/// GAME MODES:
///   Idle  — SpawnManager runs, tanks auto-shoot targets, currency is earned.
///   Tower Defense — SpawnManager pauses, enemies follow a set path to the base.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────────────────

    public static GameManager Instance { get; private set; }

    // ─── Game Mode Enum ───────────────────────────────────────────────────────

    public enum GameMode { Idle, TowerDefense }

    // ─── Inspector Fields ─────────────────────────────────────────────────────

    [Header("Manager References")]
    [Tooltip("The SpawnManager component — disabled during Tower Defense mode.")]
    public SpawnManager spawnManager;

    [Header("Base Health (Tower Defense)")]
    [Tooltip("Starting base HP. Enemies reduce this when they reach the base.")]
    public int baseMaxHealth = 20;

    [Header("Camera Positions (optional)")]
    [Tooltip("Camera snaps to this position in Idle mode.")]
    public Transform idleCameraPos;

    [Tooltip("Camera snaps to this position in Tower Defense mode.")]
    public Transform tdCameraPos;

    // ─── Runtime State ────────────────────────────────────────────────────────

    public GameMode CurrentMode { get; private set; } = GameMode.Idle;

    private int _baseCurrentHealth;

    // ─── Unity Messages ───────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _baseCurrentHealth = baseMaxHealth;
    }

    private void Start()
    {
        // Begin in Idle mode by default
        EnterIdleMode();
    }

    // ─── Mode Transitions ─────────────────────────────────────────────────────

    /// <summary>
    /// Switches the game to Idle (Production) mode.
    /// Enables automatic target spawning and currency generation.
    /// </summary>
    public void EnterIdleMode()
    {
        if (CurrentMode == GameMode.Idle) return;

        CurrentMode = GameMode.Idle;
        Debug.Log("[GameManager] Entering IDLE mode.");

        if (spawnManager != null) spawnManager.enabled = true;

        MoveCameraTo(idleCameraPos);
    }

    /// <summary>
    /// Switches the game to Tower Defense mode.
    /// Clears idle enemies and disables idle spawning.
    /// </summary>
    public void EnterTowerDefenseMode()
    {
        if (CurrentMode == GameMode.TowerDefense) return;

        CurrentMode = GameMode.TowerDefense;
        Debug.Log("[GameManager] Entering TOWER DEFENSE mode.");

        // Stop idle spawning and clear leftover idle enemies
        if (spawnManager != null)
        {
            spawnManager.ClearAllEnemies();
            spawnManager.enabled = false;
        }

        MoveCameraTo(tdCameraPos);

        // TODO: Activate WaveManager here for full Tower Defense wave logic
    }

    // ─── Base Damage (Tower Defense) ──────────────────────────────────────────

    /// <summary>
    /// Called by Enemy.OnReachedDestination() in Tower Defense mode.
    /// </summary>
    public void DealBaseDamage(int amount)
    {
        if (CurrentMode != GameMode.TowerDefense) return;

        _baseCurrentHealth -= amount;
        Debug.Log($"[GameManager] Base took {amount} damage! HP: {_baseCurrentHealth}/{baseMaxHealth}");

        if (_baseCurrentHealth <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("[GameManager] GAME OVER — Base destroyed!");
        // TODO: show Game Over UI, pause time, etc.
        Time.timeScale = 0f;
    }

    // ─── Properties ───────────────────────────────────────────────────────────

    /// <summary>Base health as a 0–1 fraction (for a health bar UI).</summary>
    public float BaseHealthFraction => (float)_baseCurrentHealth / baseMaxHealth;

    // ─── Utilities ────────────────────────────────────────────────────────────

    private void MoveCameraTo(Transform targetPos)
    {
        if (targetPos == null) return;

        Camera.main.transform.position = new Vector3(
            targetPos.position.x,
            targetPos.position.y,
            Camera.main.transform.position.z  // keep Z for 2D orthographic
        );
    }
}

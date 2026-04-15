using System;
using UnityEngine;

/// <summary>
/// CurrencyManager — Singleton that tracks the player's currency and
/// provides methods for spending / earning money and purchasing upgrades.
///
/// HOW TO SET UP IN THE SCENE (Beginner Guide):
///   1. Create an empty GameObject called "GameManagers".
///   2. Drag-and-drop this script onto it.
///   3. Set [startingCurrency] in the Inspector to whatever starting value you want.
///   4. Reference CurrencyManager.Instance from any other script — no drag-and-drop
///      needed because it's a Singleton.
///
/// UPGRADE TIERS (ScriptableObject pattern — optional advanced step):
///   You can replace the hardcoded upgrade costs with a UpgradeConfig
///   ScriptableObject for easier game design iteration. For now, costs are
///   defined directly here to keep things simple.
/// </summary>
public class CurrencyManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────────────────

    public static CurrencyManager Instance { get; private set; }

    // ─── Inspector Fields ─────────────────────────────────────────────────────

    [Header("Starting Currency")]
    [Tooltip("How much currency the player begins with.")]
    public float startingCurrency = 100f;

    [Header("Upgrade Costs")]
    public float damageUpgradeCost   = 50f;
    public float fireRateUpgradeCost = 75f;
    public float rangeUpgradeCost    = 40f;
    public float newTankUnlockCost   = 200f;

    [Header("Upgrade Values (flat amount added per purchase)")]
    public float damageUpgradeAmount   = 5f;
    public float fireRateUpgradeAmount = 0.5f;
    public float rangeUpgradeAmount    = 1f;

    // ─── Runtime State ────────────────────────────────────────────────────────

    private float _currency;

    /// <summary>Read-only access to the current balance.</summary>
    public float Currency => _currency;

    /// <summary>Fires whenever currency changes. Subscribe from UI scripts.</summary>
    public event Action<float> OnCurrencyChanged;

    // ─── Unity Messages ───────────────────────────────────────────────────────

    private void Awake()
    {
        // Classic Singleton pattern: destroy duplicate instances across scenes.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // persist across scene loads

        _currency = startingCurrency;
    }

    // ─── Currency API ─────────────────────────────────────────────────────────

    /// <summary>
    /// Adds currency (e.g. called by Enemy on death, or by the idle factory tick).
    /// </summary>
    public void Earn(float amount)
    {
        if (amount <= 0) return;
        _currency += amount;
        OnCurrencyChanged?.Invoke(_currency);
        Debug.Log($"[CurrencyManager] +{amount} earned. Total: {_currency}");
    }

    /// <summary>
    /// Attempts to spend currency. Returns true if the transaction succeeded.
    /// </summary>
    public bool TrySpend(float amount)
    {
        if (amount <= 0) return false;

        if (_currency < amount)
        {
            Debug.Log($"[CurrencyManager] Not enough funds. Need {amount}, have {_currency}.");
            return false;
        }

        _currency -= amount;
        OnCurrencyChanged?.Invoke(_currency);
        Debug.Log($"[CurrencyManager] -{amount} spent. Total: {_currency}");
        return true;
    }

    // ─── Upgrade Purchases ────────────────────────────────────────────────────

    /// <summary>
    /// Upgrades the damage of the given tank if the player can afford it.
    /// Call this from a UI button's OnClick event.
    /// </summary>
    public void PurchaseDamageUpgrade(TankBase tank)
    {
        if (tank == null) return;

        if (TrySpend(damageUpgradeCost))
        {
            tank.UpgradeDamage(damageUpgradeAmount);
        }
    }

    /// <summary>
    /// Upgrades the fire rate of the given tank if the player can afford it.
    /// </summary>
    public void PurchaseFireRateUpgrade(TankBase tank)
    {
        if (tank == null) return;

        if (TrySpend(fireRateUpgradeCost))
        {
            tank.UpgradeFireRate(fireRateUpgradeAmount);
        }
    }

    /// <summary>
    /// Upgrades the detection range of the given tank if the player can afford it.
    /// </summary>
    public void PurchaseRangeUpgrade(TankBase tank)
    {
        if (tank == null) return;

        if (TrySpend(rangeUpgradeCost))
        {
            tank.UpgradeRange(rangeUpgradeAmount);
        }
    }

    /// <summary>
    /// Placeholder for unlocking a new tank model. The SpawnManager or a
    /// TankFactory script should respond to this event.
    /// </summary>
    public bool PurchaseNewTankUnlock()
    {
        if (TrySpend(newTankUnlockCost))
        {
            Debug.Log("[CurrencyManager] New tank model unlocked!");
            // TODO: trigger TankFactory to enable the next tier prefab
            return true;
        }
        return false;
    }
}

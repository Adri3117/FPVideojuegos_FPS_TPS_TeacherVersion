using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The bullets of the player, counted separately for each weapon type, with a max for each one.
/// The count is kept here (not in the weapon model), so dropping a weapon and picking it up again
/// does not refill it.
/// </summary>
public class PlayerAmmo : MonoBehaviour
{
    private readonly Dictionary<WeaponSO, int> bullets = new Dictionary<WeaponSO, int>();

    /// <summary>Called when the bullets of any weapon change.</summary>
    public event Action AmmoChanged;

    /// <summary>A weapon that was never used has its max ammo.</summary>
    public int GetAmmo(WeaponSO weapon)
    {
        return bullets.TryGetValue(weapon, out int amount) ? amount : weapon.MaxAmmo;
    }

    /// <summary>Takes one bullet. Returns false if there are none.</summary>
    public bool TryUse(WeaponSO weapon)
    {
        int amount = GetAmmo(weapon);
        if (amount <= 0)
        {
            return false;
        }

        SetAmmo(weapon, amount - 1);
        return true;
    }

    /// <summary>Adds bullets up to the max. Returns false if the weapon is already full.</summary>
    public bool TryAdd(WeaponSO weapon, int extra)
    {
        int amount = GetAmmo(weapon);
        if (amount >= weapon.MaxAmmo)
        {
            return false;
        }

        SetAmmo(weapon, Mathf.Min(amount + extra, weapon.MaxAmmo));
        return true;
    }

    private void SetAmmo(WeaponSO weapon, int amount)
    {
        bullets[weapon] = amount;
        AmmoChanged?.Invoke();
    }
}

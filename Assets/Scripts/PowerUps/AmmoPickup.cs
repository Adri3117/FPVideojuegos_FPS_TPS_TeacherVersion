using UnityEngine;

/// <summary>
/// Gives bullets for the weapon the player has in the hand.
/// </summary>
public class AmmoPickup : PowerUpPickup
{
    protected override bool TryApply(GameObject player)
    {
        WeaponSO weapon = player.GetComponent<WeaponInventory>().CurrentWeapon;
        return weapon != null && player.GetComponent<PlayerAmmo>().TryAdd(weapon, weapon.AmmoPerPickup);
    }
}

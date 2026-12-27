using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows "bullets / max" of the weapon in the hand.
/// </summary>
[RequireComponent(typeof(Text))]
public class AmmoDisplay : MonoBehaviour
{
    [SerializeField] private WeaponInventory inventory;
    [SerializeField] private PlayerAmmo ammo;

    private void OnEnable()
    {
        inventory.InventoryChanged += Refresh;
        ammo.AmmoChanged += Refresh;
    }

    private void OnDisable()
    {
        inventory.InventoryChanged -= Refresh;
        ammo.AmmoChanged -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        WeaponSO weapon = inventory.CurrentWeapon;
        GetComponent<Text>().text = weapon != null ? "AMMO " + ammo.GetAmmo(weapon) + " / " + weapon.MaxAmmo : "";
    }
}

using UnityEngine;

/// <summary>
/// Gives lives back to the player, up to the starting lives.
/// </summary>
public class HealthPickup : PowerUpPickup
{
    [SerializeField] private int lives = 1;

    protected override bool TryApply(GameObject player)
    {
        return player.GetComponent<PlayerHealth>().TryHeal(lives);
    }
}

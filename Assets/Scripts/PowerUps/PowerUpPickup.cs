using System.Collections;
using UnityEngine;

/// <summary>
/// Base class of the power-ups. When the player walks into the trigger, the child class applies its effect.
/// If the effect was useful, the power-up hides and appears again after some seconds
/// (so the player can never run out of bullets for good).
/// </summary>
[RequireComponent(typeof(Collider))]
public abstract class PowerUpPickup : MonoBehaviour
{
    [Tooltip("Visible part, hidden while the power-up is not available")]
    [SerializeField] private GameObject model;
    [Tooltip("Seconds until the power-up appears again")]
    [SerializeField] private float respawnTime = 15f;

    /// <summary>Returns false if the player does not need it: then it stays in the level.</summary>
    protected abstract bool TryApply(GameObject player);

    private void OnTriggerEnter(Collider other)
    {
        // Only the player has PlayerHealth.
        if (other.TryGetComponent(out PlayerHealth _) && TryApply(other.gameObject))
        {
            StartCoroutine(Respawn());
        }
    }

    private IEnumerator Respawn()
    {
        SetAvailable(false);
        yield return new WaitForSeconds(respawnTime);
        SetAvailable(true);
    }

    private void SetAvailable(bool available)
    {
        model.SetActive(available);
        GetComponent<Collider>().enabled = available;
    }
}

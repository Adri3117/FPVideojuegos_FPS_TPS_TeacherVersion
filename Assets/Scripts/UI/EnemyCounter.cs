using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the destroyed enemies and, when all of them are destroyed, wins the game.
/// </summary>
[RequireComponent(typeof(Text))]
public class EnemyCounter : MonoBehaviour
{
    [SerializeField] private EnemySpawnGate gate;
    [SerializeField] private PlayerHealth playerHealth;
    [Tooltip("The You Win panel")]
    [SerializeField] private GameOverScreen winScreen;

    private void OnEnable()
    {
        gate.EnemyKilled += OnEnemyKilled;
    }

    private void OnDisable()
    {
        gate.EnemyKilled -= OnEnemyKilled;
    }

    private void Start()
    {
        Refresh();
    }

    private void OnEnemyKilled()
    {
        Refresh();

        if (gate.Killed >= gate.TotalEnemies)
        {
            playerHealth.EndGame(winScreen);
        }
    }

    private void Refresh()
    {
        GetComponent<Text>().text = "ENEMIES " + gate.Killed + " / " + gate.TotalEnemies;
    }
}

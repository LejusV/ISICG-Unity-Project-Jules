
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyController enemy;
    [SerializeField] public PlayerController Player;

    private void Start()
    {
        enemy.Target = Player;
    }

    private void Update()
    {
        if (enemy == null || Player == null)
            return;

        if (enemy.CurrentTrain == null)
            return;

        if (enemy.IsJumping)
            return;

        EvaluateTarget();
    }

    private void EvaluateTarget()
    {
        TrainController playerTrain = Player.CurrentTrain;

        if (playerTrain == null)
            return;

        enemy.Target = Player;

        // Player is on the same train
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        enemy.Target = Player;
    }
}

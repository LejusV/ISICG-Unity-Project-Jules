using UnityEngine;

public class TrainGap : MonoBehaviour
{
    [SerializeField] private TrainController leftTrain;
    [SerializeField] private TrainController rightTrain;

    protected void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out EnemyController enemy) && !enemy.IsJumping)
        {
            enemy.JumpToTrain(leftTrain.Equals(enemy.CurrentTrain) ? rightTrain : leftTrain);
        }
    }
}

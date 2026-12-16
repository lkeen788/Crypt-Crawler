using UnityEngine;

public interface IEnemyMovable
{
    Rigidbody RB { get; set; }
    
    void MoveEnemy(Vector3 velocity);
}

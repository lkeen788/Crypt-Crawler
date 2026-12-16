using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Chase-Direct Chase", menuName = "Enemy Logic/Chase Logic/Direct Chase")]
public class EnemyChaseDirectToPlayer : EnemyChaseSOBase
{
    [SerializeField] private float _movementSpeed = 1.75f;
    [SerializeField] private float lookRotationDamping = 2;    public override void DoAnimationTriggerEventLogic(Enemy.AnimationTriggerType triggerType)
    {
        base.DoAnimationTriggerEventLogic(triggerType);
    }
    public override void DoEnterLogic()
    {
        base.DoEnterLogic();
    }
    public override void DoExitLogic()
    {
        base.DoExitLogic();
    }
    public override void DoFrameUpdateLogic()
    {
        base.DoFrameUpdateLogic();

        Vector3 moveDirection = (playerTransform.position - enemy.transform.position).normalized;

        Vector3 lookPosition = enemy.transform.position - playerTransform.position;
        lookPosition.y = 0;
        quaternion lookRotation = Quaternion.LookRotation(lookPosition);

        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRotation, lookRotationDamping * Time.deltaTime);

        enemy.MoveEnemy(moveDirection * _movementSpeed);
    }
    public override void DoPhysiscsLogic()
    {
        base.DoPhysiscsLogic();
    }
    public override void ResetValues()
    {
        base.ResetValues();
    }
    public override void Initialize(GameObject gameObject, Enemy enemy)
    {
        base.Initialize(gameObject, enemy);
    }
}


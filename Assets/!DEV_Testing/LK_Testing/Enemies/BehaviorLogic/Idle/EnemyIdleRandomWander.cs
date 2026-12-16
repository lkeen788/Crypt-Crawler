using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Idle-Random Wander", menuName = "Enemy Logic/Idle Logic/Random Wander")]
public class EnemyIdleRandomWander : EnemyIdleSOBase
{
    [SerializeField] private float RandomMovementRange = 5f;
    [SerializeField] private float RandomMovementSpeed = 1f;

    private Vector3 _targetPos;
    private Vector3 _direction;

    private float lookRotationDamping = 2;

    public override void DoEnterLogic()
    {
        base.DoEnterLogic();

        _targetPos = GetRandomPointInCircle();

    }    
    public override void DoExitLogic()
    {
        base.DoExitLogic();
    }
    public override void DoFrameUpdateLogic()
    {
        base.DoFrameUpdateLogic();

        _direction = (_targetPos - enemy.transform.position).normalized;

        Vector3 lookPosition = enemy.transform.position - _targetPos;
        lookPosition.y = 0;
        quaternion lookRotation = Quaternion.LookRotation(lookPosition);

        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRotation, lookRotationDamping * Time.deltaTime);

        enemy.MoveEnemy(_direction * RandomMovementSpeed);

        if((enemy.transform.position - _targetPos).sqrMagnitude < 0.01f)
        {
            _targetPos = GetRandomPointInCircle();
        }
    }
    public override void DoPhysiscsLogic()
    {
        base.DoPhysiscsLogic();
    }
    public override void DoAnimationTriggerEventLogic(Enemy.AnimationTriggerType triggerType)
    {
        base.DoAnimationTriggerEventLogic(triggerType);
    }
    public override void ResetValues()
    {
        base.ResetValues();
    }

    public override void Initialize(GameObject gameObject, Enemy enemy)
    {
        base.Initialize(gameObject, enemy);
    }

    private Vector3 GetRandomPointInCircle()
    {
        //I want to keep the enemy's y position as to not have it fly through the air. 
        // I may want to change this for a flying  or hovering enemy thoough later

        Vector3 enemyPos = enemy.transform.position;
        Vector3 unitSphere = UnityEngine.Random.insideUnitSphere * RandomMovementRange;

        Vector3 targetPos = new Vector3(enemyPos.x + unitSphere.x, enemyPos.y, enemyPos.z + unitSphere.z);

        return targetPos;
    }
}

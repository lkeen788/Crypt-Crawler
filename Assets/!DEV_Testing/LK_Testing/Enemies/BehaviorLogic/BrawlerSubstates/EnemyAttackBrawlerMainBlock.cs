using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy-Attack Brawler Main Block", menuName = "Enemy Logic/Attack Logic/Brawler/Main Block")]
public class EnemyAttackBrawlerMainBlock : EnemyAttackSOBase
{
    private float _timer;
    private float _exitTimer;
    
    [SerializeField] private float _timeBetweenAttacks = 2f;
    [SerializeField] private float _timeTillExit = 3f;
    [SerializeField] private float _distanceToCountExit = 3f;
    [SerializeField] private float lookRotationDamping = 2;
    
    public override void DoAnimationTriggerEventLogic(Enemy.AnimationTriggerType triggerType)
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

        Vector3 lookPosition = enemy.transform.position - playerTransform.position;
        lookPosition.y = 0;
        quaternion lookRotation = Quaternion.LookRotation(lookPosition);

        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRotation, lookRotationDamping * Time.deltaTime);


        enemy.MoveEnemy(Vector3.zero);

        if(_timer > _timeBetweenAttacks)
        {
            _timer = 0f;

            enemy.StateMachine.ChangeState(enemy.AttackState);
            // do attack logic
        }

        if(Vector3.Distance(playerTransform.position, enemy.transform.position) > _distanceToCountExit)
        {
            //_exitTimer += Time.deltaTime;

            //if(_exitTimer > _timeTillExit)
            //{
                enemy.StateMachine.ChangeState(enemy.ChaseState);
            //}
        }
        //else
        //{
        //    _exitTimer = 0f;
        //}


        _timer += Time.deltaTime;
    }
    public override void DoPhysiscsLogic()
    {
        base.DoPhysiscsLogic();
    }
    public override void Initialize(GameObject gameObject, Enemy enemy)
    {
        base.Initialize(gameObject, enemy);
    }
    public override void ResetValues()
    {
        base.ResetValues();
    }
}

using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable, IEnemyMovable, ITriggerCheckable
{
    [field:SerializeField] public float BaseHealth { get; set; } = 100f;
    public float CurrentHealth { get; set; }
    public Rigidbody RB { get; set; }

    public NavMeshAgent navMeshAgent { get; set; }


    #region  State Machine Variables
    public EnemyStateMachine StateMachine { get; set; }
    public EnemyIdleState IdleState { get; set; }
    public EnemyChaseState ChaseState { get; set; }
    public EnemyAttackState AttackState { get; set; }
    public bool IsAggroed { get; set; }
    public bool IsWithinStrikingDistance { get; set; }
    
    // for debugging state machine states
    [SerializeField] private MeshRenderer debugMeshRenderer;
    public MeshRenderer DebugMeshRenderer => debugMeshRenderer;
    #endregion

    #region Idle Variables
    #endregion

    #region ScriptableObject Variables
    [SerializeField] private EnemyIdleSOBase EnemyIdleBase;
    [SerializeField] private EnemyChaseSOBase EnemyChaseBase;
    [SerializeField] private EnemyAttackSOBase EnemyAttackBase;

    public EnemyIdleSOBase EnemyIdleBaseInstance { get; set; }
    public EnemyChaseSOBase EnemyChaseBaseInstance { get; set; }
    public EnemyAttackSOBase EnemyAttackBaseInstance { get; set; }
    #endregion

    protected virtual void Awake()
    {
        if (EnemyIdleBase != null && EnemyChaseBase != null && EnemyAttackBase != null)
        {
            EnemyIdleBaseInstance = Instantiate(EnemyIdleBase);
            EnemyChaseBaseInstance = Instantiate(EnemyChaseBase);
            EnemyAttackBaseInstance = Instantiate(EnemyAttackBase);

            StateMachine = new EnemyStateMachine();

            IdleState = new EnemyIdleState(this, StateMachine);
            ChaseState = new EnemyChaseState(this, StateMachine);
            AttackState = new EnemyAttackState(this, StateMachine);
        } else
        {
            Debug.Log("There are not state machine state instances assigned.");
        }

        if (!debugMeshRenderer)
            debugMeshRenderer = GetComponentInChildren<MeshRenderer>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        CurrentHealth = BaseHealth;

        RB = GetComponent<Rigidbody>();

        if (EnemyIdleBaseInstance != null && EnemyChaseBaseInstance != null && EnemyAttackBaseInstance != null)
        {
            EnemyIdleBaseInstance.Initialize(gameObject, this);
            EnemyChaseBaseInstance.Initialize(gameObject, this);
            EnemyAttackBaseInstance.Initialize(gameObject, this);

            //navMeshAgent = GetComponent<NavMeshAgent>();

            StateMachine.Initialize(IdleState);
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (StateMachine != null)
        {
            StateMachine.CurrentEnemyState.FrameUpdate();
        }
    }

    protected virtual void FixedUpdate()
    {
        if (StateMachine != null)
        {
            StateMachine.CurrentEnemyState.PhysicsUpdate();
        }
    }

    #region Health / Die Funcs
    public void Damage(float damageAmount)
    {
        CurrentHealth -= damageAmount;

        if(CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
    #endregion

    #region Movement Funcs
    public void MoveEnemy(Vector3 velocity)
    {
        RB.linearVelocity = velocity;

        //navMeshAgent.velocity = velocity;
    }
    #endregion

    #region Animation Triggers
    private void AnimationTriggerEvent(AnimationTriggerType triggerType)
    {
        StateMachine.CurrentEnemyState.AnimationTriggerEvent(triggerType);
    }

    #region Distance Checks
    public void SetAggroStatus(bool isAggroed)
    {
        IsAggroed = isAggroed;
    }

    public void SetStrikingDistanceBool(bool isWithinStrikingDistance)
    {
        IsWithinStrikingDistance = isWithinStrikingDistance;
    }

    #endregion

    public enum AnimationTriggerType
    {
        EnemyDamaged,
        PlayFootsepSound
    }

    #endregion

}

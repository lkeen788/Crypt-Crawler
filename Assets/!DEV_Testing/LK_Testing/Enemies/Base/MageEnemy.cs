using System;
using System.Diagnostics;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Debug = UnityEngine.Debug;

public class MageEnemy : Enemy
{
    private BehaviorGraphAgent behaviorAgent;

    [Header("Primary Ranged Attack Variables")]
    [SerializeField] private float castRange = 12f;
    [SerializeField] private float minAttackRange = 3f;
    private float attackDistance;

    [Header("Other Movement Variables")]
    [SerializeField] private float turnSpeed = 360f; // turn speed in degrees/sec

    private AttackRangeZone currentRangeZone = AttackRangeZone.OutOfRange;
    private AttackRangeZone lastAttackRangeZone;
    private bool lastAggroState;

    protected override void Awake()
    {
        base.Awake();
        behaviorAgent = GetComponent<BehaviorGraphAgent>();
        attackDistance = castRange - ((castRange - minAttackRange) / 2);
    }

    protected override void Start()
    {
        base.Start();

        ValidateBlackboard();
        if (!enabled) return;

        // Push initial states to the Blackboard so the graph starts in sync
        SyncAggroState(forceSync: true);
        if (IsAggroed)
        {
            UpdateCombatTacticalActions(forceSync: true);
        }
    }

    /*
     * Validate that all required Blackboard variables exist on the graph (Editor only)
     */
    [Conditional("UNITY_EDITOR")]
    private void ValidateBlackboard()
    {
        if (behaviorAgent == null)
        {
            Debug.LogError($"{name}: Missing BehaviorGraphAgent component!", this);
            enabled = false;
            return;
        }

        bool allFound = true;
        allFound &= ValidateVariable<GameObject>(BlackboardKeys.Target);
        allFound &= ValidateVariable<AttackRangeZone>(BlackboardKeys.CurrentAttackRangeZone);
        allFound &= ValidateVariable<Vector3>(BlackboardKeys.AttackPosition);
        allFound &= ValidateVariable<bool>(BlackboardKeys.IsRetreating);

        Debug.Assert(allFound, $"{name}: One or more required Blackboard variables are missing. Check console errors above.", this);

        if (!allFound)
        {
            enabled = false;
        }
    }

    private bool ValidateVariable<T>(string key)
    {
        if (!behaviorAgent.BlackboardReference.GetVariable(key, out BlackboardVariable<T> _))
        {
            Debug.LogError($"{name}: Blackboard variable '{key}' of type '{typeof(T).Name}' not found!", this);
            return false;
        }
        return true;
    }

    private void Update()
    {
        SyncAggroState();
        if (IsAggroed)
        {
            UpdateCombatTacticalActions(forceSync: true);
        }
    }

    /*
     * Update the basic state of whether the enemy is aggroed/alerted
     */
    private void SyncAggroState(bool forceSync = false)
    {
        if (forceSync || IsAggroed != lastAggroState)
        {
            lastAggroState = IsAggroed;
        }
    }

    private void UpdateCombatTacticalActions(bool forceSync = false)
    {
        if (behaviorAgent == null) return;

        // Fetch the Target GameObject from the Blackboard
        bool getTargetVarResult = behaviorAgent.GetVariable(BlackboardKeys.Target, out BlackboardVariable<GameObject> targetVar);
        if (!getTargetVarResult || targetVar.Value == null)
        {
            Debug.LogWarning($"{name}: There is no Target assigned on the Blackboard!", this);
            return;
        }

        Vector3 targetPos = targetVar.Value.transform.position;

        UpdateAttackPosition(targetPos);
        UpdateAttackRangeZone(targetPos, forceSync);
        HandleLookAtPlayer();
    }

    /*
     * Update the zone the enemy considers when deciding where to move when attacking a target
     */
    private void UpdateAttackRangeZone(Vector3 targetPos, bool forceSync = false)
    {
        float distanceToTarget = Vector3.Distance(transform.position, targetPos);
        AttackRangeZone newZone = CalculateRangeZone(distanceToTarget);

        if (newZone != currentRangeZone)
        {
            Debug.Log("newZone (new attack range zone): " + newZone);
        }

        currentRangeZone = newZone;
        behaviorAgent.SetVariableValue(BlackboardKeys.CurrentAttackRangeZone, currentRangeZone);
        lastAttackRangeZone = newZone;
    }

    private AttackRangeZone CalculateRangeZone(float distanceToTarget)
    {
        if (distanceToTarget > castRange)
        {
            return AttackRangeZone.OutOfRange;
        }
        else if (distanceToTarget > attackDistance)
        {
            return AttackRangeZone.InLongDistanceAttackRangeFar;
        }
        else if (distanceToTarget > minAttackRange)
        {
            return AttackRangeZone.InLongDistanceAttackRangeClose;
        }
        else
        {
            return AttackRangeZone.CloserThanMinAttackRange;
        }
    }

    public void UpdateAttackPosition(Vector3 targetPosition)
    {
        // Direction pointing directly away from the player (flattened on Y so it stays level)
        Vector3 awayDirection = (transform.position - targetPosition);
        awayDirection.y = 0f;

        // Fallback if enemy and player are at the exact same position
        if (awayDirection.sqrMagnitude < 0.001f)
            awayDirection = -transform.forward;
        else
            awayDirection.Normalize();

        // Pick a desired distance safely between minAttackRange and castRange
        Vector3 rawAttackPoint = targetPosition + (awayDirection * attackDistance);

        // Snap to the nearest valid point on the NavMesh within 4 units
        if (NavMesh.SamplePosition(rawAttackPoint, out NavMeshHit hit, 4f, NavMesh.AllAreas))
        {
            behaviorAgent.SetVariableValue(BlackboardKeys.AttackPosition, hit.position);
        }
        else
        {
            behaviorAgent.SetVariableValue(BlackboardKeys.AttackPosition, rawAttackPoint);
        }
    }

    // Optional: Behavior Graph can call this to check distance
    public bool IsTargetInCastRange(Transform target)
    {
        if (!target) return false;
        return Vector3.Distance(transform.position, target.position) <= castRange;
    }

    private void HandleLookAtPlayer()
    {
        if (behaviorAgent == null) return;

        // Read IsRetreating from the Blackboard (defaults to false if not found)
        bool isRetreating = false;
        if (behaviorAgent.GetVariable(BlackboardKeys.IsRetreating, out BlackboardVariable<bool> isRetreatingVar))
        {
            isRetreating = isRetreatingVar.Value;
        }

        // Only look at the player when aggroed and NOT retreating
        if (IsAggroed && !isRetreating)
        {
            if (behaviorAgent.GetVariable(BlackboardKeys.Target, out BlackboardVariable<GameObject> targetVar) && targetVar.Value != null)
            {
                Vector3 direction = targetVar.Value.transform.position - transform.position;
                direction.y = 0f; // Keep rotation horizontal

                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        turnSpeed * Time.deltaTime
                    );
                }
            }
        }
    }
}

public static class BlackboardKeys
{
    public const string Target = "Target";
    public const string CurrentAttackRangeZone = "currentAttackRangeZone";
    public const string AttackPosition = "AttackPosition";
    public const string IsRetreating = "IsRetreating";
}

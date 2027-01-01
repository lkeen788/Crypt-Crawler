using System;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;


public class MageEnemy : Enemy
{
    [Header("Mage Ability Variables")]
    [SerializeField] private float castRange = 12f;
    [SerializeField] private float minAttackRange = 3f;
    [SerializeField] private float castCooldown = 2f;
    [SerializeField] private float turnSpeed = 360f; // Add turn speed in degrees/sec

    [Header("Spell Casting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform castPoint;

    private float lastCastTime;
    private BehaviorGraphAgent behaviorAgent;

    private AttackRangeZone currentRangeZone = AttackRangeZone.OutOfRange;
    private AttackRangeZone lastAttackRangeZone;
    private bool lastAggroState;

    private float retreatDistance;

    public AttackRangeZone CurrentRangeZone => currentRangeZone;

    protected override void Awake()
    {
        base.Awake();
        behaviorAgent = GetComponent<BehaviorGraphAgent>();
        retreatDistance = castRange - ((castRange - minAttackRange) / 2);
    }

    protected override void Start()
    {
        base.Start();
        // Push initial states to the Blackboard so the graph starts in sync
        SyncAggroState(forceSync: true);
        if (IsAggroed)
        {
            UpdateAndSyncAttackRangeZone(forceSync: true);
            HandleLookAtPlayer();
        }
    }

    private void Update()
    {
        SyncAggroState();
        if (IsAggroed)
        {
            UpdateAndSyncAttackRangeZone(forceSync: true);
            HandleLookAtPlayer();
        }
    }

    private void SyncAggroState(bool forceSync = false)
    {
        if (forceSync || IsAggroed != lastAggroState)
        {
            lastAggroState = IsAggroed;
            behaviorAgent?.SetVariableValue("IsAggroed", IsAggroed);
        }
    }

    private void UpdateAndSyncAttackRangeZone(bool forceSync = false)
    {
        if (behaviorAgent == null) return;

        // Fetch the Target GameObject from the Blackboard
        bool getTargetVarResult = behaviorAgent.GetVariable("Target", out BlackboardVariable<GameObject> targetVar);
        if (!getTargetVarResult || targetVar.Value == null)
        {
            Debug.LogWarning($"{name}: There is no Target assigned on the Blackboard!", this);
            return;
        }

        Vector3 targetPos = targetVar.Value.transform.position;

        //if (targetIsTooCloseOrFar(targetPos))
        //{
            UpdateRetreatPosition(targetPos);
        //}

        UpdateAttackRangeZone(targetPos, forceSync);
    }

    /*
     * decide if the enemy should move to the next position for a ranged attack
     */
    private bool targetIsTooCloseOrFar(Vector3 targetPos)
    {
        bool getRangeZoneVarResult = behaviorAgent.GetVariable("currentAttackRangeZone", out BlackboardVariable<AttackRangeZone> currentRangeZone);
        if (!getRangeZoneVarResult || currentRangeZone == null)
        {
            // TODO: assert false throw crash
            Debug.LogWarning($"{name}: There is no Target assigned on the Blackboard!", this);
            return false;
        }

        if (lastAttackRangeZone != AttackRangeZone.CloserThanMinAttackRange && currentRangeZone == AttackRangeZone.CloserThanMinAttackRange)
        {
            return true;
        }
        else if (lastAttackRangeZone != AttackRangeZone.OutOfRange && currentRangeZone == AttackRangeZone.OutOfRange)
        {
            return true;
        } else
        {
            return false;
        }
    }

    /*
     * update the zone that the enemy is in in relation to the target
     */
    private void UpdateAttackRangeZone(Vector3 targetPos, bool forceSync = false)
    {
        float distanceToTarget = Vector3.Distance(transform.position, targetPos);
        AttackRangeZone newZone = CalculateRangeZone(distanceToTarget);

        if (newZone != currentRangeZone)
        {
            Debug.Log("newZone (new attack range zone): " + newZone);
        }

        // TODO: have the behavior agent variables be in constants
        currentRangeZone = newZone;
        behaviorAgent.SetVariableValue("currentAttackRangeZone", currentRangeZone);
        lastAttackRangeZone = newZone;
    }

    private AttackRangeZone CalculateRangeZone(float distanceToTarget)
    {
        if (distanceToTarget > castRange)
        {
            return AttackRangeZone.OutOfRange;
        }
        else if (distanceToTarget > retreatDistance)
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

    public void UpdateRetreatPosition(Vector3 targetPosition)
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
        Vector3 rawRetreatPoint = targetPosition + (awayDirection * retreatDistance);

        // Snap to the nearest valid point on the NavMesh within 4 units
        if (NavMesh.SamplePosition(rawRetreatPoint, out NavMeshHit hit, 4f, NavMesh.AllAreas))
        {
            behaviorAgent.SetVariableValue("RetreatPosition", hit.position);
        }
        else
        {
            behaviorAgent.SetVariableValue("RetreatPosition", rawRetreatPoint);
        }

    }

    // Called by Behavior Graph node
    public bool CanCast()
    {
        return Time.time >= lastCastTime + castCooldown;
    }

    // Called by Behavior Graph node
    public void CastSpell()
    {
        lastCastTime = Time.time;

        if (projectilePrefab && castPoint)
        {
            Instantiate(projectilePrefab, castPoint.position, castPoint.rotation);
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
        if (behaviorAgent.GetVariable("IsRetreating", out BlackboardVariable<bool> isRetreatingVar))
        {
            isRetreating = isRetreatingVar.Value;
        }

        // Only look at the player when aggroed and NOT retreating
        if (IsAggroed && !isRetreating)
        {
            if (behaviorAgent.GetVariable("Target", out BlackboardVariable<GameObject> targetVar) && targetVar.Value != null)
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

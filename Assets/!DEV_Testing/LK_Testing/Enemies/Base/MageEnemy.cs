using Unity.Behavior;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;


public class MageEnemy : Enemy
{
    [Header("Mage Ability Variables")]
    [SerializeField] private float castRange = 12f;
    [SerializeField] private float minAttackRange = 3f;
    [SerializeField] private float castCooldown = 2f;

    [Header("Spell Casting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform castPoint;

    private float lastCastTime;
    private BehaviorGraphAgent behaviorAgent;

    private AttackRangeZone currentRangeZone = AttackRangeZone.OutOfRange;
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
            UpdateAndSyncRangeZone(forceSync: true);
        }
    }

    private void Update()
    {
        SyncAggroState();
        if (IsAggroed)
        {
            UpdateAndSyncRangeZone(forceSync: true);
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

    private void UpdateAndSyncRangeZone(bool forceSync = false)
    {
        if (behaviorAgent == null) return;

        // Fetch the Target GameObject from the Blackboard
        if (!behaviorAgent.GetVariable("Target", out BlackboardVariable<GameObject> targetVar) || targetVar.Value == null)
        {
            Debug.LogWarning($"{name}: There is no Target assigned on the Blackboard!", this);
            return;
        }

        Vector3 targetPos = targetVar.Value.transform.position;

        UpdateRetreatPosition(targetPos);
        float distanceToTarget = Vector3.Distance(transform.position, targetPos);
        AttackRangeZone newZone = CalculateRangeZone(distanceToTarget);

        // 2. Push AttackRangeZone to the Blackboard whenever the zone changes
        if (forceSync || newZone != currentRangeZone)
        {
            currentRangeZone = newZone;
            behaviorAgent.SetVariableValue("AttackRangeZone", currentRangeZone);
        }
    }

    private AttackRangeZone CalculateRangeZone(float distance)
    {
        if (distance > castRange)
        {
            return AttackRangeZone.OutOfRange;
        }
        else if (distance > retreatDistance)
        {
            return AttackRangeZone.InLongDistanceAttackRangeFar;
        }
        else if (distance > minAttackRange)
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

    // Optional: Visualize the range thresholds in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, castRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, minAttackRange);
    }
}

using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class DetectorLogic : MonoBehaviour
{
    [SerializeField] private SphereCollider detectorSphere;
    [SerializeField] float detectionRadius = 10f;
    public GameObject detectedObject;
    public bool isRangedEnemy;

    [SerializeField] float attackingRange; 

    [SerializeField] private LayerMask detectionMask;

    RaycastHit hit;
    Vector3 raycastDirection;


    void Start()
    {
        detectorSphere = GetComponent<SphereCollider>();
    }

   

    public GameObject DetectPlayer()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRadius, detectionMask);
        if(hitColliders.Length > 0)
        {
            detectedObject = hitColliders[0].gameObject;
        }
        else
        {
            detectedObject = null;
        }

        return detectedObject;
    }

    public GameObject PlayerInSightlines(GameObject player)
    {
        raycastDirection = player.transform.position - transform.position;

        if(Physics.Raycast(transform.position, raycastDirection, out hit))
        {
            return hit.transform == player.transform ? player : null;
        }
        else
        {
            return null;
        }
        
    }

    public GameObject PlayerInAttackRange(GameObject player)
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        return distanceToPlayer <= attackingRange ? player : null;
        
    }
    

    void OnDrawGizmos()
    {
        if (detectedObject)
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.blue;
        }
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.DrawRay(transform.position, raycastDirection);
    }
}

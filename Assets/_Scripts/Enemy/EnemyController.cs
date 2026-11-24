using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Behavior;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float stoppingDistance = 2.5f;
    [SerializeField] private float lookRotationDamping = 2;

    [SerializeField] private BehaviorGraphAgent agent;

    // ------ //
    // Attack //
    // ------ //
    [SerializeField] private bool canAttack;
    [SerializeField] private float attackDelay = 3;
    [SerializeField] private float attackDamage = 5;
    [SerializeField] private MeshRenderer hand;
    [SerializeField] private float staminaDamage = 25f;

    public List<GameObject> list;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerObject = FindAnyObjectByType<PlayerController>().gameObject;
        playerTransform = playerObject.transform;

        //agent = GetComponent<BehaviorGraphAgent>();
        //agent.SetVariableValue("Player", playerObject);

        GameObject[] points = GameObject.FindGameObjectsWithTag("Waypoint");
        //list = new List<GameObject>(points);
        //agent.SetVariableValue("patrolPoints", list);

        canAttack = true;
    }

    // Update is called once per frame
    void Update()
    {
        // // Movement
        // // Move the transform at a constant speed tiem.deltatiem toward the position of the player
        // // Pause a specified distance away from the player

        // //check if current distance is greater than stopping distance
        // if (playerTransform)
        // {
        //     float distanceFromPlayer = Vector3.Distance(transform.position, playerTransform.position);

        //     if(distanceFromPlayer > stoppingDistance)
        //     {
        //         hand.enabled = false;
        //         transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, movementSpeed * Time.deltaTime);
        //     }

        //     Vector3 lookPosition = transform.position - playerTransform.position;
        //     lookPosition.y = 0;
        //     quaternion lookRotation = Quaternion.LookRotation(lookPosition);

        //     transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, lookRotationDamping * Time.deltaTime);


        //     // Attacking
        //     // When player is in range, attempt attack
        //     if(distanceFromPlayer <= stoppingDistance && canAttack)
        //     {
        //         StartCoroutine(Attack());
        //         hand.enabled = true;
        //     }
        // }
        
    }

    public void PerformAttack()
    {
        playerObject.GetComponent<Health>().Damage(attackDamage);
        playerObject.GetComponent<PlayerAttackController>().decreaseStamina(staminaDamage);
    }

    IEnumerator Attack()
    {
        //do stuff
        canAttack = false;
        playerObject.GetComponent<Health>().Damage(attackDamage);
        playerObject.GetComponent<PlayerAttackController>().decreaseStamina(staminaDamage);

        //wait for delay
        yield return new WaitForSeconds(attackDelay);

        //reset
        canAttack = true;
    }

    // add another coroutine that will fire randomly to block player damage. The enemy will also need a stamina stat to hold up the shield.
    // to make this more engaging, I will need to take in to consideration things like: player is attacking, player hit or missed,
    // enemy current health (more liely to block when in low health), player idle or blocking.
    // all this will allow the enemy to decide (finite state machine) how to act during combat
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackController : MonoBehaviour
{
    // Player Reference
    PlayerController playerController;

    //  ---------------  //
    //  Attack Behavior  //
    //  ---------------  //
    [Header("Attack Behavior")]
    [SerializeField] private float attackDistance;
    [SerializeField] private float attackDelay = 0.4f;
    [SerializeField] public float attackSpeed;
    [SerializeField] public float attackDamage;
    [SerializeField] private LayerMask attackLayer;
    [SerializeField] public bool isAttacking;
    [SerializeField] private bool readyToAttack;
    [SerializeField] private int attackCount;

    [SerializeField] public GameObject lastAttackedEnemy;

    [Header("Blocking Behavior")]
    [SerializeField] private MeshRenderer shieldMeshRenderer;
    [SerializeField] public bool isBlocking;
    [SerializeField] public bool isBlockBroken;
    [SerializeField] private float blockSpeedReduction = 0.75f;

    [Header("Stamina Behavior")]
    [SerializeField] public float baseStamina = 100;
    [SerializeField] public float currentStamina; 
    [SerializeField] private float staminaRegenRate = 0.05f;
    [SerializeField] private float staminaRegenDelay = 0.2f;

    [Header("FX Items")]
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private AudioClip swordSwing;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private GameObject reticle;

    //  ---------- //
    //  Animations //
    //  ---------- //
    public const string ATTACK1 = "Attack 1";
    public const string ATTACK2 = "Attack 2";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GetComponent<PlayerController>();

        // Attacking Setup
        isAttacking = false;
        readyToAttack = true;

        //Stamina
        //baseStamina = 100;
        currentStamina = baseStamina;

        //Blocking Setup
        isBlocking = false;
        //shieldMeshRenderer = GameObject.Find("Player Shield").GetComponent<MeshRenderer>();
        shieldMeshRenderer.enabled = false;

        reticle.GetComponent<Image>().color = Color.green;

    }

    // Update is called once per frame
    void Update()
    {
        //Repeat Inputs
        if (playerController.input.Attack.IsPressed())
        {
            LightAttack();
        }

        // Blocking

        //ref to player controller to fet ht
        if(playerController.input.Block.IsPressed() && currentStamina > 0 && !isBlockBroken)
        {
            Blocking();
        }
        else
        {
            isBlocking = false;
            shieldMeshRenderer.enabled = false;
            playerController.currentMovementSpeed = playerController.baseMovementSpeed;
        }

        if(currentStamina == 0 && !isBlockBroken)
        {
            isBlockBroken = true;
        }
        else if(currentStamina == baseStamina && isBlockBroken)
        {
            isBlockBroken = false;
        }

        if(currentStamina <  baseStamina && !isBlocking)
        {
            StartCoroutine(regenStamina());
        }

        if(Physics.Raycast(playerController.cam.transform.position, playerController.cam.transform.forward, out RaycastHit hit, attackDistance, attackLayer))
        {
            //Debug.DrawLine(transform.position, hit.point, Color.green);
            reticle.GetComponent<Image>().color = Color.red;
        }
        else
        {
            //Debug.DrawLine(transform.position, transform.forward * 10f, Color.red);
            reticle.GetComponent<Image>().color = Color.green;
        }
    }

    public void LightAttack()
    {
        //Dev Note: There is something off about the attack
        // I swing and move back then the hit does not register. 

        if(!readyToAttack || isAttacking) return;

        readyToAttack = false;
        isAttacking = true;

        Invoke(nameof(ResetAttack), attackSpeed);
        Invoke(nameof(AttackRaycast), attackDelay);

        //break up the repetative sound by pitching the sound up and down
        playerController.audioSource.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
        playerController.audioSource.PlayOneShot(swordSwing);

        // vary the attack animations kinda like a combo system
        if(attackCount == 0)
        {
            playerController.ChangeAnimationState(ATTACK1);
            attackCount++;
        }
        else
        {
            playerController.ChangeAnimationState(ATTACK2);
            attackCount = 0;
        }
    }

    void OnDrawGizmos()
    {
       
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackDistance);

    }

    public void HeavyAttack()
    {
        //return if not ready to attack or currently attacking

        //set bools to !(current value)


    }

    public void Blocking()
    {
        //while holding the block action input, abilty to take damage will be disabled

        if(isBlocking) return;

        isBlocking = true;

        //testing outcome for shield
        shieldMeshRenderer.enabled = true;


        //save current movement, slow the player movement by .75
        
        playerController.currentMovementSpeed *= blockSpeedReduction;
    }

    public void decreaseStamina(float amount)
    {
        if (isBlocking)
        {
            currentStamina -= amount;
        }
    }

    IEnumerator regenStamina()
    {
        //do stuff


        //wait delay amount
        yield return new WaitForSeconds(staminaRegenDelay);

        //reset and end coroutine
        // Stamina
        
        currentStamina += baseStamina * staminaRegenRate * Time.deltaTime;
        //Debug.Log("Health now at: " + currentHealth);

        //keep health form going above max and below 0f
        currentStamina = Mathf.Clamp(currentStamina, 0f, baseStamina);
        
    }

    void AttackRaycast()
    {
        // reference the player controller fo rthe cam
        if(Physics.Raycast(playerController.cam.transform.position, playerController.cam.transform.forward, out RaycastHit hit, attackDistance, attackLayer))
        {
            HitTarget(hit.point);
            if (hit.collider.CompareTag("Enemy"))
            {
                //add the buff and debuff 
                hit.collider.gameObject.GetComponent<Health>().Damage(attackDamage);

                lastAttackedEnemy = hit.collider.gameObject;
            }
            else
            {
                lastAttackedEnemy = null;
            }
        }
        else
        {
            
            lastAttackedEnemy = null;
        }
    }

    void ResetAttack()
    {
        isAttacking = false;
        readyToAttack  = true;
    }

    void HitTarget(Vector3 pos)
    {
        //refrence player controller for the audio source
        playerController.audioSource.pitch = 1;
        playerController.audioSource.PlayOneShot(hitSound);

        //GameObject hitObject = Instantiate(hitEffect, pos, Quaternion.identity);
        //Destroy(hitObject, 20);
    }


}

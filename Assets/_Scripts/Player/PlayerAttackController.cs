using System;
using System.Collections;
using System.Collections.Generic;
using SmallHedge.SoundManager;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class PlayerAttackController : MonoBehaviour
{
    // Player Reference
    PlayerController playerController;
    PlayerStats playerStats;
    public event Action<float, float> OnStaminaChanged;
    public event Action<float> OnAttackDamageChanged;

    

    //  ---------------  //
    //  Attack Behavior  //
    //  ---------------  //
    [Header("Attack Behavior")]
    [SerializeField] private float _attackDistance;
    //[SerializeField] private float _attackDelay = 0.4f;
    //public float attackSpeed;
    //public float attackDamage;
    [SerializeField] private LayerMask _attackLayer;
    //public bool isAttacking;
    //[SerializeField] private bool _readyToAttack;
    //[SerializeField] private int _attackCount;
    public GameObject lastAttackedEnemy;

    //weapon reference
    public GameObject weaponHolder;
    public List<Weapon> weapons = new List<Weapon>();
    [SerializeField] public Weapon currentWeapon;

    [Header("Blocking Behavior")]
    [SerializeField] private MeshRenderer _shieldMeshRenderer;
    public bool isBlocking;
    public bool isBlockBroken;
    [SerializeField] private float _blockSpeedReduction = 0.75f;

    [Header("Stamina Behavior")]
    public float baseStamina = 100;
    public float currentStamina; 
    [SerializeField] private float _staminaRegenRate = 0.05f;
    [SerializeField] private float _staminaRegenDelay = 0.2f;

    [Header("FX Items")]
    [SerializeField] private GameObject _hitEffect;
    [SerializeField] private AudioClip _swordSwing;
    [SerializeField] private AudioClip _hitSound;
    [SerializeField] private Image _reticle;

    private AudioSource _soundManagerSource;
    private AudioSource _playerAudioSource;

    //  ---------- //
    //  Animations //
    //  ---------- //
    public const string ATTACK1 = "Attack 1";
    public const string ATTACK2 = "Attack 2";

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();

        foreach (Weapon weapon in weaponHolder.GetComponentsInChildren<Weapon>(true))
        {
            weapons.Add(weapon);
        }
    }

    void Start()
    {
        playerController = GetComponent<PlayerController>();

        // Attacking Setup
        // attackDamage = playerStats.AttackCurrent;
        // isAttacking = false;
        // _readyToAttack = true;

        //Stamina
        baseStamina = playerStats.MaxStamina;
        currentStamina = baseStamina;

        //Blocking Setup
        isBlocking = false;
        _shieldMeshRenderer = GameObject.Find("Player Shield").GetComponentInChildren<MeshRenderer>();
        _shieldMeshRenderer.enabled = false;

        //SFX setup
        _soundManagerSource = FindAnyObjectByType<SoundManager>().GetComponent<AudioSource>();
        _playerAudioSource = GetComponent<AudioSource>();

        _reticle = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentInChildren<Image>();
        _reticle.color = Color.green;

        OnStaminaChanged?.Invoke(currentStamina, playerStats.MaxStamina);
        //OnAttackDamageChanged?.Invoke(attackDamage);
    }

    // Update is called once per frame
    void Update()
    {
        //Repeat Inputs
        if (playerController.input.Attack.IsPressed())
        {
            //LightAttack();
            PerformAttack();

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
            _shieldMeshRenderer.enabled = false;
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

        if(Physics.Raycast(playerController.cam.transform.position, playerController.cam.transform.forward, out RaycastHit hit, _attackDistance, _attackLayer))
        {
            //Debug.DrawLine(transform.position, hit.point, Color.green);
            _reticle.GetComponent<Image>().color = Color.red;
        }
        else
        {
            //Debug.DrawLine(transform.position, transform.forward * 10f, Color.red);
            _reticle.GetComponent<Image>().color = Color.green;
        }
    }

    public void PerformAttack()
    {
        currentWeapon.GetComponent<Weapon>().MainAttack();
    }

    public void OnWeaponSwitched(int weaponId)
    {
        currentWeapon.gameObject.SetActive(false);
        currentWeapon = weapons[weaponId];
        currentWeapon.gameObject.SetActive(true);
    }

    private void OnEnable()
    {
        playerStats.OnStaminaChanged += UpdateStamina;
        playerStats.OnAttackDamageChanged += UpdateAttack;
    }

    private void OnDisable()
    {
        playerStats.OnStaminaChanged -= UpdateStamina;
        playerStats.OnAttackDamageChanged -= UpdateAttack;
    }

    private void UpdateStamina(float current,float max)
    {
        baseStamina = max;
        currentStamina = current;
        OnStaminaChanged?.Invoke(baseStamina,baseStamina);
    }
    private void UpdateAttack(float current)
    {
        //attackDamage = current;
    }

    // public void LightAttack()
    // {
    //     //Dev Note: There is something off about the attack
    //     // I swing and move back then the hit does not register. 

    //     if(!_readyToAttack || isAttacking) return;

    //     _readyToAttack = false;
    //     isAttacking = true;

    //     Invoke(nameof(ResetAttack), attackSpeed);
    //     Invoke(nameof(AttackRaycast), _attackDelay);

    //     //break up the repetative sound by pitching the sound up and down
    //     //playerController.audioSource.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
    //     //playerController.audioSource.PlayOneShot(_swordSwing);


    //     //Using SoundManager
    //     float rndPitch = UnityEngine.Random.Range(0.9f, 1.1f);
    //     SoundManager.PlaySound(SoundType.ATTACKSWING, _playerAudioSource, 0.5f, rndPitch, false);

    //     // vary the attack animations kinda like a combo system
    //     if(_attackCount == 0)
    //     {
    //         playerController.ChangeAnimationState(ATTACK1);
    //         _attackCount++;
    //     }
    //     else
    //     {
    //         playerController.ChangeAnimationState(ATTACK2);
    //         _attackCount = 0;
    //     }
    // }

    void OnDrawGizmos()
    {
       
        Gizmos.color = Color.blue;
        //Gizmos.DrawWireSphere(transform.position, _attackDistance);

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
        _shieldMeshRenderer.enabled = true;


        //save current movement, slow the player movement by .75
        
        playerController.currentMovementSpeed *= _blockSpeedReduction;
    }

    public void decreaseStamina(float amount)
    {
        if (isBlocking)
        {
            currentStamina = Mathf.Clamp(currentStamina - amount, 0, playerStats.MaxStamina);
            OnStaminaChanged?.Invoke(currentStamina, playerStats.MaxStamina);
            //currentStamina -= amount;
        }
    }

    IEnumerator regenStamina()
    {
        //do stuff


        //wait delay amount
        yield return new WaitForSeconds(_staminaRegenDelay);

        //reset and end coroutine
        // Stamina
        
        currentStamina += baseStamina * _staminaRegenRate * Time.deltaTime;
        //Debug.Log("Health now at: " + currentHealth);

        //keep health form going above max and below 0f
        currentStamina = Mathf.Clamp(currentStamina, 0f, baseStamina);
        OnStaminaChanged?.Invoke(currentStamina, playerStats.MaxStamina);
        
    }

    // void AttackRaycast()
    // {
    //     // reference the player controller fo rthe cam
    //     if(Physics.Raycast(playerController.cam.transform.position, playerController.cam.transform.forward, out RaycastHit hit, _attackDistance, _attackLayer))
    //     {
    //         HitTarget(hit.point);
    //         if (hit.collider.CompareTag("Enemy"))
    //         {
    //             //add the buff and debuff 
    //             hit.collider.gameObject.GetComponent<Health>().Damage(attackDamage);

    //             //lastAttackedEnemy = hit.collider.gameObject;
    //         }
    //         else
    //         {
    //             //lastAttackedEnemy = null;
    //         }
    //     }
    //     else
    //     {
            
    //         //lastAttackedEnemy = null;
    //     }
    // }

    // void ResetAttack()
    // {
    //     isAttacking = false;
    //     _readyToAttack  = true;
    // }

    // void HitTarget(Vector3 pos)
    // {
    //     //this is for when the enemy is actually hit, may need to move this to the enemy in order to play the sound from the enemy hit



    //     //refrence player controller for the audio source
    //     //playerController.audioSource.pitch = 1;
    //     //playerController.audioSource.PlayOneShot(_hitSound);

    //     //using SoundManager
    //     float rndPitch = UnityEngine.Random.Range(0.9f, 1.1f);
    //     SoundManager.PlaySound(SoundType.ATTACKHIT, _playerAudioSource, 0.5f, rndPitch, false);


    //     //GameObject hitObject = Instantiate(hitEffect, pos, Quaternion.identity);
    //     //Destroy(hitObject, 20);
    // }

    public void Save(ref PlayerWepaonData data)
    {
        data.currentWeapon = currentWeapon;

    }

    public void Load(PlayerWepaonData data)
    {
        currentWeapon = data.currentWeapon;


    }

}

[System.Serializable]
public struct PlayerWepaonData
{
    public Weapon currentWeapon;
}
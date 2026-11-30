using UnityEngine;

public abstract  class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public float weaponDamage;
    public float attackSpeed;
    public float attackDelay;



    //internal vars
    public bool readyToAttack;
    public bool isAttacking;
    public int attackCount;
    public LayerMask attackLayer;

    

    //player hookups
    public PlayerController playerController;
    public AudioSource playerAudioSource;
    public PlayerStats playerStats;


    void Awake()
    {
        playerStats = GetComponentInParent<PlayerStats>();
        playerController = GetComponentInParent<PlayerController>();
        playerAudioSource = GetComponentInParent<AudioSource>();

        isAttacking = false;
        readyToAttack = true;
    }

    public abstract void MainAttack();

    public abstract void SecondaryAttack();
}

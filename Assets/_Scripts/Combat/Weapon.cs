using System;
using System.Collections.Generic;
using UnityEngine;

public abstract  class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public float weaponDamage;
    public float attackSpeed;
    public float attackDelay;


    [Header("Interanl Variables")]
    public bool isAttacking;
    public int attackCount;
    public Boolean attackInQueue = false;

    public LayerMask attackLayer;

    [Header("Modifiers")]
    [SerializeReference]
    public List<ModifierBase> weaponModList = new();

    //player hookups
    public PlayerController playerController;
    public AudioSource playerAudioSource;
    public PlayerStats playerStats;

    // here for backward compatibility with the projectileweapon
    public const string ATTACK1 = "Attack 1";
    // here for backward compatibility with the projectileweapon
    public const string ATTACK2 = "Attack 2";

    public const string START_ATTACK_1_ANIM_NAME = "SlashBeginLeftToRight";
    public const string START_ATTACK_2_ANIM_NAME = "SlashBeginRightToLeft";
    public const string MID_ATTACK_1_ANIM_NAME = "SlashLeftToRight";
    public const string MID_ATTACK_2_ANIM_NAME = "SlashRightToLeft";
    public const string END_ATTACK_1_ANIM_NAME = "SlashEndLeftToRight";
    public const string END_ATTACK_2_ANIM_NAME = "SlashEndRightToLeft";



    void Awake()
    {
        playerStats = GetComponentInParent<PlayerStats>();
        playerController = GetComponentInParent<PlayerController>();
        playerAudioSource = GetComponentInParent<AudioSource>();

        isAttacking = false;
        attackInQueue = false;
    }

    public abstract void MainAttack();
    // start main attack sequence
    public abstract void StartAttackSequence();

    public abstract void DoDamageAndSound();

    public abstract void SecondaryAttack();

    public void ResetAttack()
    {
        Debug.Log("Resetting Attack");
        isAttacking = false;
    }
}

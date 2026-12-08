using UnityEngine;
using System.Collections.Generic;
using System;


public abstract  class Weapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public float weaponDamage;
    public float attackSpeed;
    public float attackDelay;



    [Header("Interanl Variables")]
    public bool readyToAttack;
    public bool isAttacking;
    public int attackCount;
    public LayerMask attackLayer;

    [Header("Modifiers")]
    [SerializeReference]
    public List<ModifierBase> weaponModList = new();

    //player hookups
    public PlayerController playerController;
    public AudioSource playerAudioSource;
    public PlayerStats playerStats;

    public const string ATTACK1 = "Attack 1";
    public const string ATTACK2 = "Attack 2";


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

    public void ResetAttack()
    {
        isAttacking = false;
        readyToAttack = true;
    }
}

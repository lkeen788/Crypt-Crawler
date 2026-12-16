using SmallHedge.SoundManager;
using System;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class MeleeWeapon : Weapon
{
    [Header("Melee Weapon Stats")]
    //public float attackRange;
    public float attackDistance;

    public const string SLASH_BEGIN_L2R = "SlashBeginLeftToRight";
    public const string SLASH_BEGIN_R2L = "SlashBeginRightToLeft";


    public override void MainAttack()
    {
        Debug.Log("Main attack firing");
        if (isAttacking)
        {
            attackInQueue = true;
            Debug.Log("not ready or attack or isAttacking. returning from MainAttack function.");
            return;
        }
        else
        {
            StartAttackSequence();
        }
    }

    public override void DoDamageAndSound()
    {
        Invoke(nameof(SendAttackRaycast), attackDelay);

        float rndPitch = UnityEngine.Random.Range(0.9f, 1.1f);
        SoundManager.PlaySound(SoundType.ATTACKSWING, playerAudioSource, 0.5f, rndPitch, false);
    }

    public override void StartAttackSequence()
    {
        isAttacking = true;

        DoDamageAndSound();

        if (attackCount == 0)
        {
            playerController.ChangeAnimationState(SLASH_BEGIN_L2R, 0.05f);
            attackCount = 1;
        }
        else
        {
            playerController.ChangeAnimationState(SLASH_BEGIN_R2L, 0.05f);
            attackCount = 0;
        }
    }

    public override void SecondaryAttack()
    {
        //charge a ahrder hitting attack with a longer cooldown.
    }

    private void SendAttackRaycast()
    {
        float damageToDeal = weaponDamage;

        // reference the player controller fo rthe cam
        if(Physics.Raycast(playerController.cam.transform.position, playerController.cam.transform.forward, out RaycastHit hit, attackDistance, attackLayer))
        {
            HitTarget(hit.point);
            //HitTarget(hit.point);
            if (hit.collider.CompareTag("Enemy"))
            {
                Debug.Log("enemy hit detection success");
                if(weaponModList.Count > 0)
                {
                    foreach (ModifierBase mod in weaponModList)
                    {   
                        damageToDeal = mod.OnHit(damageToDeal);
                    }
                }
                hit.collider.gameObject.GetComponent<EnemyHealth>().Damage(damageToDeal);
            }
            
        }
    }

    private void HitTarget(Vector3 pos)
    {
        float rndPitch = UnityEngine.Random.Range(0.9f, 1.1f);
        SoundManager.PlaySound(SoundType.ATTACKHIT, playerAudioSource, 0.5f, rndPitch, false);
    }
}

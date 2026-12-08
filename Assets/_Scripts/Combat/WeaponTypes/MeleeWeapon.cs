using SmallHedge.SoundManager;
using UnityEngine;

public class MeleeWeapon : Weapon
{
    [Header("Melee Weapon Stats")]
    //public float attackRange;
    public float attackDistance;


    public override void MainAttack()
    {
        Debug.Log("Main attack firing");
        if(!readyToAttack || isAttacking) return;

        readyToAttack = false;
        isAttacking = true;

        Invoke(nameof(ResetAttack), attackSpeed);
        Invoke(nameof(SendAttackRaycast), attackDelay);

        float rndPitch = UnityEngine.Random.Range(0.9f, 1.1f);
        SoundManager.PlaySound(SoundType.ATTACKSWING, playerAudioSource, 0.5f, rndPitch, false);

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

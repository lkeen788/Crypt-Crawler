using SmallHedge.SoundManager;
using UnityEngine;

public class MeleeWeapon : Weapon
{

    private float _attackRange;
    private float _attackDistance;

    //animations
    public const string ATTACK1 = "Attack 1";
    public const string ATTACK2 = "Attack 2";

    public override void MainAttack()
    {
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

    private void ResetAttack()
    {
        isAttacking = false;
        readyToAttack = true;
    }

    private void SendAttackRaycast()
    {
        // reference the player controller fo rthe cam
        if(Physics.Raycast(playerController.cam.transform.position, playerController.cam.transform.forward, out RaycastHit hit, _attackDistance, attackLayer))
        {
            //HitTarget(hit.point);
            if (hit.collider.CompareTag("Enemy"))
            {
                hit.collider.gameObject.GetComponent<Health>().Damage(weaponDamage);
            }
            
        }
    }

    private void HitTarget()
    {
        
    }
}

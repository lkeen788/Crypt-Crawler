using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ProjectileWeapon : Weapon
{
    public GameObject projectile;
    public GameObject projectileOrigin;

    public List<GameObject> extraProjectileOrigins = new();


    public override void StartAttackSequence()
    {
        // TODO
        MainAttack();
    }

    public override void DoDamageAndSound()
    {
        throw new System.NotImplementedException();
    }

    public override void MainAttack()
    {
        //instantiate projectile on a cooldown
        if (isAttacking)
        {
            return;
        }

        isAttacking = true;


        Invoke(nameof(ResetAttack), attackSpeed);
        Invoke(nameof(Shoot), attackDelay);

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
        //charge a larger and slwoer projectile

    }

    public void Shoot()
    {
        Debug.DrawRay(projectileOrigin.transform.position, projectileOrigin.transform.forward, Color.red);
        //Vector3 spawnPoint = projectileOrigin.transform.position + new Vector3(10f, 0f, 0f);
        GameObject clone = Instantiate(projectile, projectileOrigin.transform.position, projectileOrigin.transform.rotation);
        clone.GetComponent<ProjectileBehavior>().InitializeWeaponOrgin(gameObject);
        clone.GetComponent<Rigidbody>().linearVelocity = clone.transform.forward * clone.GetComponent<ProjectileBehavior>().travelSpeed;
    
    }

    public void RegisterHit(Collider other)
    {
        float damageToDeal = weaponDamage;
        
        foreach (ModifierBase modifier in weaponModList)
        {
            damageToDeal = modifier.OnHit(damageToDeal);
        }

        other.GetComponent<EnemyHealth>().Damage(damageToDeal);
    }

}

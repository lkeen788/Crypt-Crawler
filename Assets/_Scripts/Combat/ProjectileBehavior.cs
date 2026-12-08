using UnityEngine;
using UnityEngine.PlayerLoop;

public class ProjectileBehavior : MonoBehaviour
{
    [SerializeField] private Projectile projectileBase;
    [SerializeField] private GameObject weaponOrigin;

    public float travelSpeed;
    [SerializeField] private float decayTime;

    
    void Awake()
    {
        travelSpeed = projectileBase.travelSpeed;
        decayTime = projectileBase.decayTime;
    }

    public void InitializeWeaponOrgin(GameObject weapon)
    {
        weaponOrigin = weapon;
    }

    void OnTriggerEnter(Collider other)
    {
        //will need to add an exclusion for spawn layers

        if(other.gameObject.layer == 7)
        {
            DebugHitName(other.name);
            Debug.Log("Projectile Hit Enemy!");
            
            //other.GetComponent<Health>().Damage(projectileBase.damage);
            weaponOrigin.GetComponent<ProjectileWeapon>().RegisterHit(other);

            Destroy(gameObject);
        }
        else if(other.gameObject.layer != 8)
        {
            DebugHitName(other.name);
            Destroy(gameObject);
        }
    }

    private void DebugHitName(string name)
    {
        Debug.Log("Projectile Hit: " + name);
    }

    void Update()
    {
        Destroy(gameObject, decayTime * Time.deltaTime);
    }
}

using UnityEngine;

public class WeaponSelection : MonoBehaviour
{
    private PlayerAttackController playerAttackController;
    public int weaponId;

    void Start()
    {
        playerAttackController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAttackController>();
    }

    public void AssignWeaponClass()
    {
        playerAttackController.OnWeaponSwitched(weaponId);
    }
}

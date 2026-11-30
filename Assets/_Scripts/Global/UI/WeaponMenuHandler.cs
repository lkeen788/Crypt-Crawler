using TMPro;
using Unity.AppUI.UI;
using UnityEngine;

public class WeaponMenuHandler : MonoBehaviour
{

    private PlayerAttackController playerAttackController;
    public GameObject weaponSelectPanel;
    public GameObject button;

    private int weaponIndex = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAttackController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAttackController>();
        PopulateWeaponsList();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // need to creat a function that looks at the players weapons list and instantiated buttons based on the list

    private void PopulateWeaponsList()
    {
        foreach (Weapon weapon in playerAttackController.weapons)
        {
            
            button.GetComponentInChildren<TextMeshProUGUI>().text = weapon.gameObject.name + " Class";
            button.GetComponent<WeaponSelection>().weaponId = weaponIndex;
            Instantiate(button, weaponSelectPanel.transform);
            weaponIndex++;
            
        }
    }
    //

}

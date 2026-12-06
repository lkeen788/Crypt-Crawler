using TMPro;
using Unity.AppUI.UI;
using UnityEngine;

public class WeaponMenuHandler : MonoBehaviour
{

    [SerializeField] private PlayerAttackController playerAttackController;
    private GameObject player;
    public GameObject weaponSelectPanel;
    public GameObject button;

    private int weaponIndex = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player)
        {
            playerAttackController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAttackController>();
            PopulateWeaponsList();
        }

    }

    public void InitializePlayerWeaponMenu()
    {
        playerAttackController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAttackController>();
        PopulateWeaponsList();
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

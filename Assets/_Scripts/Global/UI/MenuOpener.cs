using Unity.VisualScripting;
using UnityEngine;

public class MenuOpener : InteractableObject
{
    public GameObject menu;
    [SerializeField] private bool isMenuOpen;

    protected override void Start()
    {
        base.Start();
        
        //menu = GetComponentInChildren<LevelUpMenuHandler>().gameObject;       

        isMenuOpen = false;
        
        menu.SetActive(false);
    }


    public override void Interact()
    {
        //object will need to be able to be interacted with multiple times so no hasbeeninteracted will be changed

        //open the level up menu

        isMenuOpen = !isMenuOpen;
        if (isMenuOpen)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Time.timeScale = 0f;
            Cursor.visible = true;
            
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SaveSystem.Save("stats");
        }

        menu.SetActive(isMenuOpen);
    }


}

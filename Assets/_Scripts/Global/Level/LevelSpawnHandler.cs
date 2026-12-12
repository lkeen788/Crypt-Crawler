using System;
using System.Linq;
using DungeonGeneration;
using SmallHedge.SoundManager;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class LevelSpawnHandler : MonoBehaviour
{
    [Header("Player")]
    // Find the scenes spawn point object and instatiate the player there
    public GameObject spawnPoint;
    public InstantiateSpawnPoint instantiateSpawnPoint;
    public GameObject player;

    private PlayerStats playerStats;
    private GUITest guiTest;

    private WeaponMenuHandler weaponMenu;


    void Start()
    {
        //playerStats = FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>();
        //guiTest = FindAnyObjectByType<GUITest>().GetComponent<GUITest>();
        spawnPoint = instantiateSpawnPoint.spawnObject;
        //weaponMenu = GameObject.FindAnyObjectByType<WeaponMenuHandler>().GetComponent<WeaponMenuHandler>();

        if(SceneManager.GetActiveScene().name != "Sample Dungeon Generation" && SceneManager.GetActiveScene().name != "LK Dungeon Generation")
        {
            weaponMenu = GameObject.FindAnyObjectByType<WeaponMenuHandler>().GetComponent<WeaponMenuHandler>();
            SpawnPlayer();
            //SaveSystem.Load();
        }

    }

    public void SpawnPlayer()
    {
        //spawnPoint = instantiateSpawnPoint.spawnObject;

        Vector3 spawnPos = new Vector3(spawnPoint.transform.position.x, spawnPoint.transform.position.y + 1, spawnPoint.transform.position.z);

        //create the Player
        if (!GameObject.Find("SpawnPoint(Clone)"))
        {
            Instantiate(player, spawnPos, quaternion.Euler(0,180,0));
        }

        spawnPoint = gameObject;

        //player = GameObject.FindGameObjectWithTag("Player");
        playerStats = player.GetComponent<PlayerStats>();
        guiTest = player.GetComponent<GUITest>();

        //NOTE: characterController wants to force player position at start
        if(player != null)
        {
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = new Vector3(0,1.5F,0);
            player.GetComponent<CharacterController>().enabled = true;

            playerStats.SetValuesOnSpawn();
            guiTest.InitializePlayerReferences();
            if(SceneManager.GetActiveScene().name != "Sample Dungeon Generation" && SceneManager.GetActiveScene().name != "LK Dungeon Generation")
            {
                weaponMenu.InitializePlayerWeaponMenu();
            }

        }

    }
}

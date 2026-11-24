using System.Linq;
using DungeonGeneration;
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



    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>();
        //guiTest = FindAnyObjectByType<GUITest>().GetComponent<GUITest>();
        spawnPoint = instantiateSpawnPoint.spawnObject;

        // Vector3 spawnPos = new Vector3(spawnPoint.transform.position.x, spawnPoint.transform.position.y + 1, spawnPoint.transform.position.z);

        // //create the Player
        // if (!GameObject.Find("SpawnPoint(Clone)"))
        // {
        //     Instantiate(player, spawnPos, quaternion.Euler(0,0,0));
        // }

        // spawnPoint = gameObject;

        // //player = GameObject.FindGameObjectWithTag("Player");

        // //NOTE: characterController wants to force player position at start
        // if(player != null)
        // {
        //     player.GetComponent<CharacterController>().enabled = false;
        //     player.transform.position = spawnPoint.transform.position;
        //     player.GetComponent<CharacterController>().enabled = true;
        // }

        if(SceneManager.GetActiveScene().name == "BaseCamp")
        {
            SpawnPlayer();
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

        //NOTE: characterController wants to force player position at start
        if(player != null)
        {
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = spawnPoint.transform.position;
            player.GetComponent<CharacterController>().enabled = true;

            playerStats.SetValuesOnSpawn();
        }

    }
}

using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class InstantiateSpawnPoint : MonoBehaviour
{
    //will need: spawnpoint object, and position where the SP will instantiate
    public GameObject spawnObject;
    public GameObject exitObject;
    public GameObject deadEndObjectSpawn;
    public GameObject deadEndObjectExit;
    [SerializeField] private Transform parentTransform;
    [SerializeField] private Vector3 spawnInstancePosition;

    public void CreatePlayerSpawnpoint()
    {

        deadEndObjectSpawn = GameObject.Find("DeadEnd_0");

        parentTransform = deadEndObjectSpawn.transform;

        //check the scene to see if there is already a instance of the spawnpoint(SP) if not instantiate the SP
        if (!GameObject.Find("SpawnPoint(Clone)") )
        {
            Instantiate(spawnObject, spawnInstancePosition, quaternion.Euler(0,0,0), parentTransform);
        }
    }

    public void CreateLevelExit()
    {
        // jsut add some stuff to teh dead end rather than try to spawn in an object and align it perfectly

        deadEndObjectExit = GameObject.Find("DeadEnd_1");
        Vector3 deadEndPos = deadEndObjectExit.GetComponentInChildren<Transform>().position;
        Vector3 adjustedVec = new Vector3(deadEndPos.x, deadEndPos.y + 0.5f, deadEndPos.z+1);

        parentTransform = deadEndObjectExit.transform;

        Vector3 spawn = new Vector3(-1,1,1);

        //check the scene to see if there is already a instance of the spawnpoint(SP) if not instantiate the SP
        if (!GameObject.Find("Level Entrance(Clone)") )
        {
            Instantiate(exitObject, adjustedVec, deadEndObjectExit.transform.rotation, parentTransform);
            deadEndObjectExit.transform.GetChild(0).gameObject.SetActive(false);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawning : MonoBehaviour
{

    // this will need to be redone in a better more thought out way, as this was a quick google ai answer search
    // I will need to put more thoguth in to what the best way to spawn ans have enemies exist in the levels will be
    [Header("Spawn Settings")]
    public GameObject enemyToSpawn;
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private int spawnLimit;

    // multiple area handling
    
    [SerializeField] private EnemySpawnArea[] spawnAreas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //spawnArea = FindAnyObjectByType<EnemySpawnArea>().GetComponent<BoxCollider>();

        //SpawnEnemies();
    }

    public void SpawnEnemies()
    {
        //spawnArea = FindAnyObjectByType<EnemySpawnArea>().GetComponent<BoxCollider>();

        spawnAreas = FindObjectsByType<EnemySpawnArea>();

       //Bounds bound = spawnArea.bounds;

        

        foreach (EnemySpawnArea spawnArea in spawnAreas)
        {
            int enemiesToSpawn = Random.Range(1, spawnLimit + 1);
            
            Bounds bounds = spawnArea.GetComponent<BoxCollider>().bounds;

            for(int i = 0; i < enemiesToSpawn; i++)
            {
                float randomX = Random.Range(bounds.min.x, bounds.max.x);
                float randomY = Random.Range(bounds.min.y + 1,bounds.min.y + 1);
                float randomZ = Random.Range(bounds.min.z, bounds.max.z);

                Vector3 spawnPoint = new Vector3(randomX, randomY, randomZ);

                Instantiate(enemyToSpawn, spawnPoint, Quaternion.identity);
            }
        }
        
    }


}

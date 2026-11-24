using UnityEngine;

public class EnemySpawnArea : MonoBehaviour
{
    public bool hasBeenSpawnedAt;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hasBeenSpawnedAt = false;
    }

    public void MarkAsSpawnedAt()
    {
        hasBeenSpawnedAt = true;
    }


        void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerSpawn"))
        {
            Debug.Log("Player Spawn point detected, disabling enemy spawn point.");
            enabled = false;
        }
    }
}

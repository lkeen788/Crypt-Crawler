using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    private SceneTransitioner sceneTransitioner;

    public string safezoneScenePath;
    public string dungeonScenePath;

   

    void Start()
    {
        sceneTransitioner = FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>();


    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            string nextScenePath;

            if(sceneTransitioner.currentLevelComplete != 0 && sceneTransitioner.currentLevelComplete % 5 == 0)
            {
                nextScenePath = safezoneScenePath;
            }
            else
            {
                nextScenePath = dungeonScenePath;
            }

            sceneTransitioner.StartTransition(nextScenePath);
            

        }
    }
}



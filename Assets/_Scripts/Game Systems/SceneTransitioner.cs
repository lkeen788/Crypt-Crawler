using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SceneTransitioner : MonoBehaviour
{

    public int currentLevelComplete;
    public string safezoneScenePath;
    public string dungeonScenePath;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //currentLevelComplete = 0;
    }

    public void StartTransition(string scenePath)
    {
        //SaveSystem.Save("scene");
        StartCoroutine(LoadSceneAndExecute(scenePath));
    }


    public IEnumerator LoadSceneAndExecute(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // do thing here
        if(currentLevelComplete == 5)
        {
            currentLevelComplete = 0;
        }
        else
        {
            currentLevelComplete++;
        }

        DoSomethingAfterLoad();
    }
    private void DoSomethingAfterLoad()
    {
        SaveSystem.Save("scene");
        SaveSystem.Load();
    }

    public void Save(ref DugeonLevelData data)
    {
        data.currentLevelComplete = currentLevelComplete;
    }


    public void Load(DugeonLevelData data)
    {
        currentLevelComplete = data.currentLevelComplete;
    }
}

[System.Serializable]
public struct DugeonLevelData
{
    public int currentLevelComplete;
}

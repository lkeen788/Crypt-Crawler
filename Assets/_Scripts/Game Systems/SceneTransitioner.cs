using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using SmallHedge.SoundManager;

public class SceneTransitioner : MonoBehaviour
{
    public static SceneTransitioner Instance {get; private set;}

    public int currentLevelComplete;
    public string safezoneScenePath;
    public string dungeonScenePath;

    void Awake()
    {
        //Singleton
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioSource soundManagerAudioSource = FindAnyObjectByType<SoundManager>().GetComponent<AudioSource>();

        if(SceneManager.GetActiveScene().name.Contains("Dev Testing"))
        {
            SoundManager.PlaySound(SoundType.FORESTMUSIC, soundManagerAudioSource, .05f, 1.0f, true);
        }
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
        //SaveSystem.Save("scene");
        //SaveSystem.Load();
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

using UnityEngine;
using System.IO;

public class SaveSystem
{
    private static SaveData _saveData = new SaveData();

    private GameObject playerObj = GameObject.FindGameObjectWithTag("Player");


    [System.Serializable]
    public struct SaveData
    {
        //public PlayerInventoryData playerInventoryData;
        public PlayerStatsData playerStatsData;
        public DugeonLevelData dugeonLevelData;

        public PlayerWepaonData wepaonData;
    }

    public static string SaveFileName()
    {
        string saveFile = Application.persistentDataPath + "/save" + ".save";
        return saveFile;
    }

    public static void Save(string saveType)
    {
        HandleSaveData(saveType);

        //this makes the json more readable with spacing
        File.WriteAllText(SaveFileName(), JsonUtility.ToJson(_saveData, true));
    }

    private static void HandleSaveData(string saveType)
    {
        switch (saveType)
        {
            case "stats":
                GameObject.FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>().Save(ref _saveData.playerStatsData);
                GameObject.FindAnyObjectByType<PlayerAttackController>().GetComponent<PlayerAttackController>().Save(ref _saveData.wepaonData);
                break;
            case "scene":
                GameObject.FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>().Save(ref _saveData.dugeonLevelData);
                break;
            default:
                GameObject.FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>().Save(ref _saveData.playerStatsData);
                GameObject.FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>().Save(ref _saveData.dugeonLevelData);
                GameObject.FindAnyObjectByType<PlayerAttackController>().GetComponent<PlayerAttackController>().Save(ref _saveData.wepaonData);
                break;

        }
        //GameObject.FindAnyObjectByType<PlayerInventory>().GetComponent<PlayerInventory>().Save(ref _saveData.playerInventoryData);
        //GameObject.FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>().Save(ref _saveData.playerStatsData);
        //GameObject.FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>().Save(ref _saveData.dugeonLevelData);

    }

    public static void Load()
    {
        string saveContent = File.ReadAllText(SaveFileName());
        _saveData = JsonUtility.FromJson<SaveData>(saveContent);
        HandleLoadData();

    }

    private static void HandleLoadData()
    {
        //GameObject.FindAnyObjectByType<PlayerInventory>().GetComponent<PlayerInventory>().Load(_saveData.playerInventoryData);
        GameObject.FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>().Load(_saveData.playerStatsData);
        GameObject.FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>().Load(_saveData.dugeonLevelData);
        GameObject.FindAnyObjectByType<PlayerAttackController>().GetComponent<PlayerAttackController>().Load(_saveData.wepaonData);

    }
}

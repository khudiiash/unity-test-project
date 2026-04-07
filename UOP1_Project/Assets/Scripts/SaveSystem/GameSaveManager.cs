using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;

public class GameSaveManager : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private WorldStateSO worldState;
    [SerializeField] private QuestDatabaseSO questDatabase;

    private string SavePath => Application.persistentDataPath + "/save.dat";

    public void SaveGame()
    {
        SaveData data = new SaveData();

        data.playerHealth = playerData.currentHealth;
        data.playerPosition = new float[3]
        {
            playerData.lastPosition.x,
            playerData.lastPosition.y,
            playerData.lastPosition.z
        };

        data.playerLevel = playerData.level;
        data.experience = playerData.experience;

        data.questStates = new Dictionary<string, bool>();
        foreach (var quest in questDatabase.quests)
        {
            data.questStates.Add(quest.questId, quest.isCompleted);
        }

        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(SavePath);
        bf.Serialize(file, data);
        file.Close();

        Debug.Log("Game saved successfully!");
    }

    public void LoadGame()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("No save file found");
            return;
        }

        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Open(SavePath, FileMode.Open);
        SaveData data = (SaveData)bf.Deserialize(file);
        file.Close();

        playerData.currentHealth = data.playerHealth;
        playerData.lastPosition = new Vector3(
            data.playerPosition[0],
            data.playerPosition[1],
            data.playerPosition[2]
        );
        playerData.level = data.playerLevel;
        playerData.experience = data.experience;

        foreach (var kvp in data.questStates)
        {
            var quest = questDatabase.quests.Find(q => q.questId == kvp.Key);
            if (quest != null)
                quest.isCompleted = kvp.Value;
        }

        Debug.Log("Game loaded successfully!");
    }

    private float _autoSaveTimer = 0f;
    [SerializeField] private float autoSaveInterval = 300f;

    private void Update()
    {
        _autoSaveTimer += Time.deltaTime;
        if (_autoSaveTimer >= autoSaveInterval)
        {
            _autoSaveTimer = 0f;
            SaveGame();
        }
    }
}

[System.Serializable]
public class SaveData
{
    public int playerHealth;
    public float[] playerPosition;
    public int playerLevel;
    public int experience;
    public Dictionary<string, bool> questStates;
}

[CreateAssetMenu(fileName = "WorldState", menuName = "Game/World State")]
public class WorldStateSO : ScriptableObject
{
}

[CreateAssetMenu(fileName = "QuestDatabase", menuName = "Game/Quest Database")]
public class QuestDatabaseSO : ScriptableObject
{
    public List<QuestData> quests = new List<QuestData>();
}

[System.Serializable]
public class QuestData
{
    public string questId;
    public bool isCompleted;
}

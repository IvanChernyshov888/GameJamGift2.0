using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class BuildingSaveData
{
    public string buildingID;
    public Vector3 position;
}

[System.Serializable]
public class GameSaveData
{
    public int gold;
    public List<BuildingSaveData> buildings = new List<BuildingSaveData>();
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    [Header("Ссылки")]
    [SerializeField] private PlacementSystem2D placementSystem;
    [SerializeField] private List<BuildingData> allBuildingsDatabase; // Все доступные здания в игре

    private List<BuildingSaveData> activeBuildingsData = new List<BuildingSaveData>();
    private List<GameObject> spawnedObjects = new List<GameObject>();
    private string saveFilePath;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        saveFilePath = Path.Combine(Application.persistentDataPath, "city_save.json");
    }

    private void Start()
    {
        LoadGame(); // Автозагрузка при старте
    }

    public void RegisterBuilding(string id, Vector3 pos, GameObject obj)
    {
        activeBuildingsData.Add(new BuildingSaveData { buildingID = id, position = pos });
        spawnedObjects.Add(obj);
    }

    // Привяжите этот метод к кнопке "Сохранить" (или вызывайте в OnApplicationQuit)
    public void SaveGame()
    {
        GameSaveData data = new GameSaveData
        {
            gold = ResourceManager.Instance.currentGold,
            buildings = activeBuildingsData
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
        Debug.Log($"Игра сохранена в: {saveFilePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath)) return;

        // Очищаем старые здания перед загрузкой
        foreach (var obj in spawnedObjects) Destroy(obj);
        spawnedObjects.Clear();
        activeBuildingsData.Clear();

        string json = File.ReadAllText(saveFilePath);
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

        // Восстанавливаем золото
        ResourceManager.Instance.currentGold = data.gold;

        // Восстанавливаем здания по их ID
        foreach (var savedBld in data.buildings)
        {
            BuildingData bldData = allBuildingsDatabase.Find(b => b.buildingID == savedBld.buildingID);
            if (bldData != null)
            {
                placementSystem.PlaceBuilding(bldData, savedBld.position);
            }
        }
    }
}

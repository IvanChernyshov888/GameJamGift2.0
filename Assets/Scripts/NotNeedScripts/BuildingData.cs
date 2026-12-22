using UnityEngine;

[CreateAssetMenu(fileName = "NewBuilding", menuName = "Building System/2D Building Data")]
public class BuildingData : ScriptableObject
{
    public string buildingID;     
    public string buildingName;
    public int cost;
    public GameObject prefab; 
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TreeChopper : MonoBehaviour
{
    public Tilemap objectsTilemap;
    public GameManagerOMG omg;
    public int hitsToChop = 3; 

    
    private Dictionary<Vector3Int, int> treeHealth = new Dictionary<Vector3Int, int>();

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ChopTree();
        }
    }

    void ChopTree()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector3Int cellPosition = objectsTilemap.WorldToCell(mouseWorldPos);

        
        if (!objectsTilemap.HasTile(cellPosition)) return;

        
        if (!treeHealth.ContainsKey(cellPosition))
        {
            treeHealth[cellPosition] = hitsToChop;
        }

        
        treeHealth[cellPosition]--;

        if (treeHealth[cellPosition] > 0)
        {
            
        }
        else
        {
            
            objectsTilemap.SetTile(cellPosition, null);
            treeHealth.Remove(cellPosition);
            omg.money += 3f;
            
        }
    }
}
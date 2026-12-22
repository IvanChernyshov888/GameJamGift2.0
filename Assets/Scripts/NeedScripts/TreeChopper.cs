using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TreeChopper : MonoBehaviour
{
    public Tilemap objectsTilemap;
    public GameManagerOMG omg;
    public int hitsToChop = 3; 
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clickClip;

    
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

    Vector3Int clickedCell = objectsTilemap.WorldToCell(mouseWorldPos);
    Vector3Int targetCell = clickedCell;
    bool found = false;

    for (int y = -3; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            Vector3Int checkCell = clickedCell + new Vector3Int(x, y, 0);
            Sprite sprite = objectsTilemap.GetSprite(checkCell);

            if (sprite != null)
            {
                
                Vector3 tileWorldPos = objectsTilemap.CellToWorld(checkCell) + objectsTilemap.tileAnchor;
                
                
                Bounds worldSpriteBounds = new Bounds(
                    tileWorldPos + sprite.bounds.center,
                    sprite.bounds.size
                );

                
                Vector3 checkPoint = new Vector3(mouseWorldPos.x, mouseWorldPos.y, worldSpriteBounds.center.z);

                if (worldSpriteBounds.Contains(checkPoint))
                {
                    targetCell = checkCell;
                    found = true;
                    break;
                }
            }
        }
        if (found) break;
    }

    if (source != null && clickClip != null)
        {
            source.PlayOneShot(clickClip);
        }

    if (!found) return;

    
    if (!treeHealth.ContainsKey(targetCell))
    {
        treeHealth[targetCell] = hitsToChop;
    }

    treeHealth[targetCell]--;

    if (treeHealth[targetCell] <= 0)
    {
        objectsTilemap.SetTile(targetCell, null);
        treeHealth.Remove(targetCell);
        omg.money += 3f;
    }
}
}
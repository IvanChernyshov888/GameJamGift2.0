using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapSystem : MonoBehaviour
{
    public Tilemap tilemap;
    public GameObject house;
    bool isReadyBuild = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            Vector3 mouseWorldpos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldpos.z = 0f;
            Vector3Int cellpos = tilemap.WorldToCell(mouseWorldpos);
            Debug.Log(cellpos);
            if (isReadyBuild)
            {
                Instantiate(house, mouseWorldpos, transform.rotation);
            }
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

public class PlacementSystem2D : MonoBehaviour
{
    [Header("Сетка и слои")]
    [SerializeField] private Grid isometricGrid;       // Объект Grid со сцены
    [SerializeField] private LayerMask obstacleLayer;  // Слой построенных зданий

    [Header("Цвета предпросмотра")]
    [SerializeField] private Color validColor = new Color(0, 1, 0, 0.5f);
    [SerializeField] private Color invalidColor = new Color(1, 0, 0, 0.5f);

    private BuildingData currentBuilding;
    private GameObject previewObject;
    private SpriteRenderer[] previewRenderers;
    private Camera mainCamera;

    private void Start() => mainCamera = Camera.main;

    private void Update()
    {
        if (currentBuilding == null) return;

        // Игнорируем клики, если курсор наведен на кнопки UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        UpdatePreviewPosition();

        if (Input.GetMouseButtonDown(0))
            TryPlaceBuilding();
        else if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            CancelPlacement();
    }

    public void StartPlacement(BuildingData building)
    {
        if (!ResourceManager.Instance.CanAfford(building.cost)) return;

        CancelPlacement();
        currentBuilding = building;

        // Создаем копию префаба, но отключаем ему коллайдеры для режима предпросмотра
        previewObject = Instantiate(building.prefab);
        foreach (var col in previewObject.GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        previewRenderers = previewObject.GetComponentsInChildren<SpriteRenderer>();
    }

    private void UpdatePreviewPosition()
    {
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // Магия изометрии: переводим позицию мыши в координату клетки, а затем в центр этой клетки
        Vector3Int cellPos = isometricGrid.WorldToCell(mouseWorldPos);
        Vector3 snappedPos = isometricGrid.GetCellCenterWorld(cellPos);
        snappedPos.z = 0f;

        previewObject.transform.position = snappedPos;

        bool canPlace = IsPositionValid(snappedPos);
        foreach (var rend in previewRenderers)
            rend.color = canPlace ? validColor : invalidColor;
    }

    private bool IsPositionValid(Vector2 position)
    {
        // Проверяем точку в центре клетки на наличие других зданий
        Collider2D hit = Physics2D.OverlapPoint(position, obstacleLayer);
        return hit == null;
    }

    private void TryPlaceBuilding()
    {
        Vector3 pos = previewObject.transform.position;

        if (IsPositionValid(pos) && ResourceManager.Instance.TrySpendGold(currentBuilding.cost))
        {
            PlaceBuilding(currentBuilding, pos);
            CancelPlacement();
        }
    }

    // Отдельный публичный метод, чтобы его мог вызывать и игрок, и система загрузки
    public void PlaceBuilding(BuildingData data, Vector3 position)
    {
        GameObject placed = Instantiate(data.prefab, position, Quaternion.identity);
        
        // Регистрируем здание в системе сохранений
        SaveSystem.Instance.RegisterBuilding(data.buildingID, position, placed);
    }

    public void CancelPlacement()
    {
        currentBuilding = null;
        if (previewObject != null) Destroy(previewObject);
    }
}

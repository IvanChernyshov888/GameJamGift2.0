using UnityEngine;
using System;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }
    
    public int currentGold = 500;
    public event Action<int> OnGoldChanged; // Событие для обновления UI

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public bool CanAfford(int amount) => currentGold >= amount;

    public bool TrySpendGold(int amount)
    {
        if (!CanAfford(amount)) return false;
        
        currentGold -= amount;
        OnGoldChanged?.Invoke(currentGold);
        return true;
    }
}

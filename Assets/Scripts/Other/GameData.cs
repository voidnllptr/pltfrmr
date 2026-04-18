using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Game Data")]
public class GameData : ScriptableObject
{
    [Header("Counter")]
    public float initialTime = 600f;
    public float timeReductionPercent = 0.1f;

    [Header("Coin Flip")]
    [Range(0, 100)]
    public int successChance = 50;
    [Range(0, 100)]
    public int criticalFailChance = 10;

    [Header("Collectibles")]
    public int itemsToCollect = 5;

    private float currentTime;
    private int currentLevel;

    public float CurrentTime
    {
        get => currentTime;
        set => currentTime = value;
    }

    public int CurrentLevel
    {
        get => currentLevel;
        set => currentLevel = value;
    }

    public void ResetData()
    {
        currentTime = initialTime;
        currentLevel = 1;
    }

    public void ReduceTime()
    {
        currentTime -= currentTime * timeReductionPercent;
        Debug.Log($"Seconds left: {currentTime:F1}");
    }
}
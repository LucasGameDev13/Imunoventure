using System;
using UnityEngine;

public class PlayerNPCTalkTrackerController : MonoBehaviour
{
    public static PlayerNPCTalkTrackerController Instance { get; private set; }

    [SerializeField] private int totalNPCs = 3;

    public event Action<int, int> OnTalkedCountChanged;

    public int TalkedCount { get; private set; }
    public int TotalNPCs => totalNPCs;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void AddTalkedNPC()
    {
        TalkedCount = Mathf.Min(TalkedCount + 1, totalNPCs);
        OnTalkedCountChanged?.Invoke(TalkedCount, totalNPCs);
    }
}

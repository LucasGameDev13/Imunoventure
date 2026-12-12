using System;
using UnityEngine;

public class GameProgressController : MonoBehaviour
{
    [SerializeField] private bool enableAllStages = false;

    // A posição na lista define quando cada fase é liberada.
    private static readonly SceneType[] stageOrder =
    {
        SceneType.GameplaySceneThird,       // Level 1
        SceneType.GameplaySceneFourth,      // Level 2
        SceneType.GameplaySceneFifth,       // Level 3
        SceneType.GameplaySceneBossFight    // Boss
    };

    // Avisa quantas fases estão liberadas.
    public event Action<int> OnProgressChanged;

    public int UnlockedCount { get; private set; } = 1;

    public bool IsStageUnlocked(int stageIndex) => stageIndex < UnlockedCount;

    private void Awake()
    {
        ApplyDebugUnlockIfEnabled();
    }

    // Chamado quando o player vence uma fase: libera a próxima.
    public void CompleteStage(SceneType scene)
    {
        int index = Array.IndexOf(stageOrder, scene);

        if (index < 0)
        {
            Debug.LogWarning($"[GameProgressController] Cena {scene} não encontrada na lista de estágios!");
            return;
        }

        int newUnlockedCount = Mathf.Min(index + 2, stageOrder.Length);

        TryUpdateUnlockedCount(newUnlockedCount);
    }

    private void ApplyDebugUnlockIfEnabled()
    {
        if (enableAllStages)
        {
            UnlockAllStages();
        }
    }

    private void UnlockAllStages()
    {
        TryUpdateUnlockedCount(stageOrder.Length);
    }

    private void TryUpdateUnlockedCount(int newUnlockedCount)
    {
        if (newUnlockedCount > UnlockedCount)
        {
            UnlockedCount = newUnlockedCount;
            Debug.Log($"[GameProgressController] Progresso atualizado! Novas fases liberadas até o índice: {UnlockedCount - 1}");
            OnProgressChanged?.Invoke(UnlockedCount);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

public enum DialogueSpeaker { NPC, Player }

[System.Serializable]
public struct DialogueLine
{
    public DialogueSpeaker speaker;
    [TextArea(2, 5)] public string text;
}

[CreateAssetMenu(fileName = "NewNPCData", menuName = "Game/NPC Data")]
public class NPCDataSO : ScriptableObject
{

    [Header("Visual")]
    [SerializeField] private Sprite npcImage;

    [Header("Dialogue")]
    [SerializeField] private DialogueLine[] lines;


    public Sprite NpcImage => npcImage;
    public IReadOnlyList<DialogueLine> Lines => lines;
}
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCInteractableController : EntityInteraction
{
    [Header("Data")]
    [SerializeField] private NPCDataSO npcData;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;   // NPC_Dialogue
    [SerializeField] private TMP_Text dialogueText;      // NPC_Dialogue_Text
    [SerializeField] private Image npcPortrait;          // NPC_Dialogue_NPC_IMG
    [SerializeField] private Image playerPortrait;       // NPC_Dialogue_Player_IMG

    [Header("Portrait Colors")]
    [SerializeField] private Color speakingColor = Color.white;
    [SerializeField] private Color silentColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private bool hasAlreadySpoken;

    private int currentLine;

    protected override bool CloseOnExit => true;

    public override void ApplyInteraction(bool inputInteraction)
    {
        if (!inputInteraction) return;

        if (npcData.Lines.Count == 0) return;

        if (!isActive)
        {
            isActive = true;
            OnInteract();
            return;
        }

        currentLine++;

        if (currentLine >= npcData.Lines.Count)
        {
            isActive = false;
            OffInteract();
            RegisterConversationFinished();
            return;
        }

        ShowLine(currentLine);
    }

    private void RegisterConversationFinished()
    {
        if (hasAlreadySpoken) return;
        hasAlreadySpoken = true;
        PlayerNPCTalkTrackerController.Instance?.AddTalkedNPC();
    }

    protected override void OnInteract()
    {
        currentLine = 0;
        npcPortrait.sprite = npcData.NpcImage;
        dialoguePanel.SetActive(true);
        ShowLine(currentLine);
    }

    protected override void OffInteract()
    {
        currentLine = 0;
        dialoguePanel.SetActive(false);
    }

    private void ShowLine(int index)
    {
        DialogueLine line = npcData.Lines[index];
        bool npcIsSpeaking = line.speaker == DialogueSpeaker.NPC;

        dialogueText.text = line.text;

        npcPortrait.color = npcIsSpeaking ? speakingColor : silentColor;
        playerPortrait.color = npcIsSpeaking ? silentColor : speakingColor;
    }
}

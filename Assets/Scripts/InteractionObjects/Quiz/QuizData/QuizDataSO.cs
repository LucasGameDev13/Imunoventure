using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuizData", menuName = "Game/Quiz Data")]
public class QuizDataSO : ScriptableObject
{
    [Header("Visual")]
    [SerializeField] private Sprite npcImage;

    [Header("Introdução (opcional)")]
    [SerializeField] private DialogueLine[] introLines;

    [Header("Pergunta")]
    [SerializeField, TextArea(2, 5)] private string question;
    [SerializeField] private string[] answers = new string[4];
    [SerializeField] private int correctIndex;

    [Header("Respostas do NPC")]
    [SerializeField, TextArea(2, 5)] private string[] wrongFeedbacks = new string[4];
    [SerializeField] private DialogueLine[] successLines;
    [SerializeField, TextArea(2, 5)] private string summaryText; // fala quando o player volta a conversar

    public Sprite NpcImage => npcImage;
    public IReadOnlyList<DialogueLine> IntroLines => introLines;
    public string Question => question;
    public IReadOnlyList<string> Answers => answers;
    public int CorrectIndex => correctIndex;
    public IReadOnlyList<string> WrongFeedbacks => wrongFeedbacks;
    public IReadOnlyList<DialogueLine> SuccessLines => successLines;
    public string SummaryText => summaryText;

    private void OnValidate()
    {
        // Evita índice da resposta certa apontando pra uma alternativa que não existe
        if (answers != null) correctIndex = Mathf.Clamp(correctIndex, 0, Mathf.Max(0, answers.Length - 1));
    }
}
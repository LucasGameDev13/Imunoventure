using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuizNPCController : EntityInteraction
{
    private enum Step { Intro, Question, WrongFeedback, Success, Summary }

    [Header("Data")]
    [SerializeField] private QuizDataSO quizData;

    [Header("Porta")]
    [SerializeField] private DoorInteractableController door;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Image npcPortrait;
    [SerializeField] private Image playerPortrait;

    [Header("Answers UI")]
    [SerializeField] private Button[] answerButtons; // filhos do dialoguePanel

    [Header("Portrait Colors")]
    [SerializeField] private Color speakingColor = Color.white;
    [SerializeField] private Color silentColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private Step step;
    private int currentLine;
    private bool solved;

    protected override bool CloseOnExit => true;

    protected override void Awake()
    {
        base.Awake();

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i; // captura para o lambda
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }

        SetAnswersVisible(false);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        foreach (Button button in answerButtons)
        {
            if (button != null) button.onClick.RemoveAllListeners();
        }
    }

    public override void ApplyInteraction(bool inputInteraction)
    {
        if (!inputInteraction) return;

        if (!isActive)
        {
            isActive = true;
            OnInteract();
            return;
        }

        switch (step)
        {
            case Step.Intro: AdvanceLines(quizData.IntroLines, ShowQuestion); break;
            case Step.WrongFeedback: ShowQuestion(); break;
            case Step.Success: AdvanceLines(quizData.SuccessLines, Close); break;
            case Step.Summary: Close(); break;
                // Step.Question: espera o clique em um botão de resposta
        }
    }

    protected override void OnInteract()
    {
        currentLine = 0;
        npcPortrait.sprite = quizData.NpcImage;
        dialoguePanel.SetActive(true);

        if (solved)
        {
            step = Step.Summary;
            ShowText(quizData.SummaryText, DialogueSpeaker.NPC);
            return;
        }

        if (quizData.IntroLines.Count == 0)
        {
            ShowQuestion();
            return;
        }

        step = Step.Intro;
        ShowLine(quizData.IntroLines[0]);
    }

    protected override void OffInteract()
    {
        currentLine = 0;
        SetAnswersVisible(false);
        dialoguePanel.SetActive(false);
    }

    private void Close()
    {
        isActive = false;
        OffInteract();
    }

    private void ShowQuestion()
    {
        step = Step.Question;
        ShowText(quizData.Question, DialogueSpeaker.NPC);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            bool hasAnswer = i < quizData.Answers.Count;
            answerButtons[i].gameObject.SetActive(hasAnswer);

            if (hasAnswer)
            {
                answerButtons[i].GetComponentInChildren<TMP_Text>().text = quizData.Answers[i];
            }
        }

        // Permite escolher com teclado/controle (setas + submit)
        EventSystem.current?.SetSelectedGameObject(answerButtons[0].gameObject);
    }

    private void OnAnswerSelected(int index)
    {
        if (step != Step.Question) return;

        SetAnswersVisible(false);

        if (index == quizData.CorrectIndex)
        {
            solved = true;
            door.SetOpen(true);

            step = Step.Success;
            currentLine = 0;

            if (quizData.SuccessLines.Count == 0) { Close(); return; }

            ShowLine(quizData.SuccessLines[0]);
        }
        else
        {
            step = Step.WrongFeedback;
            string feedback = (index >= 0 && index < quizData.WrongFeedbacks.Count)
            ? quizData.WrongFeedbacks[index]
            : "Não me parece ser isso.";
            ShowText(feedback, DialogueSpeaker.NPC);
        }
    }

    private void SetAnswersVisible(bool visible)
    {
        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(visible);
        }
    }

    private void AdvanceLines(IReadOnlyList<DialogueLine> lines, Action onEnd)
    {
        currentLine++;

        if (currentLine >= lines.Count)
        {
            onEnd();
            return;
        }

        ShowLine(lines[currentLine]);
    }

    private void ShowLine(DialogueLine line) => ShowText(line.text, line.speaker);

    private void ShowText(string text, DialogueSpeaker speaker)
    {
        bool npcIsSpeaking = speaker == DialogueSpeaker.NPC;

        dialogueText.text = text;
        npcPortrait.color = npcIsSpeaking ? speakingColor : silentColor;
        playerPortrait.color = npcIsSpeaking ? silentColor : speakingColor;
    }
}
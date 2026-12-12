using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum ButtonType
{
    None,
    Home,
    Play,
    PlayGame,
    PlayQuiz,
    Level_1,
    Level_2,
    Level_3,
    Pause,
    Configuration,
    Back,
    Exit,
    Restart,
    Level_Boss,
    Controls,
    Team
}

public class ButtonController : MonoBehaviour, IButton, IPointerEnterHandler, IPointerExitHandler
{
    private GameManagerController gameManagerController;

    [Header("Button Settings")]
    [SerializeField] private ButtonType buttonType;
    [SerializeField] private string buttonName;
    [SerializeField] private Color hoverButtonTextColor = Color.yellow;

    private Button button;
    private Button ButtonComponent
    {
        get
        {
            if (button == null)
                button = GetComponent<Button>();
            return button;
        }
    }


    private Color buttonTextColorDefault;
    private TextMeshProUGUI buttonNameText;


    public ButtonType Type => buttonType;

    private void Awake()
    {
        gameManagerController = GetComponentInParent<GameManagerController>();

        if (buttonNameText == null) buttonNameText = GetComponentInChildren<TextMeshProUGUI>(true);

        buttonTextColorDefault = buttonNameText.color;
    }

    private void OnDisable()
    {
        if (buttonNameText != null)
            buttonNameText.color = buttonTextColorDefault;
    }

    public void AddListener(UnityAction callback)
    {
        ButtonComponent.onClick.AddListener(callback);
        ButtonComponent.onClick.AddListener(PlayClickSound);
    }

    public void RemoveListener(UnityAction callback)
    {
        ButtonComponent.onClick.RemoveListener(callback);
        ButtonComponent.onClick.RemoveListener(PlayClickSound);
    }

    public void SetInteractable(bool value)
    {
        ButtonComponent.interactable = value;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!ButtonComponent.interactable) return;
        gameManagerController.AudioControl.PlayButtonEntryAudio();
        buttonNameText.color = hoverButtonTextColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    { 
        gameManagerController.AudioControl.StopPlayButtonEntryAudio();
        buttonNameText.color = buttonTextColorDefault;
    }

    private void PlayClickSound()
    {
        gameManagerController.AudioControl.PlayButtonClickAudio();
    }

    private void OnValidate()
    {
        gameObject.name = buttonName+"_btn";
        buttonNameText = GetComponentInChildren<TextMeshProUGUI>(true);
        buttonNameText.text = buttonName;
    }

}

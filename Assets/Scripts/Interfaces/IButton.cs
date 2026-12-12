using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public interface IButton 
{
    public ButtonType Type { get; }
    public void AddListener(UnityAction callback);
    public void RemoveListener(UnityAction callback);
    public void OnPointerEnter(PointerEventData eventData);
    public void OnPointerExit(PointerEventData eventData);
}

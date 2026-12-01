using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class PopupManager : MonoBehaviour
{
    public static PopupManager Instance { get; private set; }

    public event Action PopupOpened;
    public event Action PopupClosed;

    [SerializeField] private GameObject _popupPanel;
    [SerializeField] private TMP_Text _popupText;
    [SerializeField] private Button _closeButton;

    private Stack<string> _popupMessages = new();

    void Awake()
    {
        Instance = this;
    }

    public void ShowPopup(string message)
    {
        _popupMessages.Push(message);
        _popupText.text = _popupMessages.Peek();
        
        PopupOpened?.Invoke();
        _popupPanel.SetActive(true);

    }

    public void ClosePopup()
    {
        _popupMessages.Pop();
        if (_popupMessages.Count > 0) {
            _popupText.text = _popupMessages.Peek();

            PopupOpened?.Invoke();
            return;
        }

        PopupClosed?.Invoke();
        _popupPanel.SetActive(false);

    }
}

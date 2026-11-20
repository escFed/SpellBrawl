using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;
using TMPro;

public class CharacterSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject gridContainer;
    [SerializeField] private Image selectImage;
    [SerializeField] private TextMeshProUGUI selectText;
    [SerializeField] private Transform selectGrid;
    [SerializeField] private GameObject characterButtonPrefab;
    [SerializeField] private GameObject cardsPanel;
    [SerializeField] private MenuManager menuManager;

    private PlayerSlot selectingSlot = PlayerSlot.PlayerOne;
    private bool buttonsCreated;
    private bool trainingRoomQueued;
    private IDisposable buttonPressListener;
    private InputDevice lastPressedDevice;

    public PlayerSlot SelectingSlot => selectingSlot;

    private void Start()
    {
        CreateCharacterButtons();
    }

    private void OnEnable()
    {
        buttonPressListener = InputSystem.onAnyButtonPress.Call(control => lastPressedDevice = control.device);
    }

    private void OnDisable()
    {
        buttonPressListener?.Dispose();
        buttonPressListener = null;
        lastPressedDevice = null;
    }

    public void BeginSelection()
    {
        CreateCharacterButtons();
        selectingSlot = PlayerSlot.PlayerOne;
        trainingRoomQueued = false;
        lastPressedDevice = null;
        if (SelectionManager.Instance != null &&
            SelectionManager.Instance.matchMode == MatchMode.PlayerVsPlayer &&
            !SelectionManager.Instance.isTrainingMode)
            SelectionManager.Instance.ClearControlDevices();

        if (gridContainer != null)
            gridContainer.SetActive(true);

        if (cardsPanel != null)
            cardsPanel.SetActive(false);

        if (selectImage != null && selectImage.gameObject != gridContainer)
            selectImage.sprite = null;

        RefreshText();
    }

    private void CreateCharacterButtons()
    {
        if (buttonsCreated)
            return;

        if (SelectionManager.Instance == null || SelectionManager.Instance.characterDb == null)
        {
            Debug.LogError("[CharacterSelectUI] SelectionManager needs a CharacterDatabase.", this);
            return;
        }

        CharacterDatabase db = SelectionManager.Instance.characterDb;

        for (int i = 0; i < db.CharacterCount; i++)
        {
            GameObject button = Instantiate(characterButtonPrefab, selectGrid);
            CharacterStats stats = db.GetCharacter(i);

            button.GetComponent<CharacterSlotButton>().Setup(i, stats, this);
        }

        buttonsCreated = true;
    }

    public void ShowCharacterPreview(Sprite icon, string name, int index)
    {
        if (trainingRoomQueued)
            return;

        SelectionManager selection = SelectionManager.Instance;
        if (selection == null)
            return;

        if (selection.matchMode == MatchMode.PlayerVsPlayer && !selection.isTrainingMode &&
            !selection.TrySetControlDevice(selectingSlot, lastPressedDevice))
        {
            if (selectText != null)
                selectText.text = lastPressedDevice == null ? "USE A GAMEPAD OR KEYBOARD TO SELECT" : "CONTROL IN USE - CHOOSE ANOTHER";
            return;
        }

        lastPressedDevice = null;

        if (selectImage != null && selectImage.gameObject != gridContainer)
            selectImage.sprite = icon;

        selection.SetSelectedCharacter(selectingSlot, index);

        float announcementSeconds = 0f;
        if (menuManager != null &&
            string.Equals(name, "Amiro", System.StringComparison.OrdinalIgnoreCase))
            announcementSeconds = menuManager.PlayAmiroAnnouncement();

        if (selection.isTrainingMode)
        {
            trainingRoomQueued = true;
            if (menuManager != null)
                menuManager.GoToTrainingRoomAfter(announcementSeconds);
            return;
        }

        if (selectingSlot == PlayerSlot.PlayerOne)
        {
            selectingSlot = PlayerSlot.PlayerTwo;
            RefreshText();
            UIFocus.SelectFirst(gridContainer);
            return;
        }

        if (menuManager != null)
            menuManager.HandleCharacterSelectionComplete();
    }

    public void ResetSelection()
    {
        // Limpia la imagen y el texto
        if (selectImage != null) selectImage.sprite = null;
        if (selectText != null) selectText.text = "";

        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.p1SelectedIndex = -1;
            SelectionManager.Instance.p2SelectedIndex = -1;
            SelectionManager.Instance.ClearControlDevices();
        }

        selectingSlot = PlayerSlot.PlayerOne;
        RefreshText();
    }

    private void RefreshText()
    {
        if (selectText == null)
            return;

        SelectionManager selection = SelectionManager.Instance;
        bool isAI = selection != null && !selection.isTrainingMode && selection.GetControlMode(selectingSlot) == PlayerMode.AI;
        if (isAI)
            selectText.text = "CPU SELECT";
        else if (selection != null && selection.matchMode == MatchMode.PlayerVsPlayer && !selection.isTrainingMode)
            selectText.text = selectingSlot == PlayerSlot.PlayerOne ? "P1 SELECT" : $"P2 SELECT - P1: {ControlLabel(selection.GetControlDevice(PlayerSlot.PlayerOne))}";
        else
            selectText.text = "PLAYER SELECT";
    }

    private static string ControlLabel(InputDevice device)
    {
        if (device is Gamepad pad)
        {
            for (int i = 0; i < Gamepad.all.Count; i++)
                if (Gamepad.all[i] == pad)
                    return $"GAMEPAD {i + 1}";

            return "GAMEPAD";
        }

        return "KEYBOARD";
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance;

    public MatchMode matchMode = MatchMode.PlayerVsAI;
    public int p1SelectedIndex;
    public int p2SelectedIndex = 1;
    [HideInInspector]
    public bool isVsAI = true;
    public bool isTrainingMode;

    public CharacterDatabase characterDb;
    [SerializeField] private MatchRules matchRules = new MatchRules();
    private InputDevice p1ControlDevice;
    private InputDevice p2ControlDevice;

    public MatchRules Rules
    {
        get
        {
            if (matchRules == null)
                matchRules = new MatchRules();
            return matchRules;
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Rules.Normalize();
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    private void OnValidate()
    {
        Rules.Normalize();
    }

    public void BeginMatchSetup(MatchMode mode)
    {
        matchMode = mode;
        isVsAI = mode == MatchMode.PlayerVsAI;
        isTrainingMode = false;
        p1SelectedIndex = -1;
        p2SelectedIndex = -1;
        ClearControlDevices();
    }

    public void ClearControlDevices()
    {
        p1ControlDevice = null;
        p2ControlDevice = null;
    }

    public bool TrySetControlDevice(PlayerSlot slot, InputDevice device)
    {
        if (device is Mouse)
            device = Keyboard.current;

        if (device == null || !device.added || (device is not Gamepad && device is not Keyboard))
            return false;

        InputDevice other = GetControlDevice(slot == PlayerSlot.PlayerOne
            ? PlayerSlot.PlayerTwo : PlayerSlot.PlayerOne);
        if (device == other)
            return false;

        if (slot == PlayerSlot.PlayerOne)
            p1ControlDevice = device;
        else
            p2ControlDevice = device;

        return true;
    }

    public InputDevice GetControlDevice(PlayerSlot slot)
    {
        return slot == PlayerSlot.PlayerOne ? p1ControlDevice : p2ControlDevice;
    }

    public void SetSelectedCharacter(PlayerSlot slot, int characterIndex)
    {
        if (slot == PlayerSlot.PlayerOne)
            p1SelectedIndex = characterIndex;
        else
            p2SelectedIndex = characterIndex;
    }

    public int GetSelectedCharacter(PlayerSlot slot)
    {
        return slot == PlayerSlot.PlayerOne ? p1SelectedIndex : p2SelectedIndex;
    }

    public PlayerMode GetControlMode(PlayerSlot slot)
    {
        return ModeRules.GetControlMode(matchMode, slot);
    }

    public string GetDisplayName(PlayerSlot slot)
    {
        return ModeRules.GetDisplayName(matchMode, slot);
    }
}

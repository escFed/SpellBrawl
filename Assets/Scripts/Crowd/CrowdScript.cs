using UnityEngine;

public class CrowdScript : MonoBehaviour
{
    public float defaultSpeed = 1f;
    public float cheeringSpeed = 2f;
    public float maximumHeight = 0.1f;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip cheeringClip;
    [SerializeField] private AudioClip p1winClip;
    [SerializeField] private AudioClip aiWinClip;

    [HideInInspector] public float currentSpeedFactor;
    private string currentState = "";

    private void Awake()
    {
        currentSpeedFactor = defaultSpeed;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        GameManager gm = GameManager.Instance;
        SelectionManager sel = SelectionManager.Instance;
        if (gm == null || sel == null || sel.matchMode != MatchMode.PlayerVsAI) return;

        string next;
        if (gm.p1Wins >= gm.roundsToWin) next = "P1Won";
        else if (gm.p2Wins >= gm.roundsToWin) next = "AIWon";
        else if (gm.p1Wins > gm.p2Wins) next = "Cheering";
        else next = "Default";

        if (next == currentState) return;   // solo actúa al cambiar de estado
        currentState = next;
        ApplyState(next);
    }

    private void ApplyState(string state)
    {
        switch (state)
        {
            case "Cheering":
                currentSpeedFactor = cheeringSpeed;
                Play(cheeringClip);
                break;
            case "P1Won":
                currentSpeedFactor = cheeringSpeed * 1.5f;
                Play(p1winClip);
                break;
            case "AIWon":
                currentSpeedFactor = defaultSpeed * 0.5f;
                Play(aiWinClip);
                break;
            default:
                currentSpeedFactor = defaultSpeed;
                break;
        }
    }

    private void Play(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
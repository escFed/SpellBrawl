using System.Collections.Generic;
using UnityEngine;

public class CharacterDeck : MonoBehaviour 
{
    private float CardLifetime = 30f; 

    [Header("Configuration")]
    [SerializeField] private DeckRules rules;
    [SerializeField] private CardCatalog catalog;

    private CharacterCoordinator controller;
    private DeckRuntime runtime;
    private HandSlotView[] handSnapshot;

    public int HandSlotCount => runtime != null ? runtime.HandSlotCount : 0;
    public IReadOnlyList<GameObject> MatchDeck { get; private set; }

    public void RefreshUI()
    {
        if (runtime != null)
            PublishState();
    }

    private void Awake()
    {
        controller = GetComponent<CharacterCoordinator>();

        if (rules == null || catalog == null)
        {
            Debug.LogError("[CharacterDeck] DeckRules and CardCatalog are required.", this);
            enabled = false;
            return;
        }

        handSnapshot = new HandSlotView[SelectionManager.Instance != null && !SelectionManager.Instance.isTrainingMode
            ? SelectionManager.Instance.Rules.MaxHandSize
            : rules.MaxHandSize];
    }

    private void Start()
    {
        List<GameObject> deckTemplate = new List<GameObject>(rules.DeckSize);
        IReadOnlyList<GameObject> selectedDeck = GetSelectedDeck();

        if (!DeckBuilder.TryBuild(selectedDeck, catalog, rules.DeckSize, deckTemplate, out int availableCardCount))
        {
            Debug.LogError($"[CharacterDeck] '{name}' needs {rules.DeckSize} unique valid cards but found {availableCardCount}.", this);
            PublishState();
            return;
        }

        MatchRules matchRules = SelectionManager.Instance != null && !SelectionManager.Instance.isTrainingMode
            ? SelectionManager.Instance.Rules
            : null;
        runtime = matchRules != null
            ? new DeckRuntime(rules, deckTemplate, matchRules.InitialHandSize, matchRules.MaxHandSize)
            : new DeckRuntime(rules, deckTemplate);
        MatchDeck = deckTemplate.AsReadOnly();
        ResetDeckForNewRound();
    }

    public ICardable GetCardAt(int handIndex)
    {
        return runtime?.GetCardAt(handIndex);
    }

    public bool IsSlotReady(int handIndex)
    {
        return runtime != null && runtime.IsSlotReady(handIndex, Time.time);
    }

    public CardActions TryUseCardFromHand(int handIndex)
    {
        if (runtime == null)
            return CardActions.DeckUnavailable;

        CardActions status = runtime.GetUseStatus(handIndex, Time.time);
        if (status != CardActions.Success)
            return status;

        ICardable cardData = runtime.GetCardAt(handIndex);
        if (!cardData.CanBeUsed(controller))
            return CardActions.CardConditionFailed;

        GameObject cardPrefab = runtime.ConsumeAndRefill(handIndex, Time.time + rules.DrawnCardCooldown);

        int useId = GameManager.Instance != null
            ? GameManager.Instance.Statistics.RecordCardUsed(controller.PlayerIndex, cardData)
            : -1;
        CardUsageTracker.MarkUsed(controller.Slot, cardData);
        ExecuteCard(cardPrefab, useId);
        FirstCardUsedTime.RecordFirstUse(controller);
        UIEvents.OnCardUsed?.Invoke(controller.PlayerIndex, handIndex);
        UIEvents.OnLastCardUsed?.Invoke(controller.PlayerIndex, cardData.CardName);
        PublishState();
        return CardActions.Success;
    }

    public void HandleLifeLost()
    {
        if (runtime == null ||
            !runtime.TryUnlockNextSlot(Time.time + rules.DrawnCardCooldown))
        {
            return;
        }

        PublishState();
    }

    public void ForceSabotageRedraw()
    {
        if (runtime != null &&
            runtime.TryForceRedraw(Time.time + rules.DrawnCardCooldown))
        {
            PublishState();
        }
    }

    public void ResetDeckForNewRound()
    {
        if (runtime == null)
            return;

        if (!runtime.ResetForNewRound())
            Debug.LogError("[CharacterDeck] Failed to create the initial hand.", this);

        PublishState();
    }

    private void ExecuteCard(GameObject cardPrefab, int useId)
    {
        GameObject cardInstance = Instantiate(cardPrefab, transform.position, Quaternion.identity);
        ICardable card = cardInstance.GetComponent<ICardable>();

        if (useId > 0)
            cardInstance.AddComponent<MatchCardUse>().Initialize(controller.PlayerIndex, useId);

        controller.ExecuteCardState(card);
        Destroy(cardInstance, CardLifetime);
    }

    private IReadOnlyList<GameObject> GetSelectedDeck()
    {
        if (DeckManager.Instance == null)
            return null;

        PlayerSlot slot = controller.PlayerIndex == 0 ? PlayerSlot.PlayerOne : PlayerSlot.PlayerTwo;
        IReadOnlyList<GameObject> selectedDeck = DeckManager.Instance.GetDeck(slot);
        return selectedDeck.Count > 0 ? selectedDeck : null;
    }

    private void PublishState()
    {
        if (runtime != null)
            runtime.CopyHandSnapshotTo(handSnapshot);

        UIEvents.OnHandChanged?.Invoke(controller.PlayerIndex, handSnapshot);
        UIEvents.OnDeckCountChanged?.Invoke(controller.PlayerIndex, runtime != null ? runtime.DrawStackCount : 0);
    }
}

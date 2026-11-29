using System.Collections.Generic;

public static class CardUsageTracker
{
    private static readonly Dictionary<PlayerSlot, HashSet<string>> used =
        new Dictionary<PlayerSlot, HashSet<string>>();

    public static string NormalizeId(string cardName) =>
        (cardName ?? string.Empty).Trim().ToUpperInvariant();

    public static void Reset() => used.Clear();

    public static void MarkUsed(PlayerSlot slot, ICardable card)
    {
        if (card == null) return;
        if (!used.TryGetValue(slot, out HashSet<string> set))
            used[slot] = set = new HashSet<string>();
        set.Add(NormalizeId(card.CardName));
    }

    public static bool WasUsed(PlayerSlot slot, string normalizedCardId) =>
        used.TryGetValue(slot, out HashSet<string> set) && set.Contains(normalizedCardId);
}
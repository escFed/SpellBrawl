using System.Threading.Tasks;
using TaloGameServices;
using UnityEngine;

/// <summary>
/// Envía a Talo los eventos necesarios para calcular el winrate de la IA:
///   winrate = ia_victoria / ia_partida_jugada
/// Se llama una sola vez por partida, cuando termina (ver GameManager.ShowVictoryScreen).
/// </summary>
public static class IAWinrateEvent
{
   
    public const string PlayedEvent = "ai_match_played";
    public const string FinishedEvent = "ai_match_won";

    public static async Task Report(PlayerSlot winner)
    {
        SelectionManager selection = SelectionManager.Instance;
        if (selection == null || selection.isTrainingMode) return;

        // Solo cuenta Jugador vs IA. En PvP no hay IA y en IA vs IA siempre
        // hay una victoria y una derrota de la IA, lo que distorsiona el winrate.
        if (selection.matchMode != MatchMode.PlayerVsAI) return;

        MetricsConsentManager metrics = MetricsConsentManager.Instance;
        if (metrics == null || !metrics.GetConsent()) return;

        bool aiWon = selection.GetControlMode(winner) == PlayerMode.AI;

        
        await metrics.TrackEventAsync(PlayedEvent);
        if (aiWon)
            await metrics.TrackEventAsync(FinishedEvent);

        foreach (CharacterDeck deck in UnityEngine.Object.FindObjectsByType<CharacterDeck>(FindObjectsSortMode.None))
        {
            CharacterCoordinator c = deck.GetComponent<CharacterCoordinator>();
            if (c == null || deck.MatchDeck == null) continue;
            await CardPickRateEvent.ReportMatch(deck.MatchDeck, c.Slot, c.Slot == winner, MatchSession.MatchId);
        }
    }
}

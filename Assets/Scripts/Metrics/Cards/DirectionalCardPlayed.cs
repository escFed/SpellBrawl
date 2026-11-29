using UnityEngine;
using TaloGameServices;
using System.Threading.Tasks;
public class DirectionalCardPlayed : MonoBehaviour
{

    public const string EventName = "directional_card_played";


    public static async Task Report(bool facingOpponent, string matchId, string cardId, float distanceToOpponent)
    {
        SelectionManager selection = SelectionManager.Instance;
        if (selection == null || selection.isTrainingMode || selection.matchMode != MatchMode.PlayerVsAI)
            return;
        MetricsConsentManager metrics = MetricsConsentManager.Instance;
        if (metrics == null || !metrics.GetConsent())
            return;
        await metrics.TrackEventAsync(
            EventName,
            ("match_id", matchId ?? string.Empty),
            ("card_id", cardId ?? string.Empty.ToUpperInvariant()),
            ("facing_opponent", facingOpponent.ToString()),
            ("distance_to_opponent", distanceToOpponent.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)));
    }


    public static void ReportLaunch(CharacterCoordinator caster, float directionX, ICardable card)
    {
        if (caster == null) return;

        MetricsConsentManager metrics = MetricsConsentManager.Instance;

        if (metrics == null || !metrics.GetConsent()) return;
        // Solo el jugador humano, igual que FirstCardUsedTime
        SelectionManager selection = SelectionManager.Instance;
        if (selection == null || selection.GetControlMode(caster.Slot) != PlayerMode.Player) return;

        CharacterCoordinator rival = null;
        foreach (CharacterCoordinator c in FindObjectsByType<CharacterCoordinator>(FindObjectsSortMode.None))
            if (c != caster && c.Health != null) { rival = c; break; }
        if (rival == null) return;

        float dx = rival.transform.position.x - caster.transform.position.x;
        bool facing = Mathf.Sign(directionX) == Mathf.Sign(dx);
        _ = Report(facing, MatchSession.MatchId, card.CardName, Mathf.Abs(dx));
    }
}

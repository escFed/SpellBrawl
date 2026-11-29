using System.Threading.Tasks;

public static class ThirdRoundEvent
{
    public const string ThirdRoundEventName = "third_round_reached";

    private static string reportedMatchId;

    public static async Task ReportThirdRoundReached()
    {
        SelectionManager selection = SelectionManager.Instance;
        if (selection == null || selection.isTrainingMode || selection.matchMode != MatchMode.PlayerVsAI)
            return;

        string matchId = MatchSession.MatchId;
        if (string.IsNullOrWhiteSpace(matchId) || matchId == reportedMatchId)
            return;

        MetricsConsentManager metrics = MetricsConsentManager.Instance;
        if (metrics == null || !metrics.GetConsent())
            return;

        reportedMatchId = matchId;
        await metrics.TrackEventAsync(ThirdRoundEventName, ("match_id", matchId));
    }
}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using TaloGameServices;
using Unity.VisualScripting;
using UnityEngine;
using static MatchStatistics;
public static class AveragePlayersLifesEvents
{

    public const string PlayerWinLivesEvent = "player_win_lives_remaining";
    public const string AIWinLivesEvent = "ai_win_lives_remaining";

    public static async Task Report(float livesLeft, bool aiWon)
    {
        SelectionManager selection = SelectionManager.Instance;
        if (selection == null || selection.isTrainingMode) return;
        if (selection.matchMode != MatchMode.PlayerVsAI) return;

        MetricsConsentManager metrics = MetricsConsentManager.Instance;
        if (metrics == null || !metrics.GetConsent()) return;

        string eventName = aiWon ? AIWinLivesEvent : PlayerWinLivesEvent;
        int lives = Mathf.RoundToInt(livesLeft);

        await metrics.TrackEventAsync(
            eventName,
            ("remaining_lifes", lives.ToString(CultureInfo.InvariantCulture)));
    }

}

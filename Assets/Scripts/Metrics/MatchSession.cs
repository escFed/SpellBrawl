using System;

public static class MatchSession
{
    public static string MatchId { get; private set; } = string.Empty;

    public static void StartNewMatch()
    {
        MatchId = Guid.NewGuid().ToString("N");
        CardUsageTracker.Reset();
    }
}
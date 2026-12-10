namespace LaLiga.WebUI.ViewModels
{
    public class AdminDashboardPageViewModel
    {
        public string LeagueName { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;

        public int ActiveTeamCount { get; set; }
        public int TotalMatchCount { get; set; }
        public int FinishedMatchCount { get; set; }
        public int NotStartedMatchCount { get; set; }
        public int LiveMatchCount { get; set; }
        public int DetailedMatchCount { get; set; }

        public List<DashboardWeekViewModel> Weeks { get; set; } = new();
        public List<MatchViewModel> RecentMatches { get; set; } = new();
        public List<StandingViewModel> TopStandings { get; set; } = new();

        public bool IsEmpty => TotalMatchCount == 0 && ActiveTeamCount == 0;

        public CrestViewModel HomeCrest(MatchViewModel match, string sizeClass = "team-crest--sm") => new()
        {
            Code = match.HomeTeamCode,
            ColorA = match.HomeTeamColorA,
            ColorB = match.HomeTeamColorB,
            LogoUrl = match.HomeTeamLogoUrl,
            SizeClass = sizeClass
        };

        public CrestViewModel AwayCrest(MatchViewModel match, string sizeClass = "team-crest--sm") => new()
        {
            Code = match.AwayTeamCode,
            ColorA = match.AwayTeamColorA,
            ColorB = match.AwayTeamColorB,
            LogoUrl = match.AwayTeamLogoUrl,
            SizeClass = sizeClass
        };

        public string StatusLabel(MatchStatus status) => status switch
        {
            MatchStatus.Finished => "Tamamlandı",
            MatchStatus.Live => "Canlı",
            MatchStatus.Postponed => "Ertelendi",
            _ => "Başlamadı"
        };

        public string ScoreText(MatchViewModel match)
        {
            return match.HasScore
                ? $"{match.HomeScore} - {match.AwayScore}"
                : "—";
        }
    }

    public class DashboardWeekViewModel
    {
        public int Week { get; set; }
        public int MatchCount { get; set; }
        public int FinishedCount { get; set; }
        public int NotStartedCount { get; set; }
        public int LiveCount { get; set; }
        public int PostponedCount { get; set; }

        public string ProgressText => MatchCount == 0
            ? "Maç yok"
            : $"{FinishedCount}/{MatchCount} tamamlandı";

        public string StatusText => FinishedCount == MatchCount
            ? "Tamamlandı"
            : LiveCount > 0
                ? "Canlı"
                : PostponedCount > 0
                    ? "Ertelenen var"
                    : "Devam ediyor";
    }
}

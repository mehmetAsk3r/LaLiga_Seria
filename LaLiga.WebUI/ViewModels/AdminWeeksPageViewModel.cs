namespace LaLiga.WebUI.ViewModels
{
    public class AdminWeeksPageViewModel
    {
        public List<WeekViewModel> Weeks { get; set; } = new();
        public List<AdminWeekSummaryViewModel> WeekSummaries { get; set; } = new();
        public List<MatchViewModel> Matches { get; set; } = new();
        public int SelectedWeek { get; set; }

        public int TotalMatches { get; set; }
        public int FinishedMatches { get; set; }
        public int NotStartedMatches { get; set; }
        public int LiveMatches { get; set; }

        public WeekViewModel? SelectedWeekInfo =>
            Weeks.FirstOrDefault(week => week.Week == SelectedWeek);

        public int SelectedWeekFinished =>
            Matches.Count(match => match.Status == MatchStatus.Finished);

        public int SelectedWeekNotStarted =>
            Matches.Count(match => match.Status == MatchStatus.NotStarted);

        public int SelectedWeekLive =>
            Matches.Count(match => match.Status == MatchStatus.Live);

        public int SelectedWeekPostponed =>
            Matches.Count(match => match.Status == MatchStatus.Postponed);

        public string SelectedFixtureStatus =>
            Matches.Count == 10 ? "Tam fikstür" : "Eksik fikstür";

        public string SelectedPlayedStatus =>
            Matches.Count > 0 && SelectedWeekFinished == Matches.Count
                ? "Hafta tamamlandı"
                : SelectedWeekLive > 0
                    ? "Canlı maç var"
                    : $"{SelectedWeekFinished}/{Matches.Count} maç tamamlandı";

        public string PlayedPercentage =>
            Matches.Count == 0
                ? "%0"
                : $"%{Math.Round(SelectedWeekFinished * 100d / Matches.Count):0}";

        public CrestViewModel HomeCrest(MatchViewModel match) => new()
        {
            Code = match.HomeTeamCode,
            ColorA = match.HomeTeamColorA,
            ColorB = match.HomeTeamColorB,
            LogoUrl = match.HomeTeamLogoUrl,
            SizeClass = "team-crest--sm"
        };

        public CrestViewModel AwayCrest(MatchViewModel match) => new()
        {
            Code = match.AwayTeamCode,
            ColorA = match.AwayTeamColorA,
            ColorB = match.AwayTeamColorB,
            LogoUrl = match.AwayTeamLogoUrl,
            SizeClass = "team-crest--sm"
        };

        public string StatusLabel(MatchStatus status) => status switch
        {
            MatchStatus.Finished => "Tamamlandı",
            MatchStatus.Live => "Canlı",
            MatchStatus.Postponed => "Ertelendi",
            _ => "Başlamadı"
        };

        public string ScoreText(MatchViewModel match) =>
            match.HasScore ? $"{match.HomeScore} - {match.AwayScore}" : "—";
    }

    public class AdminWeekSummaryViewModel
    {
        public int Week { get; set; }
        public int MatchCount { get; set; }
        public int FinishedCount { get; set; }
        public int NotStartedCount { get; set; }
        public int LiveCount { get; set; }
        public int PostponedCount { get; set; }

        public string FixtureStatus => MatchCount == 10 ? "Tam fikstür" : "Eksik fikstür";
        public string PlayedPercentage => MatchCount == 0
            ? "%0"
            : $"%{Math.Round(FinishedCount * 100d / MatchCount):0}";
    }
}

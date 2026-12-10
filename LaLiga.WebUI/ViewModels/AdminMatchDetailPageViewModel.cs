namespace LaLiga.WebUI.ViewModels
{
    public class AdminMatchDetailPageViewModel
    {
        public MatchDetailViewModel Match { get; set; } = new();
        public string LeagueName { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;

        public bool CanEditEvents =>
            Match.Status == MatchStatus.Live || Match.Status == MatchStatus.Finished;

        // Kayıtlı goller (takıma yazılan) skorla uyuşmuyorsa uyarı metni; yalnız bilgi verir, skoru değiştirmez
        public string? ScoreWarning
        {
            get
            {
                bool hasDetails = Match.Goals.Count > 0 || Match.Cards.Count > 0 ||
                                  Match.Substitutions.Count > 0 || Match.Statistic != null;

                if (!CanEditEvents || !hasDetails || !Match.HasScore)
                    return null;

                int home = Match.Goals.Count(goal => goal.TeamId == Match.HomeTeamId);
                int away = Match.Goals.Count(goal => goal.TeamId == Match.AwayTeamId);

                return home == Match.HomeScore && away == Match.AwayScore
                    ? null
                    : $"Skor {Match.HomeScore} - {Match.AwayScore}, kayıtlı goller {home} - {away}. " +
                      "Gol kayıtları skoru değiştirmez; skoru Maç Yönetimi ekranından düzenleyin.";
            }
        }

        public string StatusLabel => Match.Status switch
        {
            MatchStatus.Finished => "Tamamlandı",
            MatchStatus.Live => "Canlı",
            MatchStatus.Postponed => "Ertelendi",
            _ => "Başlamadı"
        };

        public CrestViewModel HomeCrest(string sizeClass = "team-crest--lg") => new()
        {
            Code = Match.HomeTeamCode,
            ColorA = Match.HomeTeamColorA,
            ColorB = Match.HomeTeamColorB,
            LogoUrl = Match.HomeTeamLogoUrl,
            SizeClass = sizeClass
        };

        public CrestViewModel AwayCrest(string sizeClass = "team-crest--lg") => new()
        {
            Code = Match.AwayTeamCode,
            ColorA = Match.AwayTeamColorA,
            ColorB = Match.AwayTeamColorB,
            LogoUrl = Match.AwayTeamLogoUrl,
            SizeClass = sizeClass
        };
    }

    public class AdminGoalInputModel
    {
        public int TeamId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int Minute { get; set; }
        public string? AssistPlayerName { get; set; }
        public string? Detail { get; set; }
    }

    public class AdminCardInputModel
    {
        public int TeamId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int Minute { get; set; }
        public CardType CardType { get; set; }
        public string? Reason { get; set; }
    }

    public class AdminSubstitutionInputModel
    {
        public int TeamId { get; set; }
        public string PlayerIn { get; set; } = string.Empty;
        public string PlayerOut { get; set; } = string.Empty;
        public int Minute { get; set; }
    }

    public class AdminStatisticInputModel
    {
        public int HomePossession { get; set; }
        public int HomeShots { get; set; }
        public int AwayShots { get; set; }
        public int HomeShotsOnTarget { get; set; }
        public int AwayShotsOnTarget { get; set; }
        public int HomePasses { get; set; }
        public int AwayPasses { get; set; }
        public int HomePassAccuracy { get; set; }
        public int AwayPassAccuracy { get; set; }
        public int HomeCorners { get; set; }
        public int AwayCorners { get; set; }
        public int HomeFouls { get; set; }
        public int AwayFouls { get; set; }
        public int HomeOffsides { get; set; }
        public int AwayOffsides { get; set; }
    }

    public class CreatedResourceResponse
    {
        public int Id { get; set; }
    }
}

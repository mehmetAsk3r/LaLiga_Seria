namespace LaLiga.WebUI.ViewModels
{
    public class AdminStandingsPageViewModel
    {
        public List<StandingViewModel> Standings { get; set; } = new();

        public StandingViewModel? Leader => Standings.FirstOrDefault();

        public StandingViewModel? BestAttack =>
            Standings.OrderByDescending(team => team.GoalsFor).FirstOrDefault();

        public StandingViewModel? BestGoalDifference =>
            Standings.OrderByDescending(team => team.GoalDifference).FirstOrDefault();

        public CrestViewModel CrestOf(StandingViewModel team) => new()
        {
            Code = team.Code,
            ColorA = team.ColorA,
            ColorB = team.ColorB,
            LogoUrl = team.LogoUrl,
            SizeClass = "team-crest--sm"
        };

        public static string GoalDifferenceText(int value) =>
            value > 0 ? $"+{value}" : value.ToString();
    }
}

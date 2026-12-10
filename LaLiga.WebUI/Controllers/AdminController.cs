using System.Globalization;
using System.Text;
using LaLiga.WebUI.Services;
using LaLiga.WebUI.Settings;
using LaLiga.WebUI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace LaLiga.WebUI.Controllers
{
    public class AdminController : Controller
    {
        private readonly LaLigaApiClient _api;
        private readonly LeagueSettings _league;

        public AdminController(LaLigaApiClient api, IOptions<LeagueSettings> league)
        {
            _api = api;
            _league = league.Value;
        }

        [HttpGet("/Admin")]
        public async Task<IActionResult> Dashboard()
        {
            var teamsTask = _api.GetTeamsAsync();
            var matchesTask = _api.GetMatchesAsync();
            var weeksTask = _api.GetWeeksAsync();
            var standingsTask = _api.GetStandingsAsync();

            await Task.WhenAll(teamsTask, matchesTask, weeksTask, standingsTask);

            var teams = await teamsTask;
            var matches = await matchesTask;
            var weeks = await weeksTask;
            var standings = await standingsTask;

            var matchesByWeek = matches
                .GroupBy(match => match.Week)
                .ToDictionary(group => group.Key, group => group.ToList());

            var model = new AdminDashboardPageViewModel
            {
                LeagueName = _league.Name,
                Season = _league.Season,
                ActiveTeamCount = teams.Count(team => team.IsActive),
                TotalMatchCount = matches.Count,
                FinishedMatchCount = matches.Count(match => match.Status == MatchStatus.Finished),
                NotStartedMatchCount = matches.Count(match => match.Status == MatchStatus.NotStarted),
                LiveMatchCount = matches.Count(match => match.Status == MatchStatus.Live),
                DetailedMatchCount = matches.Count(match => match.HasDetails),
                RecentMatches = matches
                    .OrderByDescending(match => match.MatchDate)
                    .ThenByDescending(match => match.Id)
                    .Take(5)
                    .ToList(),
                TopStandings = standings.Take(5).ToList()
            };

            foreach (var week in weeks.OrderBy(week => week.Week))
            {
                var weekMatches = matchesByWeek.GetValueOrDefault(week.Week) ?? new List<MatchViewModel>();
                model.Weeks.Add(new DashboardWeekViewModel
                {
                    Week = week.Week,
                    MatchCount = weekMatches.Count,
                    FinishedCount = weekMatches.Count(match => match.Status == MatchStatus.Finished),
                    NotStartedCount = weekMatches.Count(match => match.Status == MatchStatus.NotStarted),
                    LiveCount = weekMatches.Count(match => match.Status == MatchStatus.Live),
                    PostponedCount = weekMatches.Count(match => match.Status == MatchStatus.Postponed)
                });
            }

            return View(model);
        }

        [HttpGet("/Admin/Matches/Detail/{id:int}")]
        public async Task<IActionResult> MatchDetail(int id)
        {
            var model = new AdminMatchDetailPageViewModel
            {
                Match = await _api.GetMatchAsync(id),
                LeagueName = _league.Name,
                Season = _league.Season
            };

            return View(model);
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Goals")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGoal(int matchId, AdminGoalInputModel input)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { ok = false, message = "Girilen değerleri kontrol edin." });

            if (string.IsNullOrWhiteSpace(input.PlayerName) || input.Minute is < 1 or > 130)
                return BadRequest(new { ok = false, message = "Oyuncu adı ve 1-130 arası dakika girin." });

            try
            {
                var id = await _api.AddGoalAsync(matchId, input);
                return Json(new { ok = true, id });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Goals/Delete/{goalId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGoal(int matchId, int goalId)
        {
            try
            {
                await _api.DeleteGoalAsync(matchId, goalId);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Cards")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCard(int matchId, AdminCardInputModel input)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { ok = false, message = "Girilen değerleri kontrol edin." });

            if (string.IsNullOrWhiteSpace(input.PlayerName) || input.Minute is < 1 or > 130)
                return BadRequest(new { ok = false, message = "Oyuncu adı ve 1-130 arası dakika girin." });

            try
            {
                var id = await _api.AddCardAsync(matchId, input);
                return Json(new { ok = true, id });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Cards/Delete/{cardId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCard(int matchId, int cardId)
        {
            try
            {
                await _api.DeleteCardAsync(matchId, cardId);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Substitutions")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSubstitution(int matchId, AdminSubstitutionInputModel input)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { ok = false, message = "Girilen değerleri kontrol edin." });

            if (string.IsNullOrWhiteSpace(input.PlayerIn) ||
                string.IsNullOrWhiteSpace(input.PlayerOut) ||
                input.Minute is < 1 or > 130)
            {
                return BadRequest(new { ok = false, message = "Oyuncuları ve 1-130 arası dakikayı girin." });
            }

            if (string.Equals(input.PlayerIn.Trim(), input.PlayerOut.Trim(), StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { ok = false, message = "Giren ve çıkan oyuncu aynı olamaz." });

            try
            {
                var id = await _api.AddSubstitutionAsync(matchId, input);
                return Json(new { ok = true, id });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Substitutions/Delete/{substitutionId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubstitution(int matchId, int substitutionId)
        {
            try
            {
                await _api.DeleteSubstitutionAsync(matchId, substitutionId);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Statistic")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStatistic(int matchId, AdminStatisticInputModel input)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { ok = false, message = "Girilen değerleri kontrol edin." });

            if (!ValidStatistic(input))
                return BadRequest(new { ok = false, message = "İstatistik değerlerini kontrol edin." });

            try
            {
                await _api.SaveStatisticAsync(matchId, input);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("/Admin/Matches/Detail/{matchId:int}/Statistic/Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStatistic(int matchId)
        {
            try
            {
                await _api.DeleteStatisticAsync(matchId);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message });
            }
        }

        [HttpGet("/Admin/Weeks")]
        public async Task<IActionResult> Weeks(int? week)
        {
            var weeks = await _api.GetWeeksAsync();
            var allMatches = await _api.GetMatchesAsync();

            var currentWeek = weeks.FirstOrDefault(item => item.IsCurrent)?.Week
                ?? weeks.FirstOrDefault()?.Week
                ?? 0;

            var selectedWeek = week.HasValue && weeks.Any(item => item.Week == week.Value)
                ? week.Value
                : currentWeek;

            var selectedMatches = selectedWeek == 0
                ? new List<MatchViewModel>()
                : await _api.GetMatchesByWeekAsync(selectedWeek);

            var model = new AdminWeeksPageViewModel
            {
                Weeks = weeks.OrderBy(item => item.Week).ToList(),
                Matches = selectedMatches.OrderBy(item => item.MatchDate).ThenBy(item => item.Id).ToList(),
                SelectedWeek = selectedWeek,
                TotalMatches = allMatches.Count,
                FinishedMatches = allMatches.Count(item => item.Status == MatchStatus.Finished),
                NotStartedMatches = allMatches.Count(item => item.Status == MatchStatus.NotStarted),
                LiveMatches = allMatches.Count(item => item.Status == MatchStatus.Live)
            };

            foreach (var item in model.Weeks)
            {
                var weekMatches = allMatches
                    .Where(match => match.Week == item.Week)
                    .ToList();

                model.WeekSummaries.Add(new AdminWeekSummaryViewModel
                {
                    Week = item.Week,
                    MatchCount = weekMatches.Count,
                    FinishedCount = weekMatches.Count(match => match.Status == MatchStatus.Finished),
                    NotStartedCount = weekMatches.Count(match => match.Status == MatchStatus.NotStarted),
                    LiveCount = weekMatches.Count(match => match.Status == MatchStatus.Live),
                    PostponedCount = weekMatches.Count(match => match.Status == MatchStatus.Postponed)
                });
            }

            return View(model);
        }

        [HttpGet("/Admin/Standings")]
        public async Task<IActionResult> Standings()
        {
            var model = new AdminStandingsPageViewModel
            {
                Standings = await _api.GetStandingsAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> Matches(string? team, int? week, MatchStatus? status)
        {
            var filtered = await _api.GetMatchesAsync(week, status, team);

            bool noFilter = week is null && status is null && string.IsNullOrWhiteSpace(team);
            var totalCount = noFilter ? filtered.Count : (await _api.GetMatchesAsync()).Count;

            var model = new AdminMatchesPageViewModel
            {
                Matches = filtered,
                TotalCount = totalCount,
                TotalWeeks = _league.TotalWeeks,
                Teams = await _api.GetTeamsAsync(),
                FilterTeam = team,
                FilterWeek = week,
                FilterStatus = status
            };

            return View(model);
        }

        [HttpPost("Admin/Matches/Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(AdminMatchFormModel form)
        {
            if (!DateOnly.TryParse(form.Date, out var date) || !TimeOnly.TryParse(form.Time, out var time))
            {
                return BadRequest(new { ok = false, message = "Geçerli bir tarih ve saat girin." });
            }

            var input = new MatchInputModel
            {
                HomeTeamId = form.Home,
                AwayTeamId = form.Away,
                Week = form.Week,
                MatchDate = date.ToDateTime(time),
                Status = form.Status,
                Stadium = form.Stadium,
                HomeScore = form.HomeScore,
                AwayScore = form.AwayScore,
                Minute = form.Minute,
                Note = form.Note,
                Referee = form.Referee,
                Attendance = form.Attendance
            };

            try
            {
                if (form.Id.HasValue)
                {
                    await _api.UpdateMatchAsync(form.Id.Value, input);
                    return Json(new { ok = true, id = form.Id.Value });
                }

                var created = await _api.CreateMatchAsync(input);
                return Json(new { ok = true, id = created.Id });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("Admin/Matches/Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _api.DeleteMatchAsync(id);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Teams(string? q, TeamRegion? region, string? status, string? sort, string? dir)
        {
            var all = await _api.GetTeamsAsync();
            var activeTeams = all.Where(t => t.IsActive).ToList();

            var stadiumCapacity = activeTeams
                .GroupBy(t => t.Stadium)
                .ToDictionary(g => g.Key, g => g.First().Capacity);
            var cities = new HashSet<string>(activeTeams.Select(t => t.City));

            var filtered = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var needle = Normalize(q.Trim());
                filtered = filtered.Where(t =>
                    Normalize(t.Name).Contains(needle) ||
                    Normalize(t.City).Contains(needle) ||
                    Normalize(t.Stadium).Contains(needle) ||
                    Normalize(t.Code).Contains(needle));
            }

            if (region.HasValue)
                filtered = filtered.Where(t => t.Region == region.Value);

            if (status == "active")
                filtered = filtered.Where(t => t.IsActive);
            else if (status == "inactive")
                filtered = filtered.Where(t => !t.IsActive);

            var sortKey = sort is "name" or "capacity" or "founded" ? sort : "id";
            var sortDir = dir == "desc" ? "desc" : "asc";

            var ordered = (sortKey, sortDir) switch
            {
                ("name", "desc") => filtered.OrderByDescending(t => t.Name, StringComparer.Create(new CultureInfo("tr-TR"), false)),
                ("name", _) => filtered.OrderBy(t => t.Name, StringComparer.Create(new CultureInfo("tr-TR"), false)),
                ("capacity", "desc") => filtered.OrderByDescending(t => t.Capacity),
                ("capacity", _) => filtered.OrderBy(t => t.Capacity),
                ("founded", "desc") => filtered.OrderByDescending(t => t.FoundedYear),
                ("founded", _) => filtered.OrderBy(t => t.FoundedYear),
                (_, "desc") => filtered.OrderByDescending(t => t.Id),
                _ => filtered.OrderBy(t => t.Id)
            };

            var model = new AdminTeamsPageViewModel
            {
                Teams = ordered.ToList(),
                TotalCount = all.Count,
                MaxActive = _league.MaxActiveTeams,
                ActiveCount = activeTeams.Count,
                CityCount = cities.Count,
                TotalCapacity = stadiumCapacity.Values.Sum(),
                Oldest = activeTeams.OrderBy(t => t.FoundedYear).FirstOrDefault(),
                FilterQuery = q,
                FilterRegion = region,
                FilterStatus = status,
                SortKey = sortKey,
                SortDir = sortDir
            };

            return View(model);
        }

        // POST /Admin/Teams/Save  (ekleme: form.Id boş; güncelleme: form.Id dolu)
        [HttpPost("Admin/Teams/Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTeam(AdminTeamFormModel form)
        {
            var input = new TeamInputModel
            {
                Name = form.Name,
                Code = form.Code,
                City = form.City,
                Region = form.Region,
                Stadium = form.Stadium,
                Capacity = form.Capacity,
                FoundedYear = form.Founded,
                ColorA = form.ColorA,
                ColorB = form.ColorB,
                IsActive = form.Status == "active"
            };

            try
            {
                if (form.Id.HasValue)
                {
                    await _api.UpdateTeamAsync(form.Id.Value, input);
                    return Json(new { ok = true, id = form.Id.Value });
                }

                var created = await _api.CreateTeamAsync(input);
                return Json(new { ok = true, id = created.Id });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message, errors = ex.Errors });
            }
        }

        // POST /Admin/Teams/Delete/5  (API 409 döner: maçı olan takım silinemez)
        [HttpPost("Admin/Teams/Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            try
            {
                await _api.DeleteTeamAsync(id);
                return Json(new { ok = true });
            }
            catch (ApiException ex)
            {
                return StatusCode((int)ex.StatusCode, new { ok = false, message = ex.Message });
            }
        }

        // Aksan ve harf duyarsız arama için (API'deki MatchesController.Normalize ile aynı mantık)
        private static string Normalize(string value)
        {
            var decomposed = value.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var chars = decomposed.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
            return new string(chars.ToArray());
        }

        private static bool ValidStatistic(AdminStatisticInputModel input)
        {
            return Between(input.HomePossession, 0, 100) &&
                   Between(input.HomeShots, 0, 100) &&
                   Between(input.AwayShots, 0, 100) &&
                   Between(input.HomeShotsOnTarget, 0, input.HomeShots) &&
                   Between(input.AwayShotsOnTarget, 0, input.AwayShots) &&
                   Between(input.HomePasses, 0, 2000) &&
                   Between(input.AwayPasses, 0, 2000) &&
                   Between(input.HomePassAccuracy, 0, 100) &&
                   Between(input.AwayPassAccuracy, 0, 100) &&
                   Between(input.HomeCorners, 0, 50) &&
                   Between(input.AwayCorners, 0, 50) &&
                   Between(input.HomeFouls, 0, 100) &&
                   Between(input.AwayFouls, 0, 100) &&
                   Between(input.HomeOffsides, 0, 50) &&
                   Between(input.AwayOffsides, 0, 50);
        }

        private static bool Between(int value, int min, int max) =>
            value >= min && value <= max;
    }
}

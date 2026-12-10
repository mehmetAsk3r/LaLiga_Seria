using LaLiga.Context;
using LaLiga.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Regex = System.Text.RegularExpressions.Regex;
using RegexOptions = System.Text.RegularExpressions.RegexOptions;

namespace LaLiga.Services;

public sealed class DemoDataSeeder
{
    // Yalnızca "LaLigaDb_" önekli demo veritabanlarına yazılır; ana "LaLigaDb" bu kurala uymadığı için korunur
    private static readonly Regex DemoDatabaseName =
        new("^LaLigaDb_[A-Za-z0-9_]+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly SeedTeam[] Teams =
    {
        new("Alavés", "ALA", null, "Vitoria-Gasteiz", TeamRegion.North, "Mendizorroza", 19840, 1921, "#0E4DA4", "#FFFFFF", true),
        new("Athletic Club", "ATH", null, "Bilbao", TeamRegion.North, "San Mamés", 53289, 1898, "#C8141E", "#FFFFFF", true),
        new("Atlético Madrid", "ATM", null, "Madrid", TeamRegion.Center, "Riyadh Air Metropolitano", 70460, 1903, "#C8102E", "#1C2E5E", true),
        new("Barcelona", "BAR", null, "Barcelona", TeamRegion.East, "Spotify Camp Nou", 99354, 1899, "#004D98", "#A50044", true),
        new("Celta Vigo", "CEL", null, "Vigo", TeamRegion.North, "Balaídos", 24791, 1923, "#8AC3EE", "#FFFFFF", true),
        new("Elche", "ELC", null, "Elche", TeamRegion.East, "Martínez Valero", 31388, 1923, "#00873E", "#FFFFFF", true),
        new("Espanyol", "ESP", null, "Cornellà de Llobregat", TeamRegion.East, "RCDE Stadium", 40000, 1900, "#007FC8", "#FFFFFF", true),
        new("Getafe", "GET", null, "Getafe", TeamRegion.Center, "Coliseum", 16500, 1983, "#005999", "#FFFFFF", true),
        new("Girona", "GIR", null, "Girona", TeamRegion.East, "Montilivi", 14624, 1930, "#CD2534", "#FFFFFF", true),
        new("Levante", "LEV", null, "Valencia", TeamRegion.East, "Ciutat de València", 26354, 1909, "#B4121B", "#0B3D91", true),
        new("Mallorca", "MLL", null, "Palma", TeamRegion.Island, "Son Moix", 26020, 1916, "#B5121B", "#111111", true),
        new("Osasuna", "OSA", null, "Pamplona", TeamRegion.North, "El Sadar", 23576, 1920, "#D91A21", "#0A1F44", true),
        new("Rayo Vallecano", "RAY", null, "Madrid", TeamRegion.Center, "Estadio de Vallecas", 14708, 1924, "#FFFFFF", "#D2122E", true),
        new("Real Betis", "BET", null, "Sevilla", TeamRegion.South, "Benito Villamarín", 60721, 1907, "#0BB363", "#FFFFFF", true),
        new("Real Madrid", "RMA", null, "Madrid", TeamRegion.Center, "Santiago Bernabéu", 83186, 1902, "#FFFFFF", "#00529F", true),
        new("Real Oviedo", "OVI", null, "Oviedo", TeamRegion.North, "Carlos Tartiere", 30500, 1926, "#003C8A", "#FFFFFF", true),
        new("Real Sociedad", "RSO", null, "San Sebastián", TeamRegion.North, "Reale Arena", 39500, 1909, "#0067B1", "#FFFFFF", true),
        new("Sevilla", "SEV", null, "Sevilla", TeamRegion.South, "Ramón Sánchez-Pizjuán", 43883, 1890, "#FFFFFF", "#D4021D", true),
        new("Valencia", "VAL", null, "Valencia", TeamRegion.East, "Mestalla", 49430, 1919, "#FFFFFF", "#EE7F1A", true),
        new("Villarreal", "VIL", null, "Villarreal", TeamRegion.East, "Estadio de la Cerámica", 23008, 1923, "#FBE122", "#005187", true),
        new("Real Valladolid", "VLL", null, "Valladolid", TeamRegion.Center, "Estadio José Zorrilla", 26512, 1928, "#5B2A86", "#FFFFFF", false),
        new("UD Las Palmas", "LPA", null, "Las Palmas", TeamRegion.Island, "Estadio de Gran Canaria", 32392, 1949, "#FFD200", "#1D3E8A", false)
    };

    private static readonly SeedMatch[] Matches =
    {
        new("RMA", "OVI", 1, new DateTime(2026, 9, 12, 21, 0, 0), 3, 1, MatchStatus.Finished, "Santiago Bernabéu", null, null, "Jesús Gil Manzano", 76540),
        new("BAR", "RAY", 1, new DateTime(2026, 9, 13, 21, 0, 0), 4, 1, MatchStatus.Finished, "Spotify Camp Nou", null, null, "César Soto Grado", 88420),
        new("ATM", "ELC", 1, new DateTime(2026, 9, 13, 18, 30, 0), 2, 0, MatchStatus.Finished, "Riyadh Air Metropolitano", null, null, "Alejandro Hernández Hernández", 64213),
        new("ATH", "ALA", 1, new DateTime(2026, 9, 12, 18, 30, 0), 1, 1, MatchStatus.Finished, "San Mamés", null, null, "Mario Melero López", 50144),
        new("SEV", "GET", 1, new DateTime(2026, 9, 13, 16, 15, 0), 1, 0, MatchStatus.Finished, "Ramón Sánchez-Pizjuán", null, null, "José María Sánchez Martínez", 41870),
        new("VAL", "GIR", 1, new DateTime(2026, 9, 12, 16, 15, 0), 2, 1, MatchStatus.Finished, "Mestalla", null, null, "Juan Martínez Munuera", 47332),
        new("VIL", "OSA", 1, new DateTime(2026, 9, 13, 14, 0, 0), 3, 0, MatchStatus.Finished, "Estadio de la Cerámica", null, null, "Isidro Díaz de Mera", 21875),
        new("BET", "CEL", 1, new DateTime(2026, 9, 12, 14, 0, 0), 2, 2, MatchStatus.Finished, "Benito Villamarín", null, null, "Javier Alberola Rojas", 58910),
        new("RSO", "MLL", 1, new DateTime(2026, 9, 13, 16, 15, 0), 0, 1, MatchStatus.Finished, "Reale Arena", null, null, "Miguel Ángel Ortiz Arias", 36420),
        new("ESP", "LEV", 1, new DateTime(2026, 9, 12, 14, 0, 0), 0, 2, MatchStatus.Finished, "RCDE Stadium", null, null, "Jesús Gil Manzano", 24150),
        new("BAR", "RMA", 2, new DateTime(2026, 9, 19, 21, 0, 0), 2, 3, MatchStatus.Finished, "Spotify Camp Nou", null, null, "Ricardo de Burgos Bengoetxea", 96780),
        new("ATM", "SEV", 2, new DateTime(2026, 9, 20, 21, 0, 0), 1, 1, MatchStatus.Finished, "Riyadh Air Metropolitano", null, null, "Alejandro Hernández Hernández", 68240),
        new("ATH", "RSO", 2, new DateTime(2026, 9, 20, 18, 30, 0), 1, 1, MatchStatus.Finished, "San Mamés", null, null, "César Soto Grado", 52810),
        new("VAL", "VIL", 2, new DateTime(2026, 9, 19, 18, 30, 0), 0, 2, MatchStatus.Finished, "Mestalla", null, null, "Juan Martínez Munuera", 46120),
        new("BET", "GET", 2, new DateTime(2026, 9, 20, 16, 15, 0), 3, 0, MatchStatus.Finished, "Benito Villamarín", null, null, "Mario Melero López", 55420),
        new("GIR", "ESP", 2, new DateTime(2026, 9, 19, 16, 15, 0), 2, 2, MatchStatus.Finished, "Montilivi", null, null, "José María Sánchez Martínez", 12980),
        new("CEL", "RAY", 2, new DateTime(2026, 9, 19, 14, 0, 0), 1, 0, MatchStatus.Finished, "Balaídos", null, null, "Isidro Díaz de Mera", 22870),
        new("MLL", "ALA", 2, new DateTime(2026, 9, 20, 14, 0, 0), 0, 0, MatchStatus.Finished, "Son Moix", null, null, "Miguel Ángel Ortiz Arias", 19340),
        new("OSA", "ELC", 2, new DateTime(2026, 9, 20, 16, 15, 0), 2, 1, MatchStatus.Finished, "El Sadar", null, null, "Javier Alberola Rojas", 21690),
        new("LEV", "OVI", 2, new DateTime(2026, 9, 19, 14, 0, 0), 2, 1, MatchStatus.Finished, "Ciutat de València", null, null, "Jesús Gil Manzano", 23415),
        new("SEV", "BET", 3, new DateTime(2026, 9, 27, 18, 30, 0), null, null, MatchStatus.NotStarted, "Ramón Sánchez-Pizjuán", null, null, null, null),
        new("BAR", "GIR", 3, new DateTime(2026, 9, 26, 21, 0, 0), null, null, MatchStatus.NotStarted, "Spotify Camp Nou", null, null, null, null),
        new("RSO", "VAL", 3, new DateTime(2026, 9, 26, 18, 30, 0), null, null, MatchStatus.NotStarted, "Reale Arena", null, null, null, null),
        new("VIL", "ATH", 3, new DateTime(2026, 9, 25, 21, 0, 0), 1, 0, MatchStatus.Live, "Estadio de la Cerámica", 67, null, "Alejandro Hernández Hernández", 21540),
        new("CEL", "OSA", 3, new DateTime(2026, 9, 25, 18, 30, 0), 2, 1, MatchStatus.Finished, "Balaídos", null, null, "Mario Melero López", 20110),
        new("GET", "ESP", 3, new DateTime(2026, 9, 27, 14, 0, 0), null, null, MatchStatus.NotStarted, "Coliseum", null, null, null, null),
        new("RAY", "OVI", 3, new DateTime(2026, 9, 26, 14, 0, 0), null, null, MatchStatus.Postponed, "Estadio de Vallecas", null, "Yoğun yağış, yeni tarih bekleniyor", null, null),
        new("ALA", "LEV", 3, new DateTime(2026, 9, 27, 14, 0, 0), null, null, MatchStatus.NotStarted, "Mendizorroza", null, null, null, null),
        new("ELC", "MLL", 3, new DateTime(2026, 9, 26, 16, 15, 0), null, null, MatchStatus.NotStarted, "Martínez Valero", null, null, null, null),
        new("RMA", "ATM", 3, new DateTime(2026, 9, 27, 21, 0, 0), null, null, MatchStatus.NotStarted, "Santiago Bernabéu", null, null, null, null)
    };

    private static readonly DetailSeed[] DetailedMatches =
    {
        new("RMA", "OVI", 1, 4, 2, 2, "fae509e9773b4ce0981b08976ef2816aa3000a1aee18c04eb20373d987ba59e4"),
        new("BAR", "RAY", 1, 5, 3, 2, "9c17931591480f72336fb2a8ea63b49783aa9cd01e0583cb49d944753a08f40a"),
        new("BAR", "RMA", 2, 5, 4, 4, "37c058490d086371fb2118e9ac4c2a6d1b1af45620e2e2233589f4dd442d3bb0"),
        new("ATH", "RSO", 2, 2, 2, 2, "cddac19c9be2503afc0171e47f6fa41081ba0df84cc5ece2cce5464d440bb1ba"),
        new("VIL", "ATH", 3, 1, 1, 0, "8fad3b238623345dbd5b3c0a6fabd124ed794128ecf1ece604a0dbdf81710d99")
    };

    private readonly LaLigaContext _context;

    public DemoDataSeeder(LaLigaContext context)
    {
        _context = context;
    }

    public async Task<DemoSeedResult> SeedAsync(string? targetDatabase, CancellationToken cancellationToken = default)
    {
        var databaseName = _context.Database.GetDbConnection().Database;
        EnsureTargetAllowed(targetDatabase, databaseName);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        // Sunucunun gerçekten bağlandığı veritabanı da hedefle aynı olmalı
        var actualName = (await _context.Database
            .SqlQueryRaw<string>("SELECT DB_NAME() AS [Value]")
            .ToListAsync(cancellationToken)).Single();
        EnsureTargetAllowed(targetDatabase, actualName);

        await EnsureOnlyDemoDataAsync(cancellationToken);
        var result = new DemoSeedResult(databaseName);

        var teamsByCode = await EnsureTeamsAsync(result, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var matchesByKey = await EnsureMatchesAsync(teamsByCode, result, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await EnsureDetailedMatchesAsync(matchesByKey, result, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private static void EnsureTargetAllowed(string? targetDatabase, string databaseName)
    {
        if (string.IsNullOrWhiteSpace(targetDatabase))
            throw new DemoSeedConflictException(
                "Hedef veritabanı belirtilmeli: --seed-demo-data --target-database LaLigaDb_Demo");

        if (!string.Equals(targetDatabase, databaseName, StringComparison.OrdinalIgnoreCase))
            throw new DemoSeedConflictException(
                $"Belirtilen hedef ({targetDatabase}) bağlantıdaki veritabanıyla ({databaseName}) aynı değil.");

        if (!DemoDatabaseName.IsMatch(databaseName))
            throw new DemoSeedConflictException(
                $"Seeder yalnızca adı \"LaLigaDb_\" ile başlayan demo veritabanlarında çalışır. Hedef: {databaseName}");
    }

    // Veritabanı ya boş olmalı ya da yalnızca demo setine ait kayıt içermeli
    private async Task EnsureOnlyDemoDataAsync(CancellationToken cancellationToken)
    {
        var teams = await _context.Teams.AsNoTracking().ToListAsync(cancellationToken);
        var seedCodes = new HashSet<string>(Teams.Select(t => t.Code), StringComparer.OrdinalIgnoreCase);
        var foreignTeam = teams.FirstOrDefault(t => !seedCodes.Contains(t.Code));
        if (foreignTeam != null)
            throw new DemoSeedConflictException($"Veritabanında demo setine ait olmayan takım var: {foreignTeam.Code}.");

        var codes = teams.ToDictionary(t => t.Id, t => t.Code.ToUpperInvariant());
        var seedMatches = new HashSet<string>(Matches.Select(m => $"{m.Week}/{m.HomeCode}/{m.AwayCode}"));
        var detailed = new HashSet<string>(DetailedMatches.Select(d => $"{d.Week}/{d.HomeCode}/{d.AwayCode}"));

        var matchKeys = (await _context.Matches.AsNoTracking().ToListAsync(cancellationToken))
            .ToDictionary(m => m.Id, m => $"{m.Week}/{codes[m.HomeTeamId]}/{codes[m.AwayTeamId]}");
        var foreignMatch = matchKeys.Values.FirstOrDefault(key => !seedMatches.Contains(key));
        if (foreignMatch != null)
            throw new DemoSeedConflictException($"Veritabanında demo setine ait olmayan maç var: {foreignMatch}.");

        var eventMatchIds = await _context.MatchGoals.Select(g => g.MatchId)
            .Union(_context.MatchCards.Select(c => c.MatchId))
            .Union(_context.Substitutions.Select(s => s.MatchId))
            .Union(_context.MatchStatistics.Select(s => s.MatchId))
            .ToListAsync(cancellationToken);
        var foreignEvent = eventMatchIds.Select(id => matchKeys[id]).FirstOrDefault(key => !detailed.Contains(key));
        if (foreignEvent != null)
            throw new DemoSeedConflictException($"Demo setinde detayı olmayan maçta olay kaydı var: {foreignEvent}.");
    }

    private async Task<Dictionary<string, Team>> EnsureTeamsAsync(
        DemoSeedResult result,
        CancellationToken cancellationToken)
    {
        var existing = await _context.Teams.ToListAsync(cancellationToken);
        var byCode = existing.ToDictionary(t => t.Code, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in Teams)
        {
            if (!byCode.TryGetValue(seed.Code, out var team))
            {
                team = new Team();
                Apply(team, seed);
                _context.Teams.Add(team);
                byCode[seed.Code] = team;
                result.AddedTeams++;
                continue;
            }

            if (!Equivalent(team, seed))
                result.Conflict($"Takım {seed.Code} mevcut ancak seed verisiyle farklı.");
            else
                result.SkippedTeams++;
        }

        return byCode;
    }

    private async Task<Dictionary<string, Match>> EnsureMatchesAsync(
        IReadOnlyDictionary<string, Team> teamsByCode,
        DemoSeedResult result,
        CancellationToken cancellationToken)
    {
        var matches = await _context.Matches.ToListAsync(cancellationToken);
        var byKey = matches
            .GroupBy(m => MatchKey(m.Week, m.HomeTeamId, m.AwayTeamId))
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var seed in Matches)
        {
            if (!teamsByCode.TryGetValue(seed.HomeCode, out var home) ||
                !teamsByCode.TryGetValue(seed.AwayCode, out var away))
            {
                result.Conflict($"Maç takımı bulunamadı: {seed.HomeCode}-{seed.AwayCode}.");
                continue;
            }

            var key = MatchKey(seed.Week, home.Id, away.Id);
            if (byKey.TryGetValue(key, out var existingMatches))
            {
                if (existingMatches.Count != 1)
                {
                    result.Conflict($"Maç doğal anahtarı tekil değil: {seed.Week}/{seed.HomeCode}/{seed.AwayCode}.");
                    continue;
                }

                if (!Equivalent(existingMatches[0], seed, home.Id, away.Id))
                    result.Conflict($"Maç mevcut ancak seed verisiyle farklı: {seed.Week}/{seed.HomeCode}/{seed.AwayCode}.");
                else
                    result.SkippedMatches++;

                continue;
            }

            var match = new Match();
            Apply(match, seed, home.Id, away.Id);
            _context.Matches.Add(match);
            byKey[key] = new List<Match> { match };
            result.AddedMatches++;
        }

        return byKey.ToDictionary(pair => pair.Key, pair => pair.Value.Single());
    }

    private async Task EnsureDetailedMatchesAsync(
        IReadOnlyDictionary<string, Match> matchesByKey,
        DemoSeedResult result,
        CancellationToken cancellationToken)
    {
        var existingGoals = await _context.MatchGoals.ToListAsync(cancellationToken);
        var existingCards = await _context.MatchCards.ToListAsync(cancellationToken);
        var existingSubs = await _context.Substitutions.ToListAsync(cancellationToken);
        var existingStats = await _context.MatchStatistics.ToListAsync(cancellationToken);

        foreach (var detail in DetailedMatches)
        {
            var match = matchesByKey.Values.FirstOrDefault(m =>
                m.Week == detail.Week &&
                m.HomeTeamId == FindTeamId(detail.HomeCode) &&
                m.AwayTeamId == FindTeamId(detail.AwayCode));

            if (match == null)
            {
                match = await _context.Matches
                    .Include(m => m.HomeTeam)
                    .Include(m => m.AwayTeam)
                    .FirstOrDefaultAsync(m =>
                        m.Week == detail.Week &&
                        m.HomeTeam.Code == detail.HomeCode &&
                        m.AwayTeam.Code == detail.AwayCode, cancellationToken);
            }

            if (match == null)
            {
                result.Conflict($"Detaylı maç bulunamadı: {detail.HomeCode}-{detail.AwayCode}.");
                continue;
            }

            var goals = existingGoals.Where(g => g.MatchId == match.Id).ToList();
            var cards = existingCards.Where(c => c.MatchId == match.Id).ToList();
            var substitutions = existingSubs.Where(s => s.MatchId == match.Id).ToList();
            var statistics = existingStats.Where(s => s.MatchId == match.Id).ToList();

            if (goals.Count + cards.Count + substitutions.Count + statistics.Count > 0)
            {
                if (goals.Count != detail.Goals ||
                    cards.Count != detail.Cards ||
                    substitutions.Count != detail.Substitutions ||
                    statistics.Count != 1)
                {
                    result.Conflict($"Detaylı maç kayıt sayıları farklı: {detail.HomeCode}-{detail.AwayCode}.");
                }
                else if (BuildFingerprint(match, goals, cards, substitutions, statistics) != detail.ExistingFingerprint &&
                         BuildFingerprint(BuildSyntheticPayload(match, detail)) !=
                         BuildFingerprint(match, goals, cards, substitutions, statistics))
                {
                    result.Conflict($"Detaylı maç içerik fingerprint'i farklı: {detail.HomeCode}-{detail.AwayCode}.");
                }
                else
                {
                    result.SkippedGoals += goals.Count;
                    result.SkippedCards += cards.Count;
                    result.SkippedSubstitutions += substitutions.Count;
                    result.SkippedStatistics += statistics.Count;
                }

                continue;
            }

            AddSyntheticDetails(match, BuildSyntheticPayload(match, detail), result);
        }
    }

    private int FindTeamId(string code)
    {
        var team = _context.Teams.Local.FirstOrDefault(t =>
            string.Equals(t.Code, code, StringComparison.OrdinalIgnoreCase));

        return team?.Id
            ?? throw new DemoSeedConflictException($"Seed takımı context içinde bulunamadı: {code}.");
    }

    private DetailPayload BuildSyntheticPayload(Match match, DetailSeed detail)
    {
        var homeCode = _context.Teams.Local.Single(t => t.Id == match.HomeTeamId).Code;
        var awayCode = _context.Teams.Local.Single(t => t.Id == match.AwayTeamId).Code;
        var payload = new DetailPayload();
        var goalIndex = 0;
        var homeGoals = match.HomeScore ?? 0;
        var awayGoals = match.AwayScore ?? 0;

        for (var i = 0; i < homeGoals; i++)
        {
            payload.Goals.Add(new GoalValue(homeCode, $"Demo Ev Oyuncusu {++goalIndex}", 10 + i * 18, null, null));
        }

        for (var i = 0; i < awayGoals; i++)
        {
            payload.Goals.Add(new GoalValue(awayCode, $"Demo Deplasman Oyuncusu {++goalIndex}", 25 + i * 18, null, null));
        }

        for (var i = goalIndex; i < detail.Goals; i++)
        {
            payload.Goals.Add(new GoalValue(homeCode, $"Demo Oyuncu {i + 1}", 70 + i, null, null));
        }

        for (var i = 0; i < detail.Cards; i++)
        {
            payload.Cards.Add(new CardValue(
                i % 2 == 0 ? homeCode : awayCode,
                $"Demo Kart Oyuncusu {i + 1}",
                20 + i * 7,
                i == detail.Cards - 1 && detail.Cards > 2 ? CardType.Red : CardType.Yellow,
                "demo"));
        }

        for (var i = 0; i < detail.Substitutions; i++)
        {
            payload.Substitutions.Add(new SubstitutionValue(
                i % 2 == 0 ? homeCode : awayCode,
                $"Demo Giren {i + 1}",
                $"Demo Çıkan {i + 1}",
                55 + i * 8));
        }

        payload.Statistic = new StatisticValue(
            50, 10, 8, 4, 3, 450, 390, 84, 81, 5, 4, 11, 12, 2, 2);
        return payload;
    }

    private void AddSyntheticDetails(Match match, DetailPayload payload, DemoSeedResult result)
    {
        var teamIds = _context.Teams.Local.ToDictionary(t => t.Code, t => t.Id, StringComparer.OrdinalIgnoreCase);

        foreach (var goal in payload.Goals)
        {
            _context.MatchGoals.Add(new MatchGoal
            {
                Match = match,
                TeamId = teamIds[goal.TeamCode],
                PlayerName = goal.PlayerName,
                Minute = goal.Minute,
                AssistPlayerName = goal.AssistPlayerName,
                Detail = goal.Detail
            });
        }

        foreach (var card in payload.Cards)
        {
            _context.MatchCards.Add(new MatchCard
            {
                Match = match,
                TeamId = teamIds[card.TeamCode],
                PlayerName = card.PlayerName,
                Minute = card.Minute,
                CardType = card.CardType,
                Reason = card.Reason
            });
        }

        foreach (var substitution in payload.Substitutions)
        {
            _context.Substitutions.Add(new Substitution
            {
                Match = match,
                TeamId = teamIds[substitution.TeamCode],
                PlayerIn = substitution.PlayerIn,
                PlayerOut = substitution.PlayerOut,
                Minute = substitution.Minute
            });
        }

        if (payload.Statistic is not { } statistic)
            throw new DemoSeedConflictException($"İstatistik seed verisi eksik: {match.Id}.");

        _context.MatchStatistics.Add(new MatchStatistic
        {
            Match = match,
            HomePossession = statistic.HomePossession,
            HomeShots = statistic.HomeShots,
            AwayShots = statistic.AwayShots,
            HomeShotsOnTarget = statistic.HomeShotsOnTarget,
            AwayShotsOnTarget = statistic.AwayShotsOnTarget,
            HomePasses = statistic.HomePasses,
            AwayPasses = statistic.AwayPasses,
            HomePassAccuracy = statistic.HomePassAccuracy,
            AwayPassAccuracy = statistic.AwayPassAccuracy,
            HomeCorners = statistic.HomeCorners,
            AwayCorners = statistic.AwayCorners,
            HomeFouls = statistic.HomeFouls,
            AwayFouls = statistic.AwayFouls,
            HomeOffsides = statistic.HomeOffsides,
            AwayOffsides = statistic.AwayOffsides
        });

        result.AddedGoals += payload.Goals.Count;
        result.AddedCards += payload.Cards.Count;
        result.AddedSubstitutions += payload.Substitutions.Count;
        result.AddedStatistics++;
    }

    private string BuildFingerprint(
        Match match,
        IEnumerable<MatchGoal> goals,
        IEnumerable<MatchCard> cards,
        IEnumerable<Substitution> substitutions,
        IEnumerable<MatchStatistic> statistics)
    {
        var teamCodes = _context.Teams.Local.ToDictionary(t => t.Id, t => t.Code);
        var lines = new List<string>();

        lines.AddRange(goals.OrderBy(g => g.Id).Select(g =>
            $"G|{teamCodes[g.TeamId]}|{g.PlayerName}|{g.Minute}|{g.AssistPlayerName ?? string.Empty}|{g.Detail ?? string.Empty}"));
        lines.AddRange(cards.OrderBy(c => c.Id).Select(c =>
            $"C|{teamCodes[c.TeamId]}|{c.PlayerName}|{c.Minute}|{(int)c.CardType}|{c.Reason ?? string.Empty}"));
        lines.AddRange(substitutions.OrderBy(s => s.Id).Select(s =>
            $"S|{teamCodes[s.TeamId]}|{s.PlayerIn}|{s.PlayerOut}|{s.Minute}"));
        lines.AddRange(statistics.OrderBy(s => s.Id).Select(s =>
            $"T|{s.HomePossession}|{s.HomeShots}|{s.AwayShots}|{s.HomeShotsOnTarget}|{s.AwayShotsOnTarget}|{s.HomePasses}|{s.AwayPasses}|{s.HomePassAccuracy}|{s.AwayPassAccuracy}|{s.HomeCorners}|{s.AwayCorners}|{s.HomeFouls}|{s.AwayFouls}|{s.HomeOffsides}|{s.AwayOffsides}"));

        return Hash(lines);
    }

    private string BuildFingerprint(DetailPayload payload)
    {
        var lines = new List<string>();
        lines.AddRange(payload.Goals.Select(g =>
            $"G|{g.TeamCode}|{g.PlayerName}|{g.Minute}|{g.AssistPlayerName ?? string.Empty}|{g.Detail ?? string.Empty}"));
        lines.AddRange(payload.Cards.Select(c =>
            $"C|{c.TeamCode}|{c.PlayerName}|{c.Minute}|{(int)c.CardType}|{c.Reason ?? string.Empty}"));
        lines.AddRange(payload.Substitutions.Select(s =>
            $"S|{s.TeamCode}|{s.PlayerIn}|{s.PlayerOut}|{s.Minute}"));
        if (payload.Statistic is { } stat)
        {
            lines.Add($"T|{stat.HomePossession}|{stat.HomeShots}|{stat.AwayShots}|{stat.HomeShotsOnTarget}|{stat.AwayShotsOnTarget}|{stat.HomePasses}|{stat.AwayPasses}|{stat.HomePassAccuracy}|{stat.AwayPassAccuracy}|{stat.HomeCorners}|{stat.AwayCorners}|{stat.HomeFouls}|{stat.AwayFouls}|{stat.HomeOffsides}|{stat.AwayOffsides}");
        }

        return Hash(lines);
    }

    private static string Hash(IEnumerable<string> lines)
    {
        var canonical = string.Join('\n', lines);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
    }

    private static void Apply(Team team, SeedTeam seed)
    {
        team.Name = seed.Name;
        team.Code = seed.Code;
        team.LogoUrl = seed.LogoUrl;
        team.City = seed.City;
        team.Region = seed.Region;
        team.Stadium = seed.Stadium;
        team.Capacity = seed.Capacity;
        team.FoundedYear = seed.FoundedYear;
        team.ColorA = seed.ColorA;
        team.ColorB = seed.ColorB;
        team.IsActive = seed.IsActive;
    }

    private static void Apply(Match match, SeedMatch seed, int homeTeamId, int awayTeamId)
    {
        match.HomeTeamId = homeTeamId;
        match.AwayTeamId = awayTeamId;
        match.Week = seed.Week;
        match.MatchDate = seed.MatchDate;
        match.HomeScore = seed.HomeScore;
        match.AwayScore = seed.AwayScore;
        match.Status = seed.Status;
        match.Stadium = seed.Stadium;
        match.Minute = seed.Minute;
        match.Note = seed.Note;
        match.Referee = seed.Referee;
        match.Attendance = seed.Attendance;
    }

    private static bool Equivalent(Team team, SeedTeam seed)
    {
        return team.Name == seed.Name &&
               team.Code == seed.Code &&
               team.LogoUrl == seed.LogoUrl &&
               team.City == seed.City &&
               team.Region == seed.Region &&
               team.Stadium == seed.Stadium &&
               team.Capacity == seed.Capacity &&
               team.FoundedYear == seed.FoundedYear &&
               team.ColorA == seed.ColorA &&
               team.ColorB == seed.ColorB &&
               team.IsActive == seed.IsActive;
    }

    private static bool Equivalent(Match match, SeedMatch seed, int homeTeamId, int awayTeamId)
    {
        return match.HomeTeamId == homeTeamId &&
               match.AwayTeamId == awayTeamId &&
               match.Week == seed.Week &&
               match.MatchDate == seed.MatchDate &&
               match.HomeScore == seed.HomeScore &&
               match.AwayScore == seed.AwayScore &&
               match.Status == seed.Status &&
               match.Stadium == seed.Stadium &&
               match.Minute == seed.Minute &&
               match.Note == seed.Note &&
               match.Referee == seed.Referee &&
               match.Attendance == seed.Attendance;
    }

    private static string MatchKey(int week, int homeTeamId, int awayTeamId)
    {
        return $"{week}:{homeTeamId}:{awayTeamId}";
    }

    private sealed record SeedTeam(
        string Name,
        string Code,
        string? LogoUrl,
        string City,
        TeamRegion Region,
        string Stadium,
        int Capacity,
        int FoundedYear,
        string ColorA,
        string ColorB,
        bool IsActive);

    private sealed record SeedMatch(
        string HomeCode,
        string AwayCode,
        int Week,
        DateTime MatchDate,
        int? HomeScore,
        int? AwayScore,
        MatchStatus Status,
        string Stadium,
        int? Minute,
        string? Note,
        string? Referee,
        int? Attendance);

    private sealed record DetailSeed(
        string HomeCode,
        string AwayCode,
        int Week,
        int Goals,
        int Cards,
        int Substitutions,
        string ExistingFingerprint);

    private sealed class DetailPayload
    {
        public List<GoalValue> Goals { get; } = new();
        public List<CardValue> Cards { get; } = new();
        public List<SubstitutionValue> Substitutions { get; } = new();
        public StatisticValue? Statistic { get; set; }
    }

    private sealed record GoalValue(
        string TeamCode,
        string PlayerName,
        int Minute,
        string? AssistPlayerName,
        string? Detail);

    private sealed record CardValue(
        string TeamCode,
        string PlayerName,
        int Minute,
        CardType CardType,
        string? Reason);

    private sealed record SubstitutionValue(
        string TeamCode,
        string PlayerIn,
        string PlayerOut,
        int Minute);

    private sealed record StatisticValue(
        int HomePossession,
        int HomeShots,
        int AwayShots,
        int HomeShotsOnTarget,
        int AwayShotsOnTarget,
        int HomePasses,
        int AwayPasses,
        int HomePassAccuracy,
        int AwayPassAccuracy,
        int HomeCorners,
        int AwayCorners,
        int HomeFouls,
        int AwayFouls,
        int HomeOffsides,
        int AwayOffsides);
}

public sealed class DemoSeedResult
{
    public DemoSeedResult(string databaseName)
    {
        DatabaseName = databaseName;
    }

    public string DatabaseName { get; }
    public int AddedTeams { get; set; }
    public int SkippedTeams { get; set; }
    public int AddedMatches { get; set; }
    public int SkippedMatches { get; set; }
    public int AddedGoals { get; set; }
    public int SkippedGoals { get; set; }
    public int AddedCards { get; set; }
    public int SkippedCards { get; set; }
    public int AddedSubstitutions { get; set; }
    public int SkippedSubstitutions { get; set; }
    public int AddedStatistics { get; set; }
    public int SkippedStatistics { get; set; }
    public int UpdatedRecords => 0;
    public int DeletedRecords => 0;
    public int DuplicateRecords => 0;
    public List<string> Conflicts { get; } = new();

    public void Conflict(string message)
    {
        Conflicts.Add(message);
        throw new DemoSeedConflictException(message);
    }

    public string ToSummary()
    {
        return string.Join(Environment.NewLine,
            $"Demo seed tamamlandı. Database: {DatabaseName}",
            $"Teams added/skipped: {AddedTeams}/{SkippedTeams}",
            $"Matches added/skipped: {AddedMatches}/{SkippedMatches}",
            $"Goals added/skipped: {AddedGoals}/{SkippedGoals}",
            $"Cards added/skipped: {AddedCards}/{SkippedCards}",
            $"Substitutions added/skipped: {AddedSubstitutions}/{SkippedSubstitutions}",
            $"Statistics added/skipped: {AddedStatistics}/{SkippedStatistics}",
            $"Updated: {UpdatedRecords}",
            $"Deleted: {DeletedRecords}",
            $"Duplicates: {DuplicateRecords}",
            $"Conflicts: {Conflicts.Count}");
    }
}

public sealed class DemoSeedConflictException : Exception
{
    public DemoSeedConflictException(string message) : base(message)
    {
    }
}

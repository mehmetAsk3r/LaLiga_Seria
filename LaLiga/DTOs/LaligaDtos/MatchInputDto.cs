using System.ComponentModel.DataAnnotations;
using LaLiga.Entities;

namespace LaLiga.DTOs
{
    public class MatchInputDto
    {
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }

        [Range(1, 38, ErrorMessage = "Hafta 1 ile 38 arasında olmalı.")]
        public int Week { get; set; }

        public DateTime MatchDate { get; set; }

        [Range(0, 99, ErrorMessage = "Skor 0 ile 99 arasında olmalı.")]
        public int? HomeScore { get; set; }

        [Range(0, 99, ErrorMessage = "Skor 0 ile 99 arasında olmalı.")]
        public int? AwayScore { get; set; }

        [EnumDataType(typeof(MatchStatus), ErrorMessage = "Geçersiz maç durumu.")]
        public MatchStatus Status { get; set; }

        [Required(ErrorMessage = "Stadyum adı zorunludur."), MaxLength(100, ErrorMessage = "Stadyum adı en fazla 100 karakter olabilir.")]
        public string Stadium { get; set; } = string.Empty;

        // Canlı maçta oynanan dakika
        [Range(1, 130, ErrorMessage = "Dakika 1 ile 130 arasında olmalı.")]
        public int? Minute { get; set; }

        [MaxLength(200, ErrorMessage = "Not en fazla 200 karakter olabilir.")]
        public string? Note { get; set; }

        [MaxLength(100, ErrorMessage = "Hakem adı en fazla 100 karakter olabilir.")]
        public string? Referee { get; set; }

        [Range(0, 200000, ErrorMessage = "Seyirci sayısı 0 ile 200.000 arasında olmalı.")]
        public int? Attendance { get; set; }
    }
}

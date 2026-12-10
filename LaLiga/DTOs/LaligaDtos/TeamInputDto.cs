using System.ComponentModel.DataAnnotations;
using LaLiga.Entities;

namespace LaLiga.DTOs
{
    public class TeamInputDto
    {
        [Required(ErrorMessage = "Takım adı zorunludur."), StringLength(40, MinimumLength = 2, ErrorMessage = "Takım adı 2 ile 40 karakter arasında olmalı.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kısa ad zorunludur."), RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Kısa ad tam olarak 3 harften oluşmalı.")]
        public string Code { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Logo adresi en fazla 500 karakter olabilir.")]
        public string? LogoUrl { get; set; }

        [Required(ErrorMessage = "Şehir zorunludur."), MaxLength(100, ErrorMessage = "Şehir adı en fazla 100 karakter olabilir.")]
        public string City { get; set; } = string.Empty;

        [EnumDataType(typeof(TeamRegion), ErrorMessage = "Geçersiz bölge.")]
        public TeamRegion Region { get; set; }

        [Required(ErrorMessage = "Stadyum adı zorunludur."), MaxLength(100, ErrorMessage = "Stadyum adı en fazla 100 karakter olabilir.")]
        public string Stadium { get; set; } = string.Empty;

        [Range(1000, 100000, ErrorMessage = "Kapasite 1.000 ile 100.000 arasında olmalı.")]
        public int Capacity { get; set; }

        [Range(1850, 2026, ErrorMessage = "Kuruluş yılı 1850 ile 2026 arasında olmalı.")]
        public int FoundedYear { get; set; }

        [Required(ErrorMessage = "Ana renk zorunludur."), RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Renk #RRGGBB biçiminde olmalı.")]
        public string ColorA { get; set; } = string.Empty;

        [Required(ErrorMessage = "İkinci renk zorunludur."), RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Renk #RRGGBB biçiminde olmalı.")]
        public string ColorB { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}

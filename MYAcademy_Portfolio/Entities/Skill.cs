using System.ComponentModel.DataAnnotations;

namespace MYAcademy_Portfolio.Entities
{
    public class Skill
    {
        public int SkillId { get; set; }

        [Required(ErrorMessage = "Grup Adı Zorunludur.")]
        [StringLength(100, ErrorMessage = "Grup Adı 100 karakterden uzun olamaz.")]
        public string Title { get; set; }        // Backend Development

        [Required(ErrorMessage = "Açıklama Zorunludur.")]
        [StringLength(500, ErrorMessage = "Açıklama 500 karakterden uzun olamaz.")]
        public string Description { get; set; }  // Güvenli, modüler ve ...

        [Required(ErrorMessage = "İkon zorunludur.")]
        [StringLength(50)]
        public string Icon { get; set; }         // bi-hdd-network

        [Required(ErrorMessage = "Renk seçiniz.")]
        [StringLength(20)]
        public string IconColor { get; set; }    // purple / blue / mint / peach

        [Required(ErrorMessage = "En az bir yetenek giriniz.")]
        [StringLength(500)]
        public string SkillItems { get; set; }   // C#, ASP.NET Core, Web API

        public bool IsActive { get; set; }
    }
}

// Models/StudentAchievement.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentAchievement
    {
        [Key]
        public int AchievementId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(200)]
        public string? IssuingOrganization { get; set; }

        public int? YearReceived { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
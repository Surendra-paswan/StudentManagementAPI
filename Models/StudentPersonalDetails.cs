// Models/StudentPersonalDetails.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentPersonalDetails
    {
        [Key]
        public int PersonalDetailId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [StringLength(50)]
        public string? Religion { get; set; }

        [StringLength(50)]
        public string? Ethnicity { get; set; }

        [StringLength(20)]
        public string? DisabilityStatus { get; set; }

        [StringLength(100)]
        public string? DisabilityType { get; set; }

        public decimal? DisabilityPercentage { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
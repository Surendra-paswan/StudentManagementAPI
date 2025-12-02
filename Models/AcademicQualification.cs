// Models/AcademicQualification.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class AcademicQualification
    {
        [Key]
        public int QualificationId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string Qualification { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string BoardUniversity { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string InstitutionName { get; set; } = string.Empty;

        [Required]
        public int PassedYear { get; set; }

        [StringLength(20)]
        public string? DivisionGPA { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
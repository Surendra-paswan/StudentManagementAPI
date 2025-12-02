// Models/StudentEnrollment.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentEnrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ProgramId { get; set; }

        public int? FeeCategoryId { get; set; }

        [Required]
        [StringLength(20)]
        public string AcademicYear { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Semester { get; set; } = string.Empty;

        [StringLength(10)]
        public string? Section { get; set; }

        [StringLength(20)]
        public string? RollNumber { get; set; }

        [StringLength(50)]
        public string? RegistrationNumber { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        [Required]
        [StringLength(20)]
        public string AcademicStatus { get; set; } = "Active";

        public virtual Student Student { get; set; } = null!;
        public virtual AcademicProgram Program { get; set; } = null!;
        public virtual FeeCategory? FeeCategory { get; set; }
    }
}
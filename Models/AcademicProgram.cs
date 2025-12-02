// Models/AcademicProgram.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class AcademicProgram
    {
        [Key]
        public int ProgramId { get; set; }

        [Required]
        [StringLength(100)]
        public string Faculty { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ProgramName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string CourseLevel { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
    }
}
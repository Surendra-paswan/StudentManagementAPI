using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateAcademicProgramRequest
    {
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
    }
    public class UpdateAcademicProgramRequest : CreateAcademicProgramRequest
    {
        [Required]
        public int ProgramId { get; set; }
    }
}

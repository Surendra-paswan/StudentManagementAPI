// DTOs/Requests/CreateAcademicQualificationRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateAcademicQualificationRequest
    {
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
        [Range(1900, 2100)]
        public int PassedYear { get; set; }

        [StringLength(20)]
        public string? DivisionGPA { get; set; }
    }
}
// DTOs/Requests/CreateAchievementRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateAchievementRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(200)]
        public string? IssuingOrganization { get; set; }

        [Range(1900, 2100)]
        public int? YearReceived { get; set; }
    }
}
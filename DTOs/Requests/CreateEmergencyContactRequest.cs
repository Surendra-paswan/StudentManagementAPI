// DTOs/Requests/CreateEmergencyContactRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateEmergencyContactRequest
    {
        [Required]
        [StringLength(100)]
        public string ContactName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Relation { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string ContactNumber { get; set; } = string.Empty;
    }
}
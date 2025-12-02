// DTOs/Requests/CreateBiometricRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateBiometricRequest
    {
        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [StringLength(5)]
        public string? BloodGroup { get; set; }

        [StringLength(20)]
        public string? MaritalStatus { get; set; }
    }
}
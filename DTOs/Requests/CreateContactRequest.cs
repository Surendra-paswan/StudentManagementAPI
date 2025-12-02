// DTOs/Requests/CreateContactRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateContactRequest
    {
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? AlternateEmail { get; set; }

        [Required]
        [StringLength(15)]
        public string PrimaryMobile { get; set; } = string.Empty;

        [StringLength(15)]
        public string? SecondaryMobile { get; set; }
    }
}
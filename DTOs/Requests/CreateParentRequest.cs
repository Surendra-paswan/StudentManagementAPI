// DTOs/Requests/CreateParentRequest.cs (Updated with proper namespace)
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateParentRequest
    {
        [Required]
        [StringLength(10)]
        public string ParentType { get; set; } = string.Empty; // Father or Mother

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Occupation { get; set; }

        [StringLength(50)]
        public string? Designation { get; set; }

        [StringLength(100)]
        public string? Organization { get; set; }

        [StringLength(15)]
        public string? MobileNumber { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }
    }
}
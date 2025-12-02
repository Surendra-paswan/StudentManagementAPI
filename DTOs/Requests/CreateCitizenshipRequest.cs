// DTOs/Requests/CreateCitizenshipRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateCitizenshipRequest
    {
        [Required]
        [StringLength(20)]
        public string CitizenshipNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Nationality { get; set; } = "Nepali";

        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        [StringLength(50)]
        public string IssueDistrict { get; set; } = string.Empty;
    }
}
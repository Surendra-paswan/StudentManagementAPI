// DTOs/Requests/CreateDeclarationRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateDeclarationRequest
    {
        [Required]
        public bool IsAgreed { get; set; }

        [StringLength(100)]
        public string? Place { get; set; }

        public DateTime DeclarationDate { get; set; } = DateTime.UtcNow;
    }
}
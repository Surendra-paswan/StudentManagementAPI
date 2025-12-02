// DTOs/Requests/CreateFamilyIncomeRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateFamilyIncomeRequest
    {
        [Required]
        [StringLength(50)]
        public string AnnualIncomeRange { get; set; } = string.Empty;
    }
}
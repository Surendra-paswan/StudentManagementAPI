// DTOs/Requests/CreateExtracurricularInterestRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateExtracurricularInterestRequest
    {
        [Required]
        [StringLength(50)]
        public string InterestType { get; set; } = string.Empty;

        [StringLength(100)]
        public string? OtherSpecification { get; set; }
    }
}
// DTOs/Requests/CreatePersonalDetailRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreatePersonalDetailRequest
    {
        [StringLength(50)]
        public string? Religion { get; set; }

        [StringLength(50)]
        public string? Ethnicity { get; set; }

        [StringLength(20)]
        public string? DisabilityStatus { get; set; }

        [StringLength(100)]
        public string? DisabilityType { get; set; }

        [Range(0, 100)]
        public decimal? DisabilityPercentage { get; set; }
    }
}
// DTOs/Requests/CreateAccommodationRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateAccommodationRequest
    {
        [Required]
        [StringLength(20)]
        public string AccommodationType { get; set; } = string.Empty; // Hosteller or Day Scholar
    }
}
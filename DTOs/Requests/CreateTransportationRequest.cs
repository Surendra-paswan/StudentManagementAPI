// DTOs/Requests/CreateTransportationRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateTransportationRequest
    {
        [Required]
        [StringLength(50)]
        public string TransportationMethod { get; set; } = string.Empty;
    }
}
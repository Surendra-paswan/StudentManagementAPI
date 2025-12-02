// DTOs/Requests/CreateAddressRequest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateAddressRequest
    {
        [Required]
        [StringLength(20)]
        public string AddressType { get; set; } = string.Empty; // Permanent or Temporary

        [Required]
        [StringLength(50)]
        public string Province { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string District { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Municipality { get; set; } = string.Empty;

        [Required]
        [Range(1, 35)]
        public int WardNumber { get; set; }

        [StringLength(200)]
        public string? ToleStreet { get; set; }

        [StringLength(50)]
        public string? HouseNumber { get; set; }

        public bool IsSameAsPermanent { get; set; }
    }
}
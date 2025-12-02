// Models/Address.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Address
    {
        [Key]
        public int AddressId { get; set; }

        [Required]
        public int StudentId { get; set; }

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
        public int WardNumber { get; set; }

        [StringLength(200)]
        public string? ToleStreet { get; set; }

        [StringLength(50)]
        public string? HouseNumber { get; set; }

        public bool IsSameAsPermanent { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
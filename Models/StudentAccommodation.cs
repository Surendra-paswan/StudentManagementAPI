// Models/StudentAccommodation.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentAccommodation
    {
        [Key]
        public int AccommodationId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(20)]
        public string AccommodationType { get; set; } = string.Empty; // Hosteller or Day Scholar

        public virtual Student Student { get; set; } = null!;
    }
}
// Models/StudentTransportation.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentTransportation
    {
        [Key]
        public int TransportId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string TransportationMethod { get; set; } = string.Empty;

        public virtual Student Student { get; set; } = null!;
    }
}
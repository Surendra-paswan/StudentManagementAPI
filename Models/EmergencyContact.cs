// Models/EmergencyContact.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class EmergencyContact
    {
        [Key]
        public int EmergencyContactId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string ContactName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Relation { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string ContactNumber { get; set; } = string.Empty;

        public virtual Student Student { get; set; } = null!;
    }
}
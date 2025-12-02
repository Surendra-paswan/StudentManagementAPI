// Models/Guardian.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Guardian
    {
        [Key]
        public int GuardianId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Relation { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Occupation { get; set; }

        [StringLength(15)]
        public string? MobileNumber { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
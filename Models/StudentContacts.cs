// Models/StudentContacts.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentContacts
    {
        [Key]
        public int ContactId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? AlternateEmail { get; set; }

        [Required]
        [StringLength(15)]
        public string PrimaryMobile { get; set; } = string.Empty;

        [StringLength(15)]
        public string? SecondaryMobile { get; set; }

        // Navigation Property
        public virtual Student Student { get; set; } = null!;
    }
}
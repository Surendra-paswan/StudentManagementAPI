// Models/Parent.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Parent
    {
        [Key]
        public int ParentId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(10)]
        public string ParentType { get; set; } = string.Empty; // Father or Mother

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Occupation { get; set; }

        [StringLength(50)]
        public string? Designation { get; set; }

        [StringLength(100)]
        public string? Organization { get; set; }

        [StringLength(15)]
        public string? MobileNumber { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
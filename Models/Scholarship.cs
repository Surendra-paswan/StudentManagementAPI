// Models/Scholarship.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Scholarship
    {
        [Key]
        public int ScholarshipId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string ScholarshipType { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ProviderName { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
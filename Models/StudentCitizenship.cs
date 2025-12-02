// Models/StudentCitizenship.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentCitizenship
    {
        [Key]
        public int CitizenshipId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(20)]
        public string CitizenshipNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Nationality { get; set; } = "Nepali";

        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        [StringLength(50)]
        public string IssueDistrict { get; set; } = string.Empty;

        // Navigation Property
        public virtual Student Student { get; set; } = null!;
    }
}
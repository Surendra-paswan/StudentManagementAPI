// Models/ExtracurricularInterest.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class ExtracurricularInterest
    {
        [Key]
        public int InterestId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string InterestType { get; set; } = string.Empty;

        [StringLength(100)]
        public string? OtherSpecification { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
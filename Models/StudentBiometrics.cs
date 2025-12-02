// Models/StudentBiometrics.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentBiometrics
    {
        [Key]
        public int BiometricId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [StringLength(5)]
        public string? BloodGroup { get; set; }

        [StringLength(20)]
        public string? MaritalStatus { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
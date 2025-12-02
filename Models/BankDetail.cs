// Models/BankDetail.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class BankDetail
    {
        [Key]
        public int BankId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string AccountHolderName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string BankName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Branch { get; set; } = string.Empty;

        public virtual Student Student { get; set; } = null!;
    }
}
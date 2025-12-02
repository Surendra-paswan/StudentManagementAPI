// Models/FamilyIncome.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class FamilyIncome
    {
        [Key]
        public int IncomeId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string AnnualIncomeRange { get; set; } = string.Empty;

        public virtual Student Student { get; set; } = null!;
    }
}
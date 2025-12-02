// Models/Declaration.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Declaration
    {
        [Key]
        public int DeclarationId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public string DeclarationText { get; set; } = "I hereby declare that all the information provided above is true and correct to the best of my knowledge.";

        [Required]
        public bool IsAgreed { get; set; }

        [Required]
        public DateTime DeclarationDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? Place { get; set; }

        public virtual Student Student { get; set; } = null!;
    }
}
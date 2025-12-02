// Models/FeeCategory.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class FeeCategory
    {
        [Key]
        public int FeeCategoryId { get; set; }

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        public virtual ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
    }
}
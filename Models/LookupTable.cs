// Models/LookupTable.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class LookupTable
    {
        [Key]
        public int LookupId { get; set; }

        [Required]
        [StringLength(50)]
        public string LookupType { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LookupValue { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
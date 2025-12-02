// Models/StudentDocument.cs
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class StudentDocument
    {
        [Key]
        public int DocumentId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string? EntityType { get; set; } // Student, Qualification, Academic

        public int? EntityId { get; set; } // QualificationId, etc.

        public virtual Student Student { get; set; } = null!;
    }
}
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateFeeCategoryRequest
    {
        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;
    }
    public class UpdateFeeCategoryRequest : CreateFeeCategoryRequest
    {
        [Required]
        public int FeeCategoryId { get; set; }
    }
}

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateScholarshipRequest
    {
        public string ScholarshipType { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}

// DTOs/Responses/AdditionalResponses.cs
namespace StudentManagementAPI.DTOs.Responses
{
    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int ProgramId { get; set; }
        public int FeeCategoryId { get; set; }
        public string AcademicYear { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public string? Section { get; set; }
        public string? RollNumber { get; set; }
        public string? RegistrationNumber { get; set; }
        public DateTime EnrollDate { get; set; }
        public string AcademicStatus { get; set; } = "Active";
    }

    public class ScholarshipResponse
    {
        public int ScholarshipId { get; set; }
        public string ScholarshipType { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class BankDetailResponse
    {
        public int BankId { get; set; }
        public string AccountHolderName { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
    }
}
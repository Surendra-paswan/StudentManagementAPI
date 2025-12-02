namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateEnrollmentRequest
    {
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
}

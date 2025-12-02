// DTOs/Responses/StudentResponse.cs
namespace StudentManagementAPI.DTOs.Responses
{
    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string PlaceOfBirth { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public CitizenshipResponse? Citizenship { get; set; }
        public ContactResponse? Contacts { get; set; }
        public BiometricResponse? Biometrics { get; set; }
        public PersonalDetailResponse? PersonalDetails { get; set; }
        public List<AddressResponse> Addresses { get; set; } = new();
        public List<EmergencyContactResponse> EmergencyContacts { get; set; } = new();
        public List<ParentResponse> Parents { get; set; } = new();
        public List<GuardianResponse> Guardians { get; set; } = new();
        public FamilyIncomeResponse? FamilyIncome { get; set; }
        public List<AcademicQualificationResponse> AcademicQualifications { get; set; } = new();
        public List<ExtracurricularInterestResponse> ExtracurricularInterests { get; set; } = new();
        public List<AchievementResponse> Achievements { get; set; } = new();
        public AccommodationResponse? Accommodation { get; set; }
        public TransportationResponse? Transportation { get; set; }
        public List<DocumentResponse> Documents { get; set; } = new();
        public DeclarationResponse? Declaration { get; set; }

        //public List<EnrollmentResponse> Enrollments { get; set; } = new();
        //public List<ScholarshipResponse> Scholarships { get; set; } = new();
        //public BankDetailResponse? BankDetails { get; set; }
    }

    public class CitizenshipResponse
    {
        public int CitizenshipId { get; set; }
        public string CitizenshipNumber { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public string IssueDistrict { get; set; } = string.Empty;
    }

    public class ContactResponse
    {
        public int ContactId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? AlternateEmail { get; set; }
        public string PrimaryMobile { get; set; } = string.Empty;
        public string? SecondaryMobile { get; set; }
    }

    public class BiometricResponse
    {
        public int BiometricId { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string? BloodGroup { get; set; }
        public string? MaritalStatus { get; set; }
    }

    public class PersonalDetailResponse
    {
        public int PersonalDetailId { get; set; }
        public string? Religion { get; set; }
        public string? Ethnicity { get; set; }
        public string? DisabilityStatus { get; set; }
        public string? DisabilityType { get; set; }
        public decimal? DisabilityPercentage { get; set; }
    }

    public class AddressResponse
    {
        public int AddressId { get; set; }
        public string AddressType { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Municipality { get; set; } = string.Empty;
        public int WardNumber { get; set; }
        public string? ToleStreet { get; set; }
        public string? HouseNumber { get; set; }
        public bool IsSameAsPermanent { get; set; }
    }

    public class EmergencyContactResponse
    {
        public int EmergencyContactId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
    }

    public class ParentResponse
    {
        public int ParentId { get; set; }
        public string ParentType { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Occupation { get; set; }
        public string? Designation { get; set; }
        public string? Organization { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
    }

    public class GuardianResponse
    {
        public int GuardianId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
        public string? Occupation { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
    }

    public class FamilyIncomeResponse
    {
        public int IncomeId { get; set; }
        public string AnnualIncomeRange { get; set; } = string.Empty;
    }

    public class AcademicQualificationResponse
    {
        public int QualificationId { get; set; }
        public string Qualification { get; set; } = string.Empty;
        public string BoardUniversity { get; set; } = string.Empty;
        public string InstitutionName { get; set; } = string.Empty;
        public int PassedYear { get; set; }
        public string? DivisionGPA { get; set; }
    }

    public class ExtracurricularInterestResponse
    {
        public int InterestId { get; set; }
        public string InterestType { get; set; } = string.Empty;
        public string? OtherSpecification { get; set; }
    }

    public class AchievementResponse
    {
        public int AchievementId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? IssuingOrganization { get; set; }
        public int? YearReceived { get; set; }
    }

    public class AccommodationResponse
    {
        public int AccommodationId { get; set; }
        public string AccommodationType { get; set; } = string.Empty;
    }

    public class TransportationResponse
    {
        public int TransportId { get; set; }
        public string TransportationMethod { get; set; } = string.Empty;
    }

    public class DocumentResponse
    {
        public int DocumentId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
    }

    public class DeclarationResponse
    {
        public int DeclarationId { get; set; }
        public string DeclarationText { get; set; } = string.Empty;
        public bool IsAgreed { get; set; }
        public DateTime DeclarationDate { get; set; }
        public string? Place { get; set; }
    }
}
// DTOs/Requests/CreateStudentRequest.cs (FIXED)
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateStudentRequest
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(100)]
        public string PlaceOfBirth { get; set; } = string.Empty;

        // Citizenship Details
        public CreateCitizenshipRequest? Citizenship { get; set; }

        // Contact Details
        public CreateContactRequest? Contacts { get; set; }

        // Biometric Details
        public CreateBiometricRequest? Biometrics { get; set; }

        // Personal Details
        public CreatePersonalDetailRequest? PersonalDetails { get; set; }

        // Addresses
        public List<CreateAddressRequest> Addresses { get; set; } = new();

        // Emergency Contacts
        public List<CreateEmergencyContactRequest> EmergencyContacts { get; set; } = new();

        // Parents
        public List<CreateParentRequest> Parents { get; set; } = new();

        // Guardians
        public List<CreateGuardianRequest> Guardians { get; set; } = new();

        // Family Income
        public CreateFamilyIncomeRequest? FamilyIncome { get; set; }

        // Academic Qualifications
        public List<CreateAcademicQualificationRequest> AcademicQualifications { get; set; } = new();

        // Extracurricular Interests
        public List<CreateExtracurricularInterestRequest> ExtracurricularInterests { get; set; } = new();

        // Achievements
        public List<CreateAchievementRequest> Achievements { get; set; } = new();

        // Accommodation & Transportation
        public CreateAccommodationRequest? Accommodation { get; set; }
        public CreateTransportationRequest? Transportation { get; set; }

        // Declaration
        public CreateDeclarationRequest? Declaration { get; set; }

        public CreateEnrollmentRequest? Enrollment { get; set; }
        public CreateScholarshipRequest? Scholarship { get; set; }
        public CreateBankDetailRequest? BankDetail { get; set; }
        public List<CreateDocumentRequest>? Documents { get; set; }
    }

    public class UpdateStudentRequest : CreateStudentRequest
    {
        [Required]
        public int StudentId { get; set; }
    }
}
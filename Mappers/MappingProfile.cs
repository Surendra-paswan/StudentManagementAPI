// Mappers/MappingProfile.cs (Updated)
using AutoMapper;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Request to Entity mappings
            CreateMap<CreateStudentRequest, Student>()
                .ForMember(dest => dest.Documents, opt => opt.Ignore()) // We'll handle this manually
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore()) // We'll handle this manually
                .ForMember(dest => dest.Scholarships, opt => opt.Ignore()) // We'll handle this manually
                .ForMember(dest => dest.BankDetails, opt => opt.Ignore()); // We'll handle this manually

            CreateMap<UpdateStudentRequest, Student>()
                //.ForMember(dest => dest.Documents, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore())
                .ForMember(dest => dest.Scholarships, opt => opt.Ignore())
                .ForMember(dest => dest.BankDetails, opt => opt.Ignore());

            // Map the new DTOs
            CreateMap<CreateEnrollmentRequest, StudentEnrollment>();
            CreateMap<CreateScholarshipRequest, Scholarship>();
            CreateMap<CreateBankDetailRequest, BankDetail>();
            CreateMap<CreateDocumentRequest, StudentDocument>();

            // Existing mappings...
            CreateMap<CreateCitizenshipRequest, StudentCitizenship>();
            CreateMap<CreateContactRequest, StudentContacts>();
            CreateMap<CreateBiometricRequest, StudentBiometrics>();
            CreateMap<CreatePersonalDetailRequest, StudentPersonalDetails>();
            CreateMap<CreateAddressRequest, Address>();
            CreateMap<CreateEmergencyContactRequest, EmergencyContact>();
            CreateMap<CreateParentRequest, Parent>();
            CreateMap<CreateGuardianRequest, Guardian>();
            CreateMap<CreateFamilyIncomeRequest, FamilyIncome>();
            CreateMap<CreateAcademicQualificationRequest, AcademicQualification>();
            CreateMap<CreateExtracurricularInterestRequest, ExtracurricularInterest>();
            CreateMap<CreateAchievementRequest, StudentAchievement>();
            CreateMap<CreateAccommodationRequest, StudentAccommodation>();
            CreateMap<CreateTransportationRequest, StudentTransportation>();
            CreateMap<CreateDeclarationRequest, Declaration>();
            CreateMap<CreateAcademicProgramRequest, AcademicProgram>();
            CreateMap<CreateFeeCategoryRequest, FeeCategory>();

            // Entity to Response mappings
            CreateMap<Student, StudentResponse>();
            CreateMap<StudentCitizenship, CitizenshipResponse>();
            CreateMap<StudentContacts, ContactResponse>();
            CreateMap<StudentBiometrics, BiometricResponse>();
            CreateMap<StudentPersonalDetails, PersonalDetailResponse>();
            CreateMap<Address, AddressResponse>();
            CreateMap<EmergencyContact, EmergencyContactResponse>();
            CreateMap<Parent, ParentResponse>();
            CreateMap<Guardian, GuardianResponse>();
            CreateMap<FamilyIncome, FamilyIncomeResponse>();
            CreateMap<AcademicQualification, AcademicQualificationResponse>();
            CreateMap<ExtracurricularInterest, ExtracurricularInterestResponse>();
            CreateMap<StudentAchievement, AchievementResponse>();
            CreateMap<StudentAccommodation, AccommodationResponse>();
            CreateMap<StudentTransportation, TransportationResponse>();
            CreateMap<StudentDocument, DocumentResponse>();
            CreateMap<Declaration, DeclarationResponse>();
            CreateMap<StudentEnrollment, EnrollmentResponse>();
            CreateMap<Scholarship, ScholarshipResponse>();
            CreateMap<BankDetail, BankDetailResponse>();
            CreateMap<LookupTable, LookupResponse>();

            // Lookup mappings
            CreateMap<CreateLookupRequest, LookupTable>();
        }
    }
}
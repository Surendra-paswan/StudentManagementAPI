// UnitOfWork/IUnitOfWork.cs
using StudentManagementAPI.Models;
using StudentManagementAPI.Repository;

namespace StudentManagementAPI.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        // Repository Properties
        IStudentRepository Students { get; }
        IGenericRepository<StudentCitizenship> StudentCitizenships { get; }
        IGenericRepository<StudentContacts> StudentContacts { get; }
        IGenericRepository<StudentBiometrics> StudentBiometrics { get; }
        IGenericRepository<StudentPersonalDetails> StudentPersonalDetails { get; }
        IGenericRepository<Address> Addresses { get; }
        IGenericRepository<EmergencyContact> EmergencyContacts { get; }
        IGenericRepository<Parent> Parents { get; }
        IGenericRepository<Guardian> Guardians { get; }
        IGenericRepository<FamilyIncome> FamilyIncomes { get; }
        IGenericRepository<AcademicProgram> AcademicPrograms { get; }
        IGenericRepository<StudentEnrollment> StudentEnrollments { get; }
        IGenericRepository<AcademicQualification> AcademicQualifications { get; }
        IGenericRepository<FeeCategory> FeeCategories { get; }
        IGenericRepository<Scholarship> Scholarships { get; }
        IGenericRepository<BankDetail> BankDetails { get; }
        IGenericRepository<ExtracurricularInterest> ExtracurricularInterests { get; }
        IGenericRepository<StudentAchievement> StudentAchievements { get; }
        IGenericRepository<StudentAccommodation> StudentAccommodations { get; }
        IGenericRepository<StudentTransportation> StudentTransportations { get; }
        IGenericRepository<StudentDocument> StudentDocuments { get; }
        IGenericRepository<Declaration> Declarations { get; }
        IGenericRepository<LookupTable> LookupTables { get; }

        // Methods
        Task<int> CompleteAsync();
        void BeginTransaction();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
// UnitOfWork/UnitOfWork.cs
using Microsoft.EntityFrameworkCore.Storage;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using StudentManagementAPI.Repository;

namespace StudentManagementAPI.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        // Repository instances
        private IStudentRepository _students;
        private IGenericRepository<StudentCitizenship> _studentCitizenships;
        private IGenericRepository<StudentContacts> _studentContacts;
        private IGenericRepository<StudentBiometrics> _studentBiometrics;
        private IGenericRepository<StudentPersonalDetails> _studentPersonalDetails;
        private IGenericRepository<Address> _addresses;
        private IGenericRepository<EmergencyContact> _emergencyContacts;
        private IGenericRepository<Parent> _parents;
        private IGenericRepository<Guardian> _guardians;
        private IGenericRepository<FamilyIncome> _familyIncomes;
        private IGenericRepository<AcademicProgram> _academicPrograms;
        private IGenericRepository<StudentEnrollment> _studentEnrollments;
        private IGenericRepository<AcademicQualification> _academicQualifications;
        private IGenericRepository<FeeCategory> _feeCategories;
        private IGenericRepository<Scholarship> _scholarships;
        private IGenericRepository<BankDetail> _bankDetails;
        private IGenericRepository<ExtracurricularInterest> _extracurricularInterests;
        private IGenericRepository<StudentAchievement> _studentAchievements;
        private IGenericRepository<StudentAccommodation> _studentAccommodations;
        private IGenericRepository<StudentTransportation> _studentTransportations;
        private IGenericRepository<StudentDocument> _studentDocuments;
        private IGenericRepository<Declaration> _declarations;
        private IGenericRepository<LookupTable> _lookupTables;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        // Repository Properties with lazy initialization
        public IStudentRepository Students => _students ??= new StudentRepository(_context);

        public IGenericRepository<StudentCitizenship> StudentCitizenships =>
            _studentCitizenships ??= new GenericRepository<StudentCitizenship>(_context);

        public IGenericRepository<StudentContacts> StudentContacts =>
            _studentContacts ??= new GenericRepository<StudentContacts>(_context);

        public IGenericRepository<StudentBiometrics> StudentBiometrics =>
            _studentBiometrics ??= new GenericRepository<StudentBiometrics>(_context);

        public IGenericRepository<StudentPersonalDetails> StudentPersonalDetails =>
            _studentPersonalDetails ??= new GenericRepository<StudentPersonalDetails>(_context);

        public IGenericRepository<Address> Addresses =>
            _addresses ??= new GenericRepository<Address>(_context);

        public IGenericRepository<EmergencyContact> EmergencyContacts =>
            _emergencyContacts ??= new GenericRepository<EmergencyContact>(_context);

        public IGenericRepository<Parent> Parents =>
            _parents ??= new GenericRepository<Parent>(_context);

        public IGenericRepository<Guardian> Guardians =>
            _guardians ??= new GenericRepository<Guardian>(_context);

        public IGenericRepository<FamilyIncome> FamilyIncomes =>
            _familyIncomes ??= new GenericRepository<FamilyIncome>(_context);

        public IGenericRepository<AcademicProgram> AcademicPrograms =>
            _academicPrograms ??= new GenericRepository<AcademicProgram>(_context);

        public IGenericRepository<StudentEnrollment> StudentEnrollments =>
            _studentEnrollments ??= new GenericRepository<StudentEnrollment>(_context);

        public IGenericRepository<AcademicQualification> AcademicQualifications =>
            _academicQualifications ??= new GenericRepository<AcademicQualification>(_context);

        public IGenericRepository<FeeCategory> FeeCategories =>
            _feeCategories ??= new GenericRepository<FeeCategory>(_context);

        public IGenericRepository<Scholarship> Scholarships =>
            _scholarships ??= new GenericRepository<Scholarship>(_context);

        public IGenericRepository<BankDetail> BankDetails =>
            _bankDetails ??= new GenericRepository<BankDetail>(_context);

        public IGenericRepository<ExtracurricularInterest> ExtracurricularInterests =>
            _extracurricularInterests ??= new GenericRepository<ExtracurricularInterest>(_context);

        public IGenericRepository<StudentAchievement> StudentAchievements =>
            _studentAchievements ??= new GenericRepository<StudentAchievement>(_context);

        public IGenericRepository<StudentAccommodation> StudentAccommodations =>
            _studentAccommodations ??= new GenericRepository<StudentAccommodation>(_context);

        public IGenericRepository<StudentTransportation> StudentTransportations =>
            _studentTransportations ??= new GenericRepository<StudentTransportation>(_context);

        public IGenericRepository<StudentDocument> StudentDocuments =>
            _studentDocuments ??= new GenericRepository<StudentDocument>(_context);

        public IGenericRepository<Declaration> Declarations =>
            _declarations ??= new GenericRepository<Declaration>(_context);

        public IGenericRepository<LookupTable> LookupTables =>
            _lookupTables ??= new GenericRepository<LookupTable>(_context);

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void BeginTransaction()
        {
            _transaction = _context.Database.BeginTransaction();
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                _transaction?.Commit();
            }
            catch
            {
                _transaction?.Rollback();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public async Task RollbackAsync()
        {
            _transaction?.Rollback();
            _transaction?.Dispose();
            _transaction = null;
            await Task.CompletedTask;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}
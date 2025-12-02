// Repository/StudentRepository.cs
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repository
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Student> GetStudentWithDetailsAsync(int studentId)
        {
            return await _context.Students
                .Include(s => s.Citizenship)
                .Include(s => s.Contacts)
                .Include(s => s.Biometrics)
                .Include(s => s.PersonalDetails)
                .Include(s => s.Addresses)
                .Include(s => s.EmergencyContacts)
                .Include(s => s.Parents)
                .Include(s => s.Guardians)
                .Include(s => s.FamilyIncome)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Program)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.FeeCategory)
                .Include(s => s.AcademicQualifications)
                .Include(s => s.Scholarships)
                .Include(s => s.BankDetails)
                .Include(s => s.ExtracurricularInterests)
                .Include(s => s.StudentAchievements)
                .Include(s => s.Accommodation)
                .Include(s => s.Transportation)
                .Include(s => s.Documents)
                .Include(s => s.Declaration)
                .FirstOrDefaultAsync(s => s.StudentId == studentId)
                ?? throw new KeyNotFoundException($"Student with id {studentId} not found.");
        }

        public async Task<IEnumerable<Student>> GetStudentsWithDetailsAsync()
        {
            return await _context.Students
                .Include(s => s.Citizenship)
                .Include(s => s.Contacts)
                .Include(s => s.Biometrics)
                .Include(s => s.Addresses)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Program)
                .ToListAsync();
        }

        public async Task<Student> GetStudentByCitizenshipNumberAsync(string citizenshipNumber)
        {
            return await _context.Students
                .Include(s => s.Citizenship)
                .FirstOrDefaultAsync(s => s.Citizenship != null && s.Citizenship.CitizenshipNumber == citizenshipNumber);
        }

        public async Task<Student> GetStudentByEmailAsync(string email)
        {
            return await _context.Students
                .Include(s => s.Contacts)
                .FirstOrDefaultAsync(s => s.Contacts != null && s.Contacts.Email == email);
        }

        public async Task<Student> GetStudentByMobileAsync(string mobile)
        {
            return await _context.Students
                .Include(s => s.Contacts)
                .FirstOrDefaultAsync(s => s.Contacts != null &&
                    (s.Contacts.PrimaryMobile == mobile || s.Contacts.SecondaryMobile == mobile));
        }

        public async Task<bool> StudentExistsAsync(int studentId)
        {
            return await _context.Students.AnyAsync(s => s.StudentId == studentId);
        }

        public async Task<bool> CitizenshipNumberExistsAsync(string citizenshipNumber)
        {
            return await _context.StudentCitizenships.AnyAsync(sc => sc.CitizenshipNumber == citizenshipNumber);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.StudentContacts.AnyAsync(sc => sc.Email == email);
        }

        public async Task<bool> MobileExistsAsync(string mobile)
        {
            return await _context.StudentContacts.AnyAsync(sc =>
                sc.PrimaryMobile == mobile || sc.SecondaryMobile == mobile);
        }
    }
}
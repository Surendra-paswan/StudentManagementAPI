// Repository/IStudentRepository.cs
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repository
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student> GetStudentWithDetailsAsync(int studentId);
        Task<IEnumerable<Student>> GetStudentsWithDetailsAsync();
        Task<Student> GetStudentByCitizenshipNumberAsync(string citizenshipNumber);
        Task<Student> GetStudentByEmailAsync(string email);
        Task<Student> GetStudentByMobileAsync(string mobile);
        Task<bool> StudentExistsAsync(int studentId);
        Task<bool> CitizenshipNumberExistsAsync(string citizenshipNumber);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> MobileExistsAsync(string mobile);
    }
}
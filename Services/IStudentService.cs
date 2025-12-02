// Services/IStudentService.cs
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;

namespace StudentManagementAPI.Services
{
    public interface IStudentService
    {
        Task<ApiResponse<StudentResponse>> CreateStudentAsync(CreateStudentRequest request);
        Task<ApiResponse<StudentResponse>> GetStudentByIdAsync(int studentId);
        Task<ApiResponse<IEnumerable<StudentResponse>>> GetAllStudentsAsync();
        Task<ApiResponse<StudentResponse>> UpdateStudentAsync(UpdateStudentRequest request);
        Task<ApiResponse<bool>> DeleteStudentAsync(int studentId);
        Task<ApiResponse<StudentResponse>> GetStudentByCitizenshipNumberAsync(string citizenshipNumber);
        Task<ApiResponse<StudentResponse>> GetStudentByEmailAsync(string email);
        Task<ApiResponse<bool>> CheckCitizenshipNumberExistsAsync(string citizenshipNumber);
        Task<ApiResponse<bool>> CheckEmailExistsAsync(string email);
        Task<ApiResponse<bool>> CheckMobileExistsAsync(string mobile);
    }
}
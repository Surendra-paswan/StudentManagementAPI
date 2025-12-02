// Services/ILookupService.cs
using StudentManagementAPI.DTOs.Responses;

namespace StudentManagementAPI.Services
{
    public interface ILookupService
    {
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetLookupValuesAsync(string lookupType);
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetAllLookupValuesAsync();
        Task<ApiResponse<LookupResponse>> CreateLookupValueAsync(CreateLookupRequest request);
        Task<ApiResponse<bool>> DeleteLookupValueAsync(int lookupId);

        // Add all the specific lookup methods
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetNationalitiesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetGendersAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetBloodGroupsAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetMaritalStatusesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetReligionsAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetEthnicitiesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetDisabilityStatusesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetProvincesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetDistrictsAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetMunicipalitiesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetFeeCategoriesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetScholarshipTypesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetAcademicStatusesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetAccommodationTypesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetTransportationMethodsAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetIncomeRangesAsync();
        Task<ApiResponse<IEnumerable<LookupResponse>>> GetExtracurricularInterestsAsync();
    }

    public class LookupResponse
    {
        public int LookupId { get; set; }
        public string LookupType { get; set; } = string.Empty;
        public string LookupValue { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateLookupRequest
    {
        public string LookupType { get; set; } = string.Empty;
        public string LookupValue { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
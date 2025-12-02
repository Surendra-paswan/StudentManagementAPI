// Services/LookupService.cs 
using AutoMapper;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;
using StudentManagementAPI.Models;
using StudentManagementAPI.UnitOfWork;

namespace StudentManagementAPI.Services
{
    public class LookupService : ILookupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LookupService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetLookupValuesAsync(string lookupType)
        {
            try
            {
                var lookups = await _unitOfWork.LookupTables.FindAsync(
                    l => l.LookupType == lookupType && l.IsActive,
                    orderBy: q => q.OrderBy(l => l.DisplayOrder)
                );

                var response = _mapper.Map<IEnumerable<LookupResponse>>(lookups);
                return ApiResponse<IEnumerable<LookupResponse>>.SuccessResponse(response, "Lookup values retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<LookupResponse>>.ErrorResponse($"Error retrieving lookup values: {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetAllLookupValuesAsync()
        {
            try
            {
                var lookups = await _unitOfWork.LookupTables.FindAsync(
                    l => l.IsActive,
                    orderBy: q => q.OrderBy(l => l.LookupType).ThenBy(l => l.DisplayOrder)
                );

                var response = _mapper.Map<IEnumerable<LookupResponse>>(lookups);
                return ApiResponse<IEnumerable<LookupResponse>>.SuccessResponse(response, "All lookup values retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<LookupResponse>>.ErrorResponse($"Error retrieving lookup values: {ex.Message}");
            }
        }

        public async Task<ApiResponse<LookupResponse>> CreateLookupValueAsync(CreateLookupRequest request)
        {
            try
            {
                // Check if lookup value already exists
                var exists = await _unitOfWork.LookupTables.ExistsAsync(
                    l => l.LookupType == request.LookupType &&
                         l.LookupValue == request.LookupValue
                );

                if (exists)
                {
                    return ApiResponse<LookupResponse>.ErrorResponse("Lookup value already exists for this type.");
                }

                var lookup = _mapper.Map<LookupTable>(request);
                await _unitOfWork.LookupTables.AddAsync(lookup);
                await _unitOfWork.CompleteAsync();

                var response = _mapper.Map<LookupResponse>(lookup);
                return ApiResponse<LookupResponse>.SuccessResponse(response, "Lookup value created successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<LookupResponse>.ErrorResponse($"Error creating lookup value: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteLookupValueAsync(int lookupId)
        {
            try
            {
                var lookup = await _unitOfWork.LookupTables.GetByIdAsync(lookupId);

                // Soft delete by setting IsActive to false
                lookup.IsActive = false;
                await _unitOfWork.LookupTables.UpdateAsync(lookup);
                await _unitOfWork.CompleteAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Lookup value deleted successfully.");
            }
            catch (KeyNotFoundException)
            {
                return ApiResponse<bool>.ErrorResponse("Lookup value not found.");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error deleting lookup value: {ex.Message}");
            }
        }

        // All specific lookup methods
        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetNationalitiesAsync()
        {
            return await GetLookupValuesAsync("Nationality");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetGendersAsync()
        {
            return await GetLookupValuesAsync("Gender");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetBloodGroupsAsync()
        {
            return await GetLookupValuesAsync("BloodGroup");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetMaritalStatusesAsync()
        {
            return await GetLookupValuesAsync("MaritalStatus");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetReligionsAsync()
        {
            return await GetLookupValuesAsync("Religion");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetEthnicitiesAsync()
        {
            return await GetLookupValuesAsync("Ethnicity");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetDisabilityStatusesAsync()
        {
            return await GetLookupValuesAsync("DisabilityStatus");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetProvincesAsync()
        {
            return await GetLookupValuesAsync("Province");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetDistrictsAsync()
        {
            return await GetLookupValuesAsync("District");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetMunicipalitiesAsync()
        {
            return await GetLookupValuesAsync("Municipality");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetFeeCategoriesAsync()
        {
            return await GetLookupValuesAsync("FeeCategory");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetScholarshipTypesAsync()
        {
            return await GetLookupValuesAsync("ScholarshipType");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetAcademicStatusesAsync()
        {
            return await GetLookupValuesAsync("AcademicStatus");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetAccommodationTypesAsync()
        {
            return await GetLookupValuesAsync("AccommodationType");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetTransportationMethodsAsync()
        {
            return await GetLookupValuesAsync("TransportationMethod");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetIncomeRangesAsync()
        {
            return await GetLookupValuesAsync("IncomeRange");
        }

        public async Task<ApiResponse<IEnumerable<LookupResponse>>> GetExtracurricularInterestsAsync()
        {
            return await GetLookupValuesAsync("ExtracurricularInterest");
        }
    }
}
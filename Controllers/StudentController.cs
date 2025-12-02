// Controllers/StudentController.cs
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILookupService _lookupService;

        public StudentController(IStudentService studentService, ILookupService lookupService)
        {
            _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
            _lookupService = lookupService ?? throw new ArgumentNullException(nameof(lookupService));
        }

        // POST: api/student - Create complete student with all data
        [HttpPost("submit")]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> CreateStudent([FromBody] CreateStudentRequest request)
        {
            var result = await _studentService.CreateStudentAsync(request);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetStudentById), new { id = result.Data?.StudentId }, result);
        }

        // GET: api/student - Get all students with basic info
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<StudentResponse>>>> GetAllStudents()
        {
            var result = await _studentService.GetAllStudentsAsync();
            return Ok(result);
        }

        // GET: api/student/{id} - Get student by ID with all details
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> GetStudentById(int id)
        {
            var result = await _studentService.GetStudentByIdAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        // PUT: api/student/{id} - Update student with all data
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
        {
            if (id != request.StudentId)
                return BadRequest(ApiResponse<StudentResponse>.ErrorResponse("ID mismatch"));

            var result = await _studentService.UpdateStudentAsync(request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }


        // DELETE: api/student/{id} - Delete student
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("lookups/all")]
        public async Task<ActionResult<ApiResponse<Dictionary<string, IEnumerable<LookupResponse>>>>> GetAllLookups()
        {
            var result = await _lookupService.GetAllLookupValuesAsync();
            if (!result.Success) return BadRequest(result);

            var grouped = result.Data!
                .GroupBy(x => x.LookupType)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.DisplayOrder)
                          .Select(x => new LookupResponse
                          {
                              LookupId = x.LookupId,
                              LookupValue = x.LookupValue,
                              DisplayOrder = x.DisplayOrder
                          })
                );

            return Ok(ApiResponse<Dictionary<string, IEnumerable<LookupResponse>>>
                .SuccessResponse(grouped, "All dropdowns loaded successfully!"));
        }

        [HttpGet("lookups/gender")]
        public async Task<IActionResult> GetGenders() => Ok(await _lookupService.GetGendersAsync());

        [HttpGet("lookups/province")]
        public async Task<IActionResult> GetProvinces() => Ok(await _lookupService.GetProvincesAsync());

        [HttpGet("lookups/bloodgroup")]
        public async Task<IActionResult> GetBloodGroups() => Ok(await _lookupService.GetBloodGroupsAsync());

        [HttpGet("lookups/nationality")]
        public async Task<IActionResult> GetNationalities() => Ok(await _lookupService.GetNationalitiesAsync());

        [HttpGet("lookups/maritalstatus")]
        public async Task<IActionResult> GetMaritalStatuses() => Ok(await _lookupService.GetMaritalStatusesAsync());

        [HttpGet("lookups/incomerange")]
        public async Task<IActionResult> GetIncomeRanges() => Ok(await _lookupService.GetIncomeRangesAsync());

        [HttpGet("lookups/academicstatus")]
        public async Task<IActionResult> GetAcademicStatuses() => Ok(await _lookupService.GetAcademicStatusesAsync());

        [HttpGet("lookups/accommodation")]
        public async Task<IActionResult> GetAccommodationTypes() => Ok(await _lookupService.GetAccommodationTypesAsync());

        [HttpGet("lookups/transportation")]
        public async Task<IActionResult> GetTransportationMethods() => Ok(await _lookupService.GetTransportationMethodsAsync());

    }
}
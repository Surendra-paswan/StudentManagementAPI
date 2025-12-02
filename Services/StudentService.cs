using AutoMapper;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;
using StudentManagementAPI.Models;
using StudentManagementAPI.UnitOfWork;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<StudentResponse>> CreateStudentAsync(CreateStudentRequest request)
{
    try
    {
        // Validations
        if (request.DateOfBirth > DateTime.Now.AddYears(-16))
            return ApiResponse<StudentResponse>.ErrorResponse("Student must be at least 16 years old.");

        if (request.Citizenship != null &&
            await _unitOfWork.StudentCitizenships.ExistsAsync(sc => sc.CitizenshipNumber == request.Citizenship.CitizenshipNumber))
            return ApiResponse<StudentResponse>.ErrorResponse("Citizenship number already exists.");

        if (request.Contacts != null &&
            await _unitOfWork.StudentContacts.ExistsAsync(sc => sc.Email == request.Contacts.Email))
            return ApiResponse<StudentResponse>.ErrorResponse("Email already exists.");

        if (request.Contacts != null &&
            await _unitOfWork.StudentContacts.ExistsAsync(sc => sc.PrimaryMobile == request.Contacts.PrimaryMobile))
            return ApiResponse<StudentResponse>.ErrorResponse("Primary mobile number already exists.");

        _unitOfWork.BeginTransaction();

        // ONLY map basic student fields — DO NOT map nested collections
        var student = new Student
        {
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            PlaceOfBirth = request.PlaceOfBirth,
            //RegistrationDate = DateTime.UtcNow
            // Do NOT map Addresses, Parents, Documents, etc. here
        };

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.CompleteAsync(); // This now ONLY saves Student → gets StudentId

        // Now manually create ALL related entities using the real StudentId
        await CreateStudentRelatedEntities(student.StudentId, request);

        // ONE AND ONLY SaveChanges for all related data
        await _unitOfWork.CommitAsync();

        var completeStudent = await _unitOfWork.Students.GetStudentWithDetailsAsync(student.StudentId);
        var response = _mapper.Map<StudentResponse>(completeStudent);

        return ApiResponse<StudentResponse>.SuccessResponse(response, "Student created successfully.");
    }
    catch (Exception ex)
    {
        await _unitOfWork.RollbackAsync();
        return ApiResponse<StudentResponse>.ErrorResponse($"Error: {ex.Message}");
    }
}

        public async Task<ApiResponse<StudentResponse>> GetStudentByIdAsync(int studentId)
        {
            try
            {
                var student = await _unitOfWork.Students.GetStudentWithDetailsAsync(studentId);
                var response = _mapper.Map<StudentResponse>(student);
                return ApiResponse<StudentResponse>.SuccessResponse(response, "Student retrieved successfully.");
            }
            catch (KeyNotFoundException)
            {
                return ApiResponse<StudentResponse>.ErrorResponse("Student not found.");
            }
            catch (Exception ex)
            {
                return ApiResponse<StudentResponse>.ErrorResponse($"Error retrieving student: {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<StudentResponse>>> GetAllStudentsAsync()
        {
            try
            {
                var students = await _unitOfWork.Students.GetStudentsWithDetailsAsync();
                var response = _mapper.Map<IEnumerable<StudentResponse>>(students);
                return ApiResponse<IEnumerable<StudentResponse>>.SuccessResponse(response, "Students retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<StudentResponse>>.ErrorResponse($"Error retrieving students: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StudentResponse>> UpdateStudentAsync(UpdateStudentRequest request)
        {
            try
            {
                var existingStudent = await _unitOfWork.Students.GetByIdAsync(request.StudentId);
                // Update student basic info
                _mapper.Map(request, existingStudent);
                await _unitOfWork.Students.UpdateAsync(existingStudent);
                // Update related entities (simplified - in real scenario, you'd handle each entity separately)
                await UpdateStudentRelatedEntities(request.StudentId, request);
                await _unitOfWork.CompleteAsync();
                var updatedStudent = await _unitOfWork.Students.GetStudentWithDetailsAsync(request.StudentId);
                var response = _mapper.Map<StudentResponse>(updatedStudent);
                return ApiResponse<StudentResponse>.SuccessResponse(response, "Student updated successfully.");
            }
            catch (KeyNotFoundException)
            {
                return ApiResponse<StudentResponse>.ErrorResponse("Student not found.");
            }
            catch (Exception ex)
            {
                return ApiResponse<StudentResponse>.ErrorResponse($"Error updating student: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteStudentAsync(int studentId)
        {
            try
            {
                var student = await _unitOfWork.Students.GetByIdAsync(studentId);
                await _unitOfWork.Students.RemoveAsync(student);
                await _unitOfWork.CompleteAsync();
                return ApiResponse<bool>.SuccessResponse(true, "Student deleted successfully.");
            }
            catch (KeyNotFoundException)
            {
                return ApiResponse<bool>.ErrorResponse("Student not found.");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error deleting student: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StudentResponse>> GetStudentByCitizenshipNumberAsync(string citizenshipNumber)
        {
            try
            {
                var student = await _unitOfWork.Students.GetStudentByCitizenshipNumberAsync(citizenshipNumber);
                if (student == null)
                    return ApiResponse<StudentResponse>.ErrorResponse("Student not found.");
                var response = _mapper.Map<StudentResponse>(student);
                return ApiResponse<StudentResponse>.SuccessResponse(response, "Student retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<StudentResponse>.ErrorResponse($"Error retrieving student: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StudentResponse>> GetStudentByEmailAsync(string email)
        {
            try
            {
                var student = await _unitOfWork.Students.GetStudentByEmailAsync(email);
                if (student == null)
                    return ApiResponse<StudentResponse>.ErrorResponse("Student not found.");
                var response = _mapper.Map<StudentResponse>(student);
                return ApiResponse<StudentResponse>.SuccessResponse(response, "Student retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<StudentResponse>.ErrorResponse($"Error retrieving student: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> CheckCitizenshipNumberExistsAsync(string citizenshipNumber)
        {
            try
            {
                var exists = await _unitOfWork.Students.CitizenshipNumberExistsAsync(citizenshipNumber);
                return ApiResponse<bool>.SuccessResponse(exists, exists ? "Citizenship number exists." : "Citizenship number available.");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error checking citizenship number: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> CheckEmailExistsAsync(string email)
        {
            try
            {
                var exists = await _unitOfWork.Students.EmailExistsAsync(email);
                return ApiResponse<bool>.SuccessResponse(exists, exists ? "Email exists." : "Email available.");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error checking email: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> CheckMobileExistsAsync(string mobile)
        {
            try
            {
                var exists = await _unitOfWork.Students.MobileExistsAsync(mobile);
                return ApiResponse<bool>.SuccessResponse(exists, exists ? "Mobile number exists." : "Mobile number available.");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Error checking mobile number: {ex.Message}");
            }
        }

        // Helper methods for creating related entities
        private async Task CreateStudentRelatedEntities(int studentId, CreateStudentRequest request)
        {
            // Citizenship
            if (request.Citizenship != null)
            {
                var citizenship = _mapper.Map<StudentCitizenship>(request.Citizenship);
                citizenship.StudentId = studentId;
                await _unitOfWork.StudentCitizenships.AddAsync(citizenship);
            }

            // Contacts
            if (request.Contacts != null)
            {
                var contacts = _mapper.Map<StudentContacts>(request.Contacts);
                contacts.StudentId = studentId;
                await _unitOfWork.StudentContacts.AddAsync(contacts);
            }

            // Biometrics
            if (request.Biometrics != null)
            {
                var biometrics = _mapper.Map<StudentBiometrics>(request.Biometrics);
                biometrics.StudentId = studentId;
                await _unitOfWork.StudentBiometrics.AddAsync(biometrics);
            }

            // Personal Details
            if (request.PersonalDetails != null)
            {
                var personalDetails = _mapper.Map<StudentPersonalDetails>(request.PersonalDetails);
                personalDetails.StudentId = studentId;
                await _unitOfWork.StudentPersonalDetails.AddAsync(personalDetails);
            }

            // Addresses
            foreach (var addressRequest in request.Addresses)
            {
                var address = _mapper.Map<Address>(addressRequest);
                address.StudentId = studentId;
                await _unitOfWork.Addresses.AddAsync(address);
            }

            // Emergency Contacts
            foreach (var emergencyContactRequest in request.EmergencyContacts)
            {
                var emergencyContact = _mapper.Map<EmergencyContact>(emergencyContactRequest);
                emergencyContact.StudentId = studentId;
                await _unitOfWork.EmergencyContacts.AddAsync(emergencyContact);
            }

            // Parents
            foreach (var parentRequest in request.Parents)
            {
                var parent = _mapper.Map<Parent>(parentRequest);
                parent.StudentId = studentId;
                await _unitOfWork.Parents.AddAsync(parent);
            }

            // Guardians
            foreach (var guardianRequest in request.Guardians)
            {
                var guardian = _mapper.Map<Guardian>(guardianRequest);
                guardian.StudentId = studentId;
                await _unitOfWork.Guardians.AddAsync(guardian);
            }

            // Family Income
            if (request.FamilyIncome != null)
            {
                var familyIncome = _mapper.Map<FamilyIncome>(request.FamilyIncome);
                familyIncome.StudentId = studentId;
                await _unitOfWork.FamilyIncomes.AddAsync(familyIncome);
            }

            // Academic Qualifications
            foreach (var qualificationRequest in request.AcademicQualifications)
            {
                var qualification = _mapper.Map<AcademicQualification>(qualificationRequest);
                qualification.StudentId = studentId;
                await _unitOfWork.AcademicQualifications.AddAsync(qualification);
            }

            // Extracurricular Interests
            foreach (var interestRequest in request.ExtracurricularInterests)
            {
                var interest = _mapper.Map<ExtracurricularInterest>(interestRequest);
                interest.StudentId = studentId;
                await _unitOfWork.ExtracurricularInterests.AddAsync(interest);
            }

            // Achievements
            foreach (var achievementRequest in request.Achievements)
            {
                var achievement = _mapper.Map<StudentAchievement>(achievementRequest);
                achievement.StudentId = studentId;
                await _unitOfWork.StudentAchievements.AddAsync(achievement);
            }

            // Accommodation
            if (request.Accommodation != null)
            {
                var accommodation = _mapper.Map<StudentAccommodation>(request.Accommodation);
                accommodation.StudentId = studentId;
                await _unitOfWork.StudentAccommodations.AddAsync(accommodation);
            }

            // Transportation
            if (request.Transportation != null)
            {
                var transportation = _mapper.Map<StudentTransportation>(request.Transportation);
                transportation.StudentId = studentId;
                await _unitOfWork.StudentTransportations.AddAsync(transportation);
            }

            // Declaration
            if (request.Declaration != null)
            {
                var declaration = _mapper.Map<Declaration>(request.Declaration);
                declaration.StudentId = studentId;
                await _unitOfWork.Declarations.AddAsync(declaration);
            }

            // Enrollment
            if (request.Enrollment != null)
            {
                var enrollment = _mapper.Map<StudentEnrollment>(request.Enrollment);
                enrollment.StudentId = studentId;
                await _unitOfWork.StudentEnrollments.AddAsync(enrollment);
            }

            // Scholarship
            if (request.Scholarship != null)
            {
                var scholarship = _mapper.Map<Scholarship>(request.Scholarship);
                scholarship.StudentId = studentId;
                await _unitOfWork.Scholarships.AddAsync(scholarship);
            }

            // BankDetail
            if (request.BankDetail != null)
            {
                var bankDetail = _mapper.Map<BankDetail>(request.BankDetail);
                bankDetail.StudentId = studentId;
                await _unitOfWork.BankDetails.AddAsync(bankDetail);
            }

            // Documents - Handle file uploads
            if (request.Documents != null && request.Documents.Any())
            {
                foreach (var docRequest in request.Documents)
                {
                    var document = _mapper.Map<StudentDocument>(docRequest);
                    document.StudentId = studentId;
                    document.UploadDate = DateTime.UtcNow;
                    await _unitOfWork.StudentDocuments.AddAsync(document);
                }
            }

            // NO CompleteAsync() here — removed to avoid duplicates
        }

        private async Task UpdateStudentRelatedEntities(int studentId, UpdateStudentRequest request)
        {
            await RemoveStudentRelatedEntities(studentId);
            await CreateStudentRelatedEntities(studentId, request);
        }

        private async Task RemoveStudentRelatedEntities(int studentId)
        {
            // Remove all related entities
            var addresses = await _unitOfWork.Addresses.FindAsync(a => a.StudentId == studentId);
            await _unitOfWork.Addresses.RemoveRangeAsync(addresses);
            var emergencyContacts = await _unitOfWork.EmergencyContacts.FindAsync(ec => ec.StudentId == studentId);
            await _unitOfWork.EmergencyContacts.RemoveRangeAsync(emergencyContacts);
            // Continue for all other related entities...
            await _unitOfWork.CompleteAsync();
        }
    }
}
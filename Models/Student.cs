// Models/Student.cs
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Xml.Linq;

namespace StudentManagementAPI.Models
{
    public class Student : BaseEntity
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [StringLength(100)]
        public string PlaceOfBirth { get; set; } = string.Empty;

        //public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual StudentCitizenship? Citizenship { get; set; }
        public virtual StudentContacts? Contacts { get; set; }
        public virtual StudentBiometrics? Biometrics { get; set; }
        public virtual StudentPersonalDetails? PersonalDetails { get; set; }
        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
        public virtual ICollection<EmergencyContact> EmergencyContacts { get; set; } = new List<EmergencyContact>();
        public virtual ICollection<Parent> Parents { get; set; } = new List<Parent>();
        public virtual ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();
        public virtual FamilyIncome? FamilyIncome { get; set; }
        public virtual ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
        public virtual ICollection<AcademicQualification> AcademicQualifications { get; set; } = new List<AcademicQualification>();
        public virtual ICollection<Scholarship> Scholarships { get; set; } = new List<Scholarship>();
        public virtual BankDetail? BankDetails { get; set; }
        public virtual ICollection<ExtracurricularInterest> ExtracurricularInterests { get; set; } = new List<ExtracurricularInterest>();
        public virtual ICollection<StudentAchievement> StudentAchievements { get; set; } = new List<StudentAchievement>();
        public virtual StudentAccommodation? Accommodation { get; set; }
        public virtual StudentTransportation? Transportation { get; set; }
        public virtual ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
        public virtual Declaration? Declaration { get; set; }
    }
}
// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentCitizenship> StudentCitizenships { get; set; }
        public DbSet<StudentContacts> StudentContacts { get; set; }
        public DbSet<StudentBiometrics> StudentBiometrics { get; set; }
        public DbSet<StudentPersonalDetails> StudentPersonalDetails { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<FamilyIncome> FamilyIncomes { get; set; }
        public DbSet<AcademicProgram> AcademicPrograms { get; set; }
        public DbSet<StudentEnrollment> StudentEnrollments { get; set; }
        public DbSet<AcademicQualification> AcademicQualifications { get; set; }
        public DbSet<FeeCategory> FeeCategories { get; set; }
        public DbSet<Scholarship> Scholarships { get; set; }
        public DbSet<BankDetail> BankDetails { get; set; }
        public DbSet<ExtracurricularInterest> ExtracurricularInterests { get; set; }
        public DbSet<StudentAchievement> StudentAchievements { get; set; }
        public DbSet<StudentAccommodation> StudentAccommodations { get; set; }
        public DbSet<StudentTransportation> StudentTransportations { get; set; }
        public DbSet<StudentDocument> StudentDocuments { get; set; }
        public DbSet<Declaration> Declarations { get; set; }
        public DbSet<LookupTable> LookupTables { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints

            // Student - One to One Relationships
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Citizenship)
                .WithOne(sc => sc.Student)
                .HasForeignKey<StudentCitizenship>(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Contacts)
                .WithOne(sc => sc.Student)
                .HasForeignKey<StudentContacts>(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Biometrics)
                .WithOne(sb => sb.Student)
                .HasForeignKey<StudentBiometrics>(sb => sb.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.PersonalDetails)
                .WithOne(spd => spd.Student)
                .HasForeignKey<StudentPersonalDetails>(spd => spd.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.FamilyIncome)
                .WithOne(fi => fi.Student)
                .HasForeignKey<FamilyIncome>(fi => fi.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.BankDetails)
                .WithOne(bd => bd.Student)
                .HasForeignKey<BankDetail>(bd => bd.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Accommodation)
                .WithOne(sa => sa.Student)
                .HasForeignKey<StudentAccommodation>(sa => sa.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Transportation)
                .WithOne(st => st.Student)
                .HasForeignKey<StudentTransportation>(st => st.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Declaration)
                .WithOne(d => d.Student)
                .HasForeignKey<Declaration>(d => d.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student - One to Many Relationships
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Addresses)
                .WithOne(a => a.Student)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.EmergencyContacts)
                .WithOne(ec => ec.Student)
                .HasForeignKey(ec => ec.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Parents)
                .WithOne(p => p.Student)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Guardians)
                .WithOne(g => g.Student)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Enrollments)
                .WithOne(se => se.Student)
                .HasForeignKey(se => se.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.AcademicQualifications)
                .WithOne(aq => aq.Student)
                .HasForeignKey(aq => aq.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Scholarships)
                .WithOne(sch => sch.Student)
                .HasForeignKey(sch => sch.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.ExtracurricularInterests)
                .WithOne(ei => ei.Student)
                .HasForeignKey(ei => ei.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.StudentAchievements)
                .WithOne(sa => sa.Student)
                .HasForeignKey(sa => sa.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Documents)
                .WithOne(sd => sd.Student)
                .HasForeignKey(sd => sd.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // AcademicProgram - StudentEnrollment Relationship
            modelBuilder.Entity<AcademicProgram>()
                .HasMany(ap => ap.Enrollments)
                .WithOne(se => se.Program)
                .HasForeignKey(se => se.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            // FeeCategory - StudentEnrollment Relationship
            modelBuilder.Entity<FeeCategory>()
                .HasMany(fc => fc.Enrollments)
                .WithOne(se => se.FeeCategory)
                .HasForeignKey(se => se.FeeCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure indexes for better performance
            modelBuilder.Entity<Student>()
                .HasIndex(s => new { s.FirstName, s.LastName });

            modelBuilder.Entity<StudentCitizenship>()
                .HasIndex(sc => sc.CitizenshipNumber)
                .IsUnique();

            modelBuilder.Entity<StudentContacts>()
                .HasIndex(sc => sc.Email)
                .IsUnique();

            modelBuilder.Entity<StudentContacts>()
                .HasIndex(sc => sc.PrimaryMobile)
                .IsUnique();

            modelBuilder.Entity<LookupTable>()
                .HasIndex(lt => new { lt.LookupType, lt.LookupValue })
                .IsUnique();

            // Configure decimal precision
            modelBuilder.Entity<Scholarship>()
                .Property(s => s.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<StudentPersonalDetails>()
                .Property(spd => spd.DisabilityPercentage)
                .HasPrecision(5, 2);

            // Configure default values for BaseEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                .Where(e => typeof(BaseEntity).IsAssignableFrom(e.ClrType)))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property<DateTime>("CreatedDate")
                    .HasDefaultValueSql("GETUTCDATE()");

                modelBuilder.Entity(entityType.ClrType)
                    .Property<DateTime?>("ModifiedDate");
            }
        }
    }
}
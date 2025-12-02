using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // 1. SEED FEE CATEGORIES (Separate table - NOT LookupTable)
            if (!context.FeeCategories.Any())
            {
                var feeCategories = new List<FeeCategory>
                {
                    new FeeCategory { CategoryName = "Regular" },
                    new FeeCategory { CategoryName = "Self-Financed" },
                    new FeeCategory { CategoryName = "Scholarship" },
                    new FeeCategory { CategoryName = "Quota" }
                };
                context.FeeCategories.AddRange(feeCategories);
                context.SaveChanges();
                Console.WriteLine("✓ FeeCategories seeded");
            }

            // 2. SEED ACADEMIC PROGRAMS (Separate table - NOT LookupTable)
            if (!context.AcademicPrograms.Any())
            {
                var academicPrograms = new List<AcademicProgram>
                {
                    new AcademicProgram { Faculty = "Science", ProgramName = "Bachelor of Computer Science", CourseLevel = "Bachelor", IsActive = true },
                    new AcademicProgram { Faculty = "Management", ProgramName = "Bachelor of Business Administration", CourseLevel = "Bachelor", IsActive = true },
                    new AcademicProgram { Faculty = "Humanities", ProgramName = "Bachelor of Arts", CourseLevel = "Bachelor", IsActive = true }
                };
                context.AcademicPrograms.AddRange(academicPrograms);
                context.SaveChanges();
                Console.WriteLine("✓ AcademicPrograms seeded");
            }

            // 3. SEED LOOKUP TABLES (Only for dropdown values)
            if (!context.LookupTables.Any())
            {
                var lookups = new List<LookupTable>
                {
                    // Nationalities
                    new LookupTable { LookupType = "Nationality", LookupValue = "Nepali", DisplayOrder = 1 },
                    new LookupTable { LookupType = "Nationality", LookupValue = "Indian", DisplayOrder = 2 },
                    new LookupTable { LookupType = "Nationality", LookupValue = "Other", DisplayOrder = 3 },

                    // Genders
                    new LookupTable { LookupType = "Gender", LookupValue = "Male", DisplayOrder = 1 },
                    new LookupTable { LookupType = "Gender", LookupValue = "Female", DisplayOrder = 2 },
                    new LookupTable { LookupType = "Gender", LookupValue = "Other", DisplayOrder = 3 },

                    // Blood Groups
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "A+", DisplayOrder = 1 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "A-", DisplayOrder = 2 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "B+", DisplayOrder = 3 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "B-", DisplayOrder = 4 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "O+", DisplayOrder = 5 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "O-", DisplayOrder = 6 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "AB+", DisplayOrder = 7 },
                    new LookupTable { LookupType = "BloodGroup", LookupValue = "AB-", DisplayOrder = 8 },

                    // Marital Status
                    new LookupTable { LookupType = "MaritalStatus", LookupValue = "Single", DisplayOrder = 1 },
                    new LookupTable { LookupType = "MaritalStatus", LookupValue = "Married", DisplayOrder = 2 },
                    new LookupTable { LookupType = "MaritalStatus", LookupValue = "Divorced", DisplayOrder = 3 },

                    // Provinces
                    new LookupTable { LookupType = "Province", LookupValue = "Province 1", DisplayOrder = 1 },
                    new LookupTable { LookupType = "Province", LookupValue = "Madhesh Province", DisplayOrder = 2 },
                    new LookupTable { LookupType = "Province", LookupValue = "Bagmati Province", DisplayOrder = 3 },
                    new LookupTable { LookupType = "Province", LookupValue = "Gandaki Province", DisplayOrder = 4 },
                    new LookupTable { LookupType = "Province", LookupValue = "Lumbini Province", DisplayOrder = 5 },
                    new LookupTable { LookupType = "Province", LookupValue = "Karnali Province", DisplayOrder = 6 },
                    new LookupTable { LookupType = "Province", LookupValue = "Sudurpashchim Province", DisplayOrder = 7 },

                    // Academic Status
                    new LookupTable { LookupType = "AcademicStatus", LookupValue = "Active", DisplayOrder = 1 },
                    new LookupTable { LookupType = "AcademicStatus", LookupValue = "On Hold", DisplayOrder = 2 },
                    new LookupTable { LookupType = "AcademicStatus", LookupValue = "Completed", DisplayOrder = 3 },
                    new LookupTable { LookupType = "AcademicStatus", LookupValue = "Dropped Out", DisplayOrder = 4 },

                    // Accommodation Types
                    new LookupTable { LookupType = "AccommodationType", LookupValue = "Hosteller", DisplayOrder = 1 },
                    new LookupTable { LookupType = "AccommodationType", LookupValue = "Day Scholar", DisplayOrder = 2 },

                    // Transportation Methods
                    new LookupTable { LookupType = "TransportationMethod", LookupValue = "Walk", DisplayOrder = 1 },
                    new LookupTable { LookupType = "TransportationMethod", LookupValue = "Bicycle", DisplayOrder = 2 },
                    new LookupTable { LookupType = "TransportationMethod", LookupValue = "Bus", DisplayOrder = 3 },
                    new LookupTable { LookupType = "TransportationMethod", LookupValue = "Private Vehicle", DisplayOrder = 4 },

                    // Income Ranges
                    new LookupTable { LookupType = "IncomeRange", LookupValue = "<5 Lakh", DisplayOrder = 1 },
                    new LookupTable { LookupType = "IncomeRange", LookupValue = "5-10 Lakh", DisplayOrder = 2 },
                    new LookupTable { LookupType = "IncomeRange", LookupValue = "10-20 Lakh", DisplayOrder = 3 },
                    new LookupTable { LookupType = "IncomeRange", LookupValue = ">20 Lakh", DisplayOrder = 4 }
                };

                context.LookupTables.AddRange(lookups);
                context.SaveChanges();
                Console.WriteLine("✓ LookupTables seeded");
            }
        }
    }
}
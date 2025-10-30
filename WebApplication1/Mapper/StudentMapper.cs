using System.Globalization;
using WebApplication1.Dto;
using WebApplication1.Model;

namespace WebApplication1.Mapper
{
    public class StudentMapper
    {

        public static Student ToModel(StudentsDto dto)
        {
            return new Student
            {

                DOCID = dto.DocumentId,
                DOCDATE = TryDate(dto.DocumentDate),
                FNAME = dto.FirstName,
                LNAME = dto.LastName,
                CONTACT = dto.ContactNumber,
                EMAIL = dto.Email,
                LEADSOURCE = dto.LeadSource,
                SLEADSOURCE = dto.SubLeadSource,
                LEADTYPE = dto.LeadType,
                SLEADTYPE = dto.SubLeadType,
                COUNSELLOR = dto.Counsellor,
                PRE_PROLEVEL = dto.PreviousProgramLevel,
                BNAME = dto.BranchName,
                SCHOOL = dto.SchoolName,
                TELEPHONE = dto.Telephone,
                DOB = TryDate(dto.DateOfBirth),
                SALUTATION = dto.Salutation,
                MNAME = dto.MiddleName,
                P_TYPE = dto.ProgramType,
                ADDR1 = dto.AddressLine1,
                ADDR2 = dto.AddressLine2,
                ADDR3 = dto.AddressLine3,
                DISTRICT = dto.District,
                GENDER = dto.Gender,
                OL_YEAR = dto.OLevelYear,
                OL_TYPE = dto.OLevelType,
                AL_YEAR = dto.ALevelYear,
                AL_TYPE = dto.ALevelType,
                PREF_DESTINATION = dto.PreferredDestination,
                PREF_FIELD = dto.PreferredField,
                PREF_FIELD_OTHER = dto.PreferredFieldOther,
                DEGREE = dto.Degree,
                PROF_QUAL = dto.ProfessionalQualification,
                PROF_QUAL_OTHER = dto.ProfessionalQualificationOther,
                OTHER_QUAL = dto.OtherQualification,
                EMP_COMPANY = dto.EmploymentCompany,
                DESIGNATION = dto.Designation,
                WORK_EXP = TryInt(dto.WorkExperience),
                SUBLEAD_OTHER = dto.SubLeadOther,
                FATHER_NAME = dto.FatherName,
                FATHER_OCCUP = dto.FatherOccupation,
                FATHER_MOBILE = dto.FatherMobile,
                FATHER_EMAIL = dto.FatherEmail,
                MOTHER_NAME = dto.MotherName,
                MOTHER_OCCUP = dto.MotherOccupation,
                MOTHER_MOBILE = dto.MotherMobile,
                MOTHER_EMAIL = dto.MotherEmail,
                GUARD_OCCUP = dto.GuardianOccupation,
                GUARD_MOBILE = dto.GuardianMobile,
                TOT_FUND = TryInt(dto.TotalFunding),
                MON_FUND = TryInt(dto.MonthlyFunding),
                GUARD_NAME = dto.GuardianName,
                GUARD_EMAIL = dto.GuardianEmail,
                COUNTRY = dto.Country,
                PROVINCE = dto.Province,
                LEADST = dto.LeadStatus,
                DOCNAME = dto.DocumentName,
                TRANSFERDATE = TryDate(dto.TransferDate),
                TRANSFERSTATUS = dto.TransferStatus,
                REMARKS = dto.Remark
            };
        }

        private static int? TryInt(string? value) =>
          int.TryParse(value, out var result) ? result : null;

        private static decimal? TryDecimal(string? value) =>
            decimal.TryParse(value, out var result) ? result : null;

        private static DateTime? TryDate(string? value) =>
            DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) ? result : null;
    }
}
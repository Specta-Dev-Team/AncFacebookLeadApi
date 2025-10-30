using System.Globalization;
using WebApplication1.Model;
namespace WebApplication1.Mapper
{
    public class LeadMapper
    {
        public static Student ToModel(LeadDto dto)
        {

            return new Student
            {

                DOCID = dto.data.DocumentId,
                DOCDATE = TryDate(dto.data.DocumentDate),
                FNAME = dto.data.FirstName,
                LNAME = dto.data.LastName,
                CONTACT = dto.data.ContactNumber,
                EMAIL = dto.data.Email,
                LEADSOURCE = dto.data.LeadSource,
                SLEADSOURCE = dto.data.SubLeadSource,
                LEADTYPE = dto.data.LeadType,
                SLEADTYPE = dto.data.SubLeadType,
                COUNSELLOR = dto.data.Counsellor,
                PRE_PROLEVEL = dto.data.PreviousProgramLevel,
                BNAME = dto.data.BranchName,
                SCHOOL = dto.data.SchoolName,
                TELEPHONE = dto.data.Telephone,
                DOB = TryDate(dto.data.DateOfBirth),
                SALUTATION = dto.data.Salutation,
                MNAME = dto.data.MiddleName,
                P_TYPE = dto.data.ProgramType,
                ADDR1 = dto.data.AddressLine1,
                ADDR2 = dto.data.AddressLine2,
                ADDR3 = dto.data.AddressLine3,
                DISTRICT = dto.data.District,
                GENDER = dto.data.Gender,
                OL_YEAR = dto.data.OLevelYear,
                OL_TYPE = dto.data.OLevelType,
                AL_YEAR = dto.data.ALevelYear,
                AL_TYPE = dto.data.ALevelType,
                PREF_DESTINATION = dto.data.PreferredDestination,
                PREF_FIELD = dto.data.PreferredField,
                PREF_FIELD_OTHER = dto.data.PreferredFieldOther,
                DEGREE = dto.data.Degree,
                PROF_QUAL = dto.data.ProfessionalQualification,
                PROF_QUAL_OTHER = dto.data.ProfessionalQualificationOther,
                OTHER_QUAL = dto.data.OtherQualification,
                EMP_COMPANY = dto.data.EmploymentCompany,
                DESIGNATION = dto.data.Designation,
                WORK_EXP = TryInt(dto.data.WorkExperience),
                SUBLEAD_OTHER = dto.data.SubLeadOther,
                FATHER_NAME = dto.data.FatherName,
                FATHER_OCCUP = dto.data.FatherOccupation,
                FATHER_MOBILE = dto.data.FatherMobile,
                FATHER_EMAIL = dto.data.FatherEmail,
                MOTHER_NAME = dto.data.MotherName,
                MOTHER_OCCUP = dto.data.MotherOccupation,
                MOTHER_MOBILE = dto.data.MotherMobile,
                MOTHER_EMAIL = dto.data.MotherEmail,
                GUARD_OCCUP = dto.data.GuardianOccupation,
                GUARD_MOBILE = dto.data.GuardianMobile,
                TOT_FUND = TryInt(dto.data.TotalFunding),
                MON_FUND = TryInt(dto.data.MonthlyFunding),
                GUARD_NAME = dto.data.GuardianName,
                GUARD_EMAIL = dto.data.GuardianEmail,
                COUNTRY = dto.data.Country,
                PROVINCE = dto.data.Province,
                LEADST = dto.data.LeadStatus,
                DOCNAME = dto.data.DocumentName,
                TRANSFERDATE = TryDate(dto.data.TransferDate),
                TRANSFERSTATUS = dto.data.TransferStatus,
                REMARKS = dto.data.Remark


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

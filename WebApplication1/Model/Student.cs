using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebApplication1.Model
{
    public class Student
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LEADSID { get; set; }
        public string? DOCID { get; set; }
        public DateTime? DOCDATE { get; set; }
        public string? FNAME { get; set; }
        public string? LNAME { get; set; }
        public string? CONTACT { get; set; }
        public string? EMAIL { get; set; }
        public string? LEADSOURCE { get; set; }
        public string? SLEADSOURCE { get; set; }
        public string? LEADTYPE { get; set; }
        public string? SLEADTYPE { get; set; }
        public string? COUNSELLOR { get; set; }
        public string? PRE_PROLEVEL { get; set; }
        public string? BNAME { get; set; }
        public string? SCHOOL { get; set; }
        public string? TELEPHONE { get; set; }
        public DateTime? DOB { get; set; }
        public string? SALUTATION { get; set; }
        public string? MNAME { get; set; }
        public string? P_TYPE { get; set; }
        public string? ADDR1 { get; set; }
        public string? ADDR2 { get; set; }
        public string? ADDR3 { get; set; }
        public string? DISTRICT { get; set; }
        public string? GENDER { get; set; }
        public string? OL_YEAR { get; set; }
        public string? OL_TYPE { get; set; }
        public string? AL_YEAR { get; set; }
        public string? AL_TYPE { get; set; }
        public string? PREF_DESTINATION { get; set; }
        public string? PREF_FIELD { get; set; }
        public string? PREF_FIELD_OTHER { get; set; }
        public string? DEGREE { get; set; }
        public string? PROF_QUAL { get; set; }
        public string? PROF_QUAL_OTHER { get; set; }
        public string? OTHER_QUAL { get; set; }
        public string? EMP_COMPANY { get; set; }
        public string? DESIGNATION { get; set; }
        public int? WORK_EXP { get; set; }
        public string? SUBLEAD_OTHER { get; set; }
        public string? FATHER_NAME { get; set; }
        public string? FATHER_OCCUP { get; set; }
        public string? FATHER_MOBILE { get; set; }
        public string? FATHER_EMAIL { get; set; }
        public string? MOTHER_NAME { get; set; }
        public string? MOTHER_OCCUP { get; set; }
        public string? MOTHER_MOBILE { get; set; }
        public string? MOTHER_EMAIL { get; set; }
        public string? GUARD_OCCUP { get; set; }
        public string? GUARD_MOBILE { get; set; }
        public int? TOT_FUND { get; set; }
        public int? MON_FUND { get; set; }
        public string? GUARD_NAME { get; set; }
        public string? GUARD_EMAIL { get; set; }
        public string? COUNTRY { get; set; }
        public string? PROVINCE { get; set; }
        public string? LEADST { get; set; }
        public string? DOCNAME { get; set; }
        public DateTime? TRANSFERDATE { get; set; }
        public string? TRANSFERSTATUS { get; set; }
        public string? REMARKS { get; set; }
    }
}

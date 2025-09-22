using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class CandidateVM
    {
        [Key]
        public int CandidateID { get; set; }
        [Required]
        public string Surname { get; set; }
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        [Display(Name = "Birth Date")]
        public Nullable<System.DateTime> BirthDate { get; set; }
        public string BirthDateString { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
        public string Phone { get; set; }
        [Display(Name = "Residential Address")]
        public string ResidentialAddress { get; set; }
        [Display(Name = "Postal Address")]
        public string PostalAddress { get; set; }
        public string City { get; set; }
        [Display(Name = "National ID")]
        public string NationalID { get; set; }
        public string Nationality { get; set; }

        public Nullable<int> UserID { get; set; }
        public string UserName { get; set; }

        public string Category { get; set; }
        public string EmployeeID { get; set; }
        public byte[] CV { get; set; }
        public byte[] Portrait { get; set; }
        public byte[] NIDFront { get; set; }
        public byte[] NIDBack { get; set; }
        public byte[] BirthCertificate { get; set; }
        public string PassportNo { get; set; }
        public byte[] PassportImage { get; set; }

    }

    public class CandidateUploadVM
    {
        [Key]
        public int CandidateID { get; set; }
        public byte[] CV { get; set; }
        public byte[] Portrait { get; set; }
        public byte[] NIDFront { get; set; }
        public byte[] NIDBack { get; set; }
        public byte[] BirthCertificate { get; set; }
        public byte[] PassportImage { get; set; }
    }

    public class AddInfoVM
    {
        [Key]
        public int CandidateID { get; set; }
        public string AddInfo { get; set; }
    }
    public class InstnVM
    {
        [Key]
        public int InstnID { get; set; }
        public int CandidateID { get; set; }
        [Display(Name = "Type")]
        public string InstnType { get; set; }
        public string Category { get; set; }
        [Display(Name = "Name")]
        public string InstnName { get; set; }
        [Display(Name = "Start Date")]
        public Nullable<System.DateTime> StartDate { get; set; }
        [Display(Name = "End Date")]
        public Nullable<System.DateTime> EndDate { get; set; }
        [Display(Name = "Postal Address")]
        public string InstnAddress { get; set; }
        public string City { get; set; }
        [EmailAddress]
        public string InstnEmail { get; set; }
        [Display(Name = "Phone")]
        public string InstnPhone { get; set; }
        [Display(Name = "Website")]
        public string InstnWebsite { get; set; }
        public string Location { get; set; }

        public InstnVM()
        {
            Location = "Local";
        }

    }

    public class QualfnVM
    {
        [Key]
        public int QualfnID { get; set; }
        public int CandidateID { get; set; }
        public string AcademicLevel { get; set; }
        public string Course { get; set; }
        public Nullable<System.DateTime> AwardDate { get; set; }
        public decimal GPA { get; set; }
        public string Award { get; set; }
        public string GradingScheme { get; set; }
        public string OtherCourse { get; set; }
        public string OtherAwardPoints { get; set; }
        public string OtherAward { get; set; }
        public string OtherAwardEquivalent { get; set; }
        public byte[] QualfnCopy { get; set; }
        public byte[] TranscriptCopy { get; set; }
        public string AwardInstn { get; set; }
        public string Instn { get; set; }
        public Nullable<int> Distinctions { get; set; }
        public Nullable<int> Credits { get; set; }
        public Nullable<int> Passes { get; set; }
        public Nullable<int> PrincipalPasses { get; set; }
        public Nullable<int> Merits { get; set; }
        public string ViewPage { get; set; }
    }

    public class MajorsVM
    {
        [Key]
        public int MajorID { get; set; }
        public int QualfnID { get; set; }
        public string Subject { get; set; }
        public Nullable<int> Credits { get; set; }
        public string FinalScore { get; set; }
    }

    public class InstnMajorsVM
    {
        [Key]
        public int MajorID { get; set; }
        [Required]
        public int InstnID { get; set; }
        [Required]
        public string Course { get; set; }
        public string Major { get; set; }
        public Nullable<int> Credits { get; set; }
        public string FinalScore { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string AcademicLevel { get; set; }
        public bool AddQualificationLine { get; set; }
    }

    public class InstnQualfnVM
    {
        [Key]
        public int MajorID { get; set; }
        [Required]
        public int InstnID { get; set; }

        public string Course { get; set; }
        public string Major { get; set; }
        public string FinalScore { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string AcademicLevel { get; set; }
        public bool AddQualificationLine { get; set; }
        public string TypeOfQualfn { get; set; }

        public int QualfnID { get; set; }
        public int CandidateID { get; set; }

        public Nullable<System.DateTime> AwardDate { get; set; }
        public decimal GPA { get; set; }
        public string Award { get; set; }
        public string GradingScheme { get; set; }
        public string OtherAwardPoints { get; set; }
        public string OtherAward { get; set; }
        public string OtherAwardEquivalent { get; set; }
        public byte[] QualfnCopy { get; set; }
        public byte[] TranscriptCopy { get; set; }
        public string AwardInstn { get; set; }
        public string Instn { get; set; }
        public Nullable<int> Distinctions { get; set; }
        public Nullable<int> Credits { get; set; }
        public Nullable<int> Passes { get; set; }
        public Nullable<int> PrincipalPasses { get; set; }
        public Nullable<int> Merits { get; set; }
        public string ViewPage { get; set; }
        public string NewCourse { get; set; }
        public string InstnType { get; set; }
        public string Category { get; set; }
        public string NewAuthority { get; set; }
        public string NewAwardType { get; set; }
        public string DefaultLevel { get; set; }
        public string Location { get; set; }
        public int SaveForm { get; set; }

        public InstnQualfnVM()
        {
            SaveForm = 0;
        }
    }

    public class EmplmtVM
    {
        [Key]
        public int EmplmtID { get; set; }
        public int CandidateID { get; set; }
        public string Employer { get; set; }
        public string EmployerAddress { get; set; }
        public string EmployerEmail { get; set; }
        public string EmployerPhone { get; set; }
        public string EmployerWebsite { get; set; }
        public string EmployerType { get; set; }
        public string TerminationReason { get; set; }
    }

    public class EmplmtDetailVM
    {
        [Key]
        public int DetailID { get; set; }
        public int EmplmtID { get; set; }
        public string Job { get; set; }
        public string Position { get; set; }
        public string Responsibilities { get; set; }
        public Nullable<System.DateTime> EmplmtStartDate { get; set; }
        public Nullable<System.DateTime> EmplmtEndDate { get; set; }
    }

    public class CompetenceVM
    {
        [Key]
        public int CompetenceID { get; set; }
        public int CandidateID { get; set; }
        public string Competence1 { get; set; }
        public string Proficiency { get; set; }
        public string OtherCompetence { get; set; }
    }

    public class RefereeVM
    {
        [Key]
        public int ReferenceID { get; set; }
        public int CandidateID { get; set; }
        public string Referee1 { get; set; }
        public string Designation { get; set; }
        public string RefereeEmail { get; set; }
        public string RefereePhone { get; set; }
    }

    public class PublicationVM
    {
        [Key]
        public int PublicationID { get; set; }
        public string Paper { get; set; }
        public string PublicationPlace { get; set; }
        public Nullable<System.DateTime> PublicationDate { get; set; }
        public Nullable<int> CandidateID { get; set; }
    }

    public class CandidateSearchVM
    {
        [Key]
        public Nullable<int> CandidateID { get; set; }
        public string Gender { get; set; }
        public Nullable<int> Age { get; set; }
        public Nullable<int> MinAge { get; set; }
        public Nullable<int> MaxAge { get; set; }
        public Nullable<int> Experience { get; set; }
        public string AcademicLevel { get; set; }
        public string Course { get; set; }
        public string Major { get; set; }
        public string Award { get; set; }
        public Nullable<decimal> GPA { get; set; }
        public Nullable<decimal> MinGPA { get; set; }
        public Nullable<decimal> MaxGPA { get; set; }
        public string Competence { get; set; }
        public string SelectedCandidateID { get; set; }
        public string SelectedAction { get; set; }
        public string SelectedOperand { get; set; }
        public string MessageType { get; set; }
        public string Message { get; set; }
        public string Subject { get; set; }

        public CandidateSearchVM()
        {
            SelectedAction = "Search";
            SelectedOperand = "AND";
        }
    }

    public class CandidateProfileSearchVM
    {
        public Nullable<int> CandidateID { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime DOB { get; set; }
        public string NationalID { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string PassportNo { get; set; }
    }

    public class ValidateCandidateVM
    {
        [Key]
        public int CandidateID { get; set; }
        public bool ValidationResult { get; set; }
        public List<string> ValidationWarnings { get; set; }
    }

    public class EquivalentVM
    {
        [Key]
        public int EID { get; set; }
        public string ItemType { get; set; }
        public string ItemDescription { get; set; }
        public string ApprovedBy { get; set; }
        public string ReviewedBy { get; set; }
        public string ProposedBy { get; set; }
        public bool Approved { get; set; }
        public string ItemEquivalent { get; set; }
        public int CandidateID { get; set; }
        public string Justification { get; set; }
        public string Status { get; set; }
        public string AcademicLevel { get; set; }
        public int MajorID { get; set; }
        public int SubmitEquivalent { get; set; }
        public string Category { get; set; }

        public EquivalentVM()
        {
            ItemType = "Course";
            SubmitEquivalent = 0;
            Category = "University";
            AcademicLevel = "BD";
        }

        public EquivalentVM(string candidate, int candidateID)
        {
            ItemType = "Course";
            ProposedBy = candidate;
            CandidateID = candidateID;
            SubmitEquivalent = 0;
            Category = "University";
            AcademicLevel = "BD";
        }
    }

    public class AgreeTACVM
    {
        public string Email { get; set; }
        public string Category { get; set; }
        public bool Agree { get; set; }
        public string Username { get; set; }
        public Nullable<int> CandidateID { get; set; }
        public Nullable<int> AppnID { get; set; }
        public Nullable<System.DateTime> AgreementDate { get; set; }

    }

    public class DuplicateProfileOverrideVM
    {
        public string Email { get; set; }
        public bool AllowDuplicate { get; set; }
        public string Reason { get; set; }
    }
}
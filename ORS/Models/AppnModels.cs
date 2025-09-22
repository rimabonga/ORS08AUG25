using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class AppnVM
    {
        [Key]
        public int AppnID { get; set; }
        public int VacID { get; set; }
        public string Email { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string Phone { get; set; }
        public string ResidentialAddress { get; set; }
        public string PostalAddress { get; set; }
        public string City { get; set; }
        public string NationalID { get; set; }
        public byte[] CV { get; set; }
        public byte[] Portrait { get; set; }
        public byte[] NIDFront { get; set; }
        public byte[] NIDBack { get; set; }
        public byte[] BirthCertificate { get; set; }
        public string Status { get; set; }
        public string StageStatus { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> LastUpdateDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public Nullable<System.DateTime> BirthDate { get; set; }
        public Nullable<int> CandidateID { get; set; }
        public Nullable<int> UserID { get; set; }
        public string UserName { get; set; }
        public string Category { get; set; }
        public string EmployeeID { get; set; }
        public bool AssertAccurancy { get; set; }
        public bool BasicChecked { get; set; }

        public string PassportNo { get; set; }
        public string Nationality { get; set; }
        public byte[] PassportImage { get; set; }
    }

    public class GenAppnVM
    {
        [Key]
        public int GenAppnID { get; set; }
        public int VacID { get; set; }
        public string Email { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string Phone { get; set; }
        public string ResidentialAddress { get; set; }
        public string PostalAddress { get; set; }
        public string City { get; set; }
        public string NationalID { get; set; }
        public byte[] CV { get; set; }
        public byte[] Portrait { get; set; }
        public byte[] NIDFront { get; set; }
        public byte[] NIDBack { get; set; }
        public byte[] BirthCertificate { get; set; }
        public string Status { get; set; }
        public string StageStatus { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> LastUpdateDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public Nullable<System.DateTime> BirthDate { get; set; }
        public Nullable<int> CandidateID { get; set; }
        public Nullable<int> UserID { get; set; }
        public string UserName { get; set; }
        public string Category { get; set; }
        public string EmployeeID { get; set; }
        public string BusinessArea { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public int InstnID { get; set; }
        public string Intro { get; set; }

    }

    public class ApplicantVM
    {
        public int CandidateID { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
    }
    public class ApplyVM
    {
        [Key]
        public int AppnID { get; set; }
        public int VacID { get; set; }
        [DisplayName("Vacancy Reference")]
        public string VacRef { get; set; }
        public string Description { get; set; }
        [DisplayName("Rank")]
        public string Grade { get; set; }
        public int CandidateID { get; set; }
        [DisplayName("User Name")]
        public string UserName { get; set; }
        [DisplayName("Candidate Name")]
        public string CandidateName { get; set; }
        public bool BasicChecked { get; set; }
        public bool AssertAccuracy { get; set; }
    }

    public class ApplyForJobVM
    {
        [Key]
        public int Id { get; set; }
        public int VacID { get; set; }
        public string Username { get; set; }
    }

    public class AppnQfnList
    {
        public int AppnID { get; set; }
        public string VacRef { get; set; }
        public string QualfnList { get; set; }
        public string Description { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public DateTime BirthDate { get; set; }
        public int? SumOfExperience { get; set; }
        public int? Age { get; set; }
        public bool TSelected { get; set; }
        public bool FSelected { get; set; }
    }
    public class AppnSearchVM
    {
        [Key]
        public Nullable<int> AppnID { get; set; }
        public Nullable<int> VacID { get; set; }
        public string VacRef { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string Gender { get; set; }
        public string Status { get; set; }
        public string StageStatus { get; set; }
        public Nullable<int> Age { get; set; }
        public Nullable<int> MinAge { get; set; }
        public Nullable<int> MaxAge { get; set;}
        public Nullable<int> Experience { get; set; }
        public string AcademicLevel { get; set; }
        public string Course { get; set; }
        public string Major { get; set; }
        public string Award { get; set; }
        public Nullable<decimal> GPA { get; set; }
        public Nullable<decimal> MinGPA { get; set; }
        public Nullable<decimal> MaxGPA { get; set; }
        public string Competence { get; set; }
        public string SelectedAppnID { get; set; }
        public string SelectedCandidateID { get; set; }
        public string SelectedAction { get; set; }
        public string SelectedOperand { get; set; }
        
        public string CourseEquivalent { get; set; }
        public Nullable<int> Distinctions { get; set; }
        public Nullable<int> Credits { get; set; }
        public Nullable<int> PrincipalPasses { get; set; }
        public int Refresh { get; set; }
        public string SelectionStartMode { get; set; }
        public string MessageType { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public int InterviewID { get; set; }
        public string ProcessSubset { get; set; }
        public int PlanID { get; set; }
        public string SelectedAllAppns { get; set; }
        public string VacancyName { get; set; }
        public string TempSelectedID { get; set; }
        public bool SubmitForm { get; set; }
        public Nullable<DateTime> InterviewDate { get; set; }
        public Nullable<DateTime> StartTime { get; set; }
        public int Duration { get; set; }
        public Nullable<DateTime> EndTime { get; set; }
        public string Venue { get; set; }
        public bool NewSchedules { get; set; }
        public int CreateNewSchedules { get; set; }
        public int SubmitPage { get; set; }

        public AppnSearchVM()
        {
            SelectedAction = "Search";
            SelectedOperand = "AND";
            Refresh = 0;
            SelectionStartMode = "Previous Selection";
            MessageType = "Notice";
            Subject = "Shortlisting Notice";
            InterviewID = 0;
            PlanID = 0;
            SubmitForm = true;
            NewSchedules = true;
            CreateNewSchedules = 1;
            SubmitPage = 1;
        }    

    }

    public class AppnShortVM
    {
        [Key]
        public Nullable<int> AppnID { get; set; }
        public Nullable<int> VacID { get; set; }
        public string VacRef { get; set; }
        public string Gender { get; set; }
        public Nullable<int> Age { get; set; }
        public Nullable<int> MinAge { get; set; }
        public Nullable<int> MaxAge { get; set; }
        public Nullable<int> Experience { get; set; }
        public string AcademicLevel { get; set; }
        public string Course { get; set; }
        public string Award { get; set; }
        public Nullable<decimal> MinGPA { get; set; }

        public string SelectedAppnID { get; set; }
        public string SelectedAction { get; set; }
        public string SelectedOperand { get; set; }
        public Nullable<int> Distinctions { get; set; }
        public Nullable<int> Credits { get; set; }
        public Nullable<int> PrincipalPasses { get; set; }
        public int Refresh { get; set; }
        //public bool SubmitForm { get; set; }
        public string MessageType { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string TempSelectedID { get; set; }
        public int AllowSubmission { get; set; }
        public AppnShortVM()
        {
            SelectedAction = "Search";
            SelectedOperand = "AND";
            Refresh = 0;
            MessageType = "Notice";
            Subject = "Shortlisting Notice";
            //SubmitForm = true;
            AllowSubmission = 0;
        }

    }

    public class AppnRankingVM
    {
        [Key]
        public int AppnRankingID { get; set; }
        public int AppnID { get; set; }
        public int InterviewID { get; set; }
        public string RankArea { get; set; }
        public string Specification { get; set; }
        public int Weight { get; set; }
    }

    public class AppnSummaryRankingVM
    {
        [Key]
        public int AppnSummaryRankingID { get; set; }
        public int AppnID { get; set; }
        public int InterviewID { get; set; }
        public int TotalWeight { get; set; }
        public Nullable<int> Rank { get; set; }
    }

    public class AppnCancelVM
    {
        public int AppnID { get; set; }
        public string VacRef { get; set; }
        public int VacID { get; set; }
        public string VacancyName { get; set; }
        public bool ConfirmAction { get; set; }
    }
}
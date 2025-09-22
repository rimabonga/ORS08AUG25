using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class VacVM
    {
        [Key]
        public int VacID { get; set; }
        public string VacRef { get; set; }
        public string Description { get; set; }
        public string Purpose { get; set; }
        public string TargetAudience { get; set; }
        public string DutyStation { get; set; }
        public string SalaryScale { get; set; }
        public string SalaryRange { get; set; }
        public string Duties { get; set; }
        public string Responsibilities { get; set; }
        public Nullable<int> MinimumAge { get; set; }
        public Nullable<int> MaximumAge { get; set; }
        public Nullable<int> MinimumWorkExperience { get; set; }
        public string Status { get; set; }
        public string FirstApprover { get; set; }
        public string FirstApproverComments { get; set; }
        public string SecondApprover { get; set; }
        public string SecondApproverComments { get; set; }
        public string ThirdApprover { get; set; }
        public string ThirdApproverComments { get; set; }
        public Nullable<System.DateTime> PublishDate { get; set; }
        public Nullable<int> ValidityPeriod { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string CurrentProcessOwner { get; set; }
        public Nullable<int> AvailableSlots { get; set; }
        public string ExpectedOutputs { get; set; }
        public string AdditionalInfo { get; set; }
        public string Grade { get; set; }
        public string ReportingTo { get; set; }
        public bool AutoFilterOnAge { get; set; }
        public bool AutoFilterOnExperience { get; set; }
        public bool AutoFilterOnQualification { get; set; }
        public bool AutoFilterOnMajors { get; set; }
        public bool AutoFilterOnCompetence { get; set; }
        public bool AutoFilterOnCourses { get; set; }
        public string EmploymentTerms { get; set; }
        public int Administrator { get; set; }
        public string RoleType { get; set; }
        public string SupervisedRoles { get; set; }
        public bool ShowEdit { get; set; }
        public bool ShowSubmit { get; set; }
        public bool ShowApproval { get; set; }
        public bool ShowPublish { get; set; }
        public bool ShowCancel { get; set; }
        public bool ShowExtend { get; set; }
        public bool ShowWithdraw { get; set; }
        public bool ShowRepublish { get; set; }

        public VacVM()
        {
            AutoFilterOnAge = ORSDataProvider.GetAutoFilterOnAge();
            AutoFilterOnCompetence = ORSDataProvider.GetAutoFilterOnCompetence();
            AutoFilterOnCourses = ORSDataProvider.GetAutoFilterOnCourses();
            AutoFilterOnExperience = ORSDataProvider.GetAutoFilterOnExperience();
            AutoFilterOnMajors = ORSDataProvider.GetAutoFilterOnMajors();
            AutoFilterOnQualification = ORSDataProvider.GetAutoFilterOnQualfn();
            ShowEdit = false;
            ShowSubmit = false;
            ShowApproval = false;
            ShowPublish = false;
            ShowCancel = false;
            ShowExtend = false;
            ShowWithdraw = false;
            ShowRepublish = false;
        }
    }

    public class ChangeTargetVacVM
    {
        [Key]
        public int VacID { get; set; }
        public string VacRef { get; set; }
        public string Description { get; set; }
        public string Purpose { get; set; }
        public string TargetAudience { get; set; }
        
        public bool ConfirmAction { get; set; }

        public ChangeTargetVacVM()
        {

            ConfirmAction = false;
        }
    }

    public class JobDetailVM
    {
        [Key]
        public int VacID { get; set; }
        public string VacRef { get; set; }
        public string Description { get; set; }
        public string Purpose { get; set; }
        public string TargetAudience { get; set; }
        public string DutyStation { get; set; }
        public string SalaryScale { get; set; }
        public string SalaryRange { get; set; }
        public string Duties { get; set; }
        public string Responsibilities { get; set; }
        public Nullable<int> MinimumAge { get; set; }
        public Nullable<int> MaximumAge { get; set; }
        public Nullable<int> MinimumWorkExperience { get; set; }

        public Nullable<System.DateTime> PublishDate { get; set; }
        public Nullable<int> ValidityPeriod { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<int> AvailableSlots { get; set; }
        public string ExpectedOutputs { get; set; }
        public string AdditionalInfo { get; set; }
        public string Grade { get; set; }
        public string ReportingTo { get; set; }
        public List<VacQualfnVM> EligibleQualifications { get; set; }
        public List<VacMajorVM> EligibleCourses { get; set; }
        public List<VacQualfnVM> EligibleProfCourses { get; set; }
        public List<string> EligibleSubjects { get; set; }
        public List<string> EligibleCompetences { get; set; }
    }

   

    public class VacCreateVM
    {
        [Key]
        public int VacID { get; set; }
        [DisplayName("Job Ref")]
        public string VacRef { get; set; }
        [DisplayName("Job Title")]
        public string Description { get; set; }
        [DisplayName("Rank")]
        public string Grade { get; set; }
        [DisplayName("Reports To")]
        public string ReportingTo { get; set; }
        [DisplayName("Job Purpose")]
        public string Purpose { get; set; }
        [DisplayName("Target Candidates")]
        public string TargetAudience { get; set; }
        [DisplayName("Work Station")]
        public string DutyStation { get; set; }
        [DisplayName("Salary Scale")]
        public string SalaryScale { get; set; }
        [DisplayName("Salary Range")]
        public string SalaryRange { get; set; }
        public string Duties { get; set; }
        public string Responsibilities { get; set; }
        [DisplayName("Minimum Age")]
        public Nullable<int> MinimumAge { get; set; }
        [DisplayName("Maximum Age")]
        public Nullable<int> MaximumAge { get; set; }
        [DisplayName("Minimum Experience")]
        public Nullable<int> MinimumWorkExperience { get; set; }
        [DisplayName("Date of Publishing")]
        public Nullable<System.DateTime> PublishDate { get; set; }
        [DisplayName("Validity Period(days)")]
        public Nullable<int> ValidityPeriod { get; set; }
        [DisplayName("Available Positions")]
        public Nullable<int> AvailableSlots { get; set; }
        [DisplayName("Expected Outputs")]
        public string ExpectedOutputs { get; set; }
        [DisplayName("Additional Information")]
        public string AdditionalInfo { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public bool AutoFilterOnAge { get; set; }
        public bool AutoFilterOnExperience { get; set; }
        public bool AutoFilterOnQualification { get; set; }
        public bool AutoFilterOnMajors { get; set; }
        public bool AutoFilterOnCompetence { get; set; }
        public bool AutoFilterOnCourses { get; set; }
        public string EmploymentTerms { get; set; }
        public int Administrator { get; set; }
        public string RoleType { get; set; }
        public string SupervisedRoles { get; set; }
        public Nullable<int> CopyVacID { get; set; }
        public Nullable<int> CopyRequestID { get; set; }
        public bool CopyFromVacancy { get; set; }
        public bool CopyFromRequest { get; set; }
        public bool SubmitForm { get; set; }

        public VacCreateVM()
        {
            AutoFilterOnAge = ORSDataProvider.GetAutoFilterOnAge();
            AutoFilterOnCompetence = ORSDataProvider.GetAutoFilterOnCompetence();
            AutoFilterOnCourses = ORSDataProvider.GetAutoFilterOnCourses();
            AutoFilterOnExperience = ORSDataProvider.GetAutoFilterOnExperience();
            AutoFilterOnMajors = ORSDataProvider.GetAutoFilterOnMajors();
            AutoFilterOnQualification = ORSDataProvider.GetAutoFilterOnQualfn();
            CopyFromVacancy = false;
            CopyFromRequest = false;
            SubmitForm = false;
        }

    }

    public class VacMajorVM
    {
        [Key]
        public int MajorID { get; set; }
        public int VacID { get; set; }
        public string Major { get; set; }
        public string MajorPriority { get; set; }
        public string Course { get; set; }
        public string NewCourse { get; set; }
        public bool SubmitForm { get; set; }

        public VacMajorVM()
        {
            SubmitForm = false;
            MajorPriority = "Accepted";
            Major = "University";
        }
    }

    public class VacQualfnVM
    {
        [Key]
        public int QID { get; set; }
        public int VacID { get; set; }
        public string AcademicLevel { get; set; }
        public string QualfnClass { get; set; }
        public string QualfnPriority { get; set; }
        public string AcademicLevelDescription { get; set; }
        public bool SubmitForm { get; set; }
        public string NewAward { get; set; }

        public VacQualfnVM()
        {
            SubmitForm = false;
            QualfnPriority = "Accepted";
        }
    }

    public class VacProfQualfnVM
    {
        [Key]
        public int QID { get; set; }
        public int VacID { get; set; }
        public string ProfessionalCourse { get; set; }
        public string Priority { get; set; }
        public bool SubmitForm { get; set; }
        public string NewCourse { get; set; }
    }

    public class VacCompetenceVM
    {
        [Key]
        public int CompId { get; set; }
        public int VacID { get; set; }
        [DisplayName("Competence Type")]
        public string CompetenceType { get; set; }
        public string Competence { get; set; }
        public string Description { get; set; }
    }

    public class VacApprovalVM
    {
        [Key]
        public int VacID { get; set; }
        [DisplayName("Job Ref")]
        public string VacRef { get; set; }
        [DisplayName("Job Title")]
        public string Description { get; set; }
        [DisplayName("Rank")]
        public string Grade { get; set; }
        public string Status { get; set; }
        public string FirstApprover { get; set; }
        public string FirstApproverComments { get; set; }
        public string SecondApprover { get; set; }
        public string SecondApproverComments { get; set; }
        public string ThirdApprover { get; set; }
        public string ThirdApproverComments { get; set; }
        public string CurrentProcessOwner { get; set; }
        public string ApprovalAction { get; set; }

    }

    public class VacAdvertVM
    {
        [Key]
        public int VacID { get; set; }
        [DisplayName("Job Ref")]
        public string VacRef { get; set; }
        [DisplayName("Job Title")]
        public string Description { get; set; }
        [DisplayName("Rank")]
        public string Grade { get; set; }
        [DisplayName("Positions")]
        public Nullable<int> AvailableSlots { get; set; }
        [DisplayName("Job Purpose")]
        public string Purpose { get; set; }
        public int? MinimumAge { get; set; }
        public int? MaximumAge { get; set; }
        public int? MinimumWorkExperience { get; set; }
        public string ReportingTo { get; set; }
        public string SalaryScale { get; set; }
        public string DutyStation { get; set; }
        public Nullable<System.DateTime> PublishDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string EmploymentTerms { get; set; }
    }

    public class VacPublishVM
    {
        [Key]
        public int VacID { get; set; }
        [DisplayName("Job Ref")]
        public string VacRef { get; set; }
        [DisplayName("Job Title")]
        public string Description { get; set; }
        [DisplayName("Rank")]
        public string Grade { get; set; }
        [DisplayName("Positions")]
        public Nullable<int> AvailableSlots { get; set; }
        [DisplayName("Job Purpose")]
        public string Purpose { get; set; }
        [Required]
        [DisplayName("Date of Publishing")]
        public System.DateTime PublishDate { get; set; }
        [Required]
        [DisplayName("Validity Period(days)")]
        public Nullable<int> ValidityPeriod { get; set; }
        public System.DateTime EndDate { get; set; }
        [Required]
        public string PublishAction { get; set; }
        public bool SubmitForm { get; set; }
        public string PublishDateLabel { get; set; }
        public string ValidityPeriodLabel { get; set; }
        public VacPublishVM()
        {
            SubmitForm = false;
        }
    }

    public class SelectVacVM
    {
        [Key]
        public int VacID { get; set; }
        public string SelectedAction { get; set; }
        public bool ConfirmAction { get; set; }
        public int CandidateID { get; set; }
        public string VacRef { get; set; }
        public string Description { get; set; }
    }

    public class ExtendVacVM
    {
        [Key]
        public int VacID { get; set; }
        public DateTime PublishDate { get; set; }
        public int Duration { get; set; }
        public DateTime EndDate { get; set; }
        public string SelectedAction { get; set; }
        public bool ConfirmAction { get; set; }
        public string VacRef { get; set; }
        public string Description { get; set; }
    }

    public class RequestVM
    {
        public int RequestID { get; set; }
        public string DepartmentCode { get; set; }
        public int RequestorID { get; set; }
        public string RequestorName { get; set; }
        public System.DateTime RequestDate { get; set; }
        public string Job { get; set; }
        public string PositionCode { get; set; }
        public string PositionName { get; set; }
        public Nullable<int> VacantPositions { get; set; }
        public Nullable<System.DateTime> DateRequired { get; set; }
        public Nullable<System.DateTime> DateFulfilled { get; set; }
        public Nullable<int> FilledPositions { get; set; }
        public string Comments { get; set; }
        public Nullable<int> MinAge { get; set; }
        public Nullable<int> MaxAge { get; set; }
        public Nullable<int> MinExperience { get; set; }
        public string MinQualfn { get; set; }
        public string ProfQualfn { get; set; }
        public string ReportingTo { get; set; }
        public string Supervises { get; set; }
        public string Responsibilities { get; set; }
        public string ExpectedOutputs { get; set; }
        public string EmploymentTerms { get; set; }
        public string NewDepartment { get; set; }
        public string NewJob { get; set; }
        public string NewPosition { get; set; }
        public string NewReportingTo { get; set; }
        public bool SubmitForm { get; set; }
    }

    public class VerifyRequestVM
    {
        public int RequestID { get; set; }
        public int RequestorID { get; set; }
        public string DepartmentName { get; set; }
        public string PositionCode { get; set; }
        public string PositionName { get; set; }
        public int VacantPositions { get; set; }
        public bool Verified { get; set; }
        public string VerifiedBy { get; set; }
    }

}
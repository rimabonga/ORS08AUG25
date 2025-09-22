using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class InterviewValue
    {
        public int InterviewID;
        public string InterviewName;
    }

    public class InterviewVM
    {
        [Key]
        public int InterviewID { get; set; }
        public Nullable<int> VacID { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string SlotType { get; set; }
        public Nullable<decimal> MinimumScore { get; set; }
        public Nullable<decimal> TotalSectionScore { get; set; }
        public Nullable<int> ScoreTemplateID { get; set; }
        public Nullable<System.DateTime> InvitationDate { get; set; }
        public string InterviewStatus { get; set; }
        public bool Enabled { get; set; }
        public string PlanName { get; set; }
        public int TaskOrder { get; set; }
        public int PlanID { get; set; }
        public Nullable<int> Duration { get; set; }
        public Nullable<int> Interval { get; set; }
        public Nullable<bool> AutoProgress { get; set; }
        public string AssessmentType { get; set; }
        public int PredecessorID { get; set; }
        public bool FinalTask { get; set; }
        public int PreviousInterviewID { get; set; }

        public Nullable<int> PrevInterviewID { get; set; }
        public Nullable<decimal> PrevInterviewScoreRate { get; set; }
        public bool ShowPreviousInterviews { get; set; }
        public Nullable<int> MaxSuccessfulPerPosition { get; set; }
        public Nullable<int> Administrator { get; set; }
        public string AggregationMethod { get; set; }

        public InterviewVM()
        {
            Duration = 240;
            Interval = 20;
            AutoProgress = false;
            SlotType = "Multiple";
            PrevInterviewScoreRate = 0;
            AggregationMethod = "Average";

        }

    }

    public class InterviewSearchVM
    {
        public int VacID { get; set; }
        public string Type { get; set; }
        public string SlotType { get; set; }
        public Nullable<System.DateTime> InvitationDate { get; set; }
        public string PlanName { get; set; }
        public int TaskOrder { get; set; }
    }
    public class InterviewScheduleVM
    {
        [Key]
        public int ScheduleID { get; set; }
        [Required]
        public int InterviewID { get; set; }
        [Required]
        public System.DateTime InterviewDate { get; set; }
        [Required]
        public System.DateTime StartTime { get; set; }
        [Required]
        public int Duration { get; set; }
        public string Venue { get; set; }
        public Nullable<int> AppnID { get; set; }
        public string SelectedAppnID { get; set; }
        public string SelectedCandidateID { get; set; }
        public string SelectedAction { get; set; }
        public int CandidateID { get; set; }
        public string Status { get; set; }
        public string SlotType { get; set; }
        public Nullable<int> VacID { get; set; }
        public System.DateTime EndTime { get; set; }
        public int SourceInterviewID { get; set; }
        public string SourceAssessmentType { get; set; }
        public Nullable<int> SourceVacID { get; set; }
        public int PlanID { get; set; }
        public string VacList { get; set; }
        public string ListType { get; set; }
        public List<int> ApplicantList { get; set; }

        public InterviewScheduleVM()
        {
            ListType = "Candidate IDs";
        }
    }


    public class ConfirmVM
    {
        [Key]
        public int InterviewID { get; set; }
        public int ScheduleID { get; set; }
        public bool ConfirmAction { get; set; }
        public string SelectedAction { get; set; }
        public string MessagePrompt { get; set; }
        

    }
    public class ScoreTemplateVM
    {
        [Key]
        public int TemplateID { get; set; }
        public string TemplateName { get; set; }
        public string TargetInterviewType { get; set; }
        public int MaximumScore { get; set; }
    }

    public class ScoreSheetVM
    {
        [Key]
        public int SheetID { get; set; }
        public int ScheduleID { get; set; }
        public int InterviewerID { get; set; }
        public bool ShowApplicant { get; set; }
        public bool ShowVacDetails { get; set; }
        public string ApplicantIndex { get; set; }
        public string VacRef { get; set; }
        public string VacDescription { get; set; }
        public bool ShowSectionA { get; set; }
        public bool ShowSectionB { get; set; }
        public bool ShowSectionC { get; set; }
        public bool ShowSectionD { get; set; }
        public bool ShowSectionE { get; set; }
        public bool ShowSectionF { get; set; }
        public bool ShowSectionG { get; set; }
        public string SectionADesc { get; set; }
        public string SectionBDesc { get; set; }
        public string SectionCDesc { get; set; }
        public string SectionDDesc { get; set; }
        public string SectionEDesc { get; set; }
        public string SectionFDesc { get; set; }
        public string SectionGDesc { get; set; }
        public Nullable<decimal> SectionAScore { get; set; }
        public Nullable<decimal> SectionBScore { get; set; }
        public Nullable<decimal> SectionCScore { get; set; }
        public Nullable<decimal> SectionDScore { get; set; }
        public Nullable<decimal> SectionEScore { get; set; }
        public Nullable<decimal> SectionFScore { get; set; }
        public Nullable<decimal> SectionGScore { get; set; }
        public Nullable<decimal> SectionAMax { get; set; }
        public Nullable<decimal> SectionBMax { get; set; }
        public Nullable<decimal> SectionCMax { get; set; }
        public Nullable<decimal> SectionDMax { get; set; }
        public Nullable<decimal> SectionEMax { get; set; }
        public Nullable<decimal> SectionFMax { get; set; }
        public Nullable<decimal> SectionGMax { get; set; }
        public bool ShowSectionA1 { get; set; }
        public bool ShowSectionB1 { get; set; }
        public bool ShowSectionC1 { get; set; }
        public bool ShowSectionD1 { get; set; }
        public bool ShowSectionE1 { get; set; }
        public bool ShowSectionF1 { get; set; }
        public bool ShowSectionG1 { get; set; }
        public bool ShowSectionA2 { get; set; }
        public bool ShowSectionB2 { get; set; }
        public bool ShowSectionC2 { get; set; }
        public bool ShowSectionD2 { get; set; }
        public bool ShowSectionE2 { get; set; }
        public bool ShowSectionF2 { get; set; }
        public bool ShowSectionG2 { get; set; }
        public bool ShowSectionA3 { get; set; }
        public bool ShowSectionB3 { get; set; }
        public bool ShowSectionC3 { get; set; }
        public bool ShowSectionD3 { get; set; }
        public bool ShowSectionE3 { get; set; }
        public bool ShowSectionF3 { get; set; }
        public bool ShowSectionG3 { get; set; }
        public bool ShowSectionA4 { get; set; }
        public bool ShowSectionB4 { get; set; }
        public bool ShowSectionC4 { get; set; }
        public bool ShowSectionD4 { get; set; }
        public bool ShowSectionE4 { get; set; }
        public bool ShowSectionF4 { get; set; }
        public bool ShowSectionG4 { get; set; }
        public bool ShowSectionA5 { get; set; }
        public bool ShowSectionB5 { get; set; }
        public bool ShowSectionC5 { get; set; }
        public bool ShowSectionD5 { get; set; }
        public bool ShowSectionE5 { get; set; }
        public bool ShowSectionF5 { get; set; }
        public bool ShowSectionG5 { get; set; }
        public string SectionA1Desc { get; set; }
        public string SectionB1Desc { get; set; }
        public string SectionC1Desc { get; set; }
        public string SectionD1Desc { get; set; }
        public string SectionE1Desc { get; set; }
        public string SectionF1Desc { get; set; }
        public string SectionG1Desc { get; set; }
        public Nullable<decimal> SectionA1Score { get; set; }
        public Nullable<decimal> SectionB1Score { get; set; }
        public Nullable<decimal> SectionC1Score { get; set; }
        public Nullable<decimal> SectionD1Score { get; set; }
        public Nullable<decimal> SectionE1Score { get; set; }
        public Nullable<decimal> SectionF1Score { get; set; }
        public Nullable<decimal> SectionG1Score { get; set; }
        public Nullable<decimal> SectionA1Max { get; set; }
        public Nullable<decimal> SectionB1Max { get; set; }
        public Nullable<decimal> SectionC1Max { get; set; }
        public Nullable<decimal> SectionD1Max { get; set; }
        public Nullable<decimal> SectionE1Max { get; set; }
        public Nullable<decimal> SectionF1Max { get; set; }
        public Nullable<decimal> SectionG1Max { get; set; }
        public string SectionA2Desc { get; set; }
        public string SectionB2Desc { get; set; }
        public string SectionC2Desc { get; set; }
        public string SectionD2Desc { get; set; }
        public string SectionE2Desc { get; set; }
        public string SectionF2Desc { get; set; }
        public string SectionG2Desc { get; set; }
        public Nullable<decimal> SectionA2Score { get; set; }
        public Nullable<decimal> SectionB2Score { get; set; }
        public Nullable<decimal> SectionC2Score { get; set; }
        public Nullable<decimal> SectionD2Score { get; set; }
        public Nullable<decimal> SectionE2Score { get; set; }
        public Nullable<decimal> SectionF2Score { get; set; }
        public Nullable<decimal> SectionG2Score { get; set; }
        public Nullable<decimal> SectionA2Max { get; set; }
        public Nullable<decimal> SectionB2Max { get; set; }
        public Nullable<decimal> SectionC2Max { get; set; }
        public Nullable<decimal> SectionD2Max { get; set; }
        public Nullable<decimal> SectionE2Max { get; set; }
        public Nullable<decimal> SectionF2Max { get; set; }
        public Nullable<decimal> SectionG2Max { get; set; }
        public string SectionA3Desc { get; set; }
        public string SectionB3Desc { get; set; }
        public string SectionC3Desc { get; set; }
        public string SectionD3Desc { get; set; }
        public string SectionE3Desc { get; set; }
        public string SectionF3Desc { get; set; }
        public string SectionG3Desc { get; set; }
        public Nullable<decimal> SectionA3Score { get; set; }
        public Nullable<decimal> SectionB3Score { get; set; }
        public Nullable<decimal> SectionC3Score { get; set; }
        public Nullable<decimal> SectionD3Score { get; set; }
        public Nullable<decimal> SectionE3Score { get; set; }
        public Nullable<decimal> SectionF3Score { get; set; }
        public Nullable<decimal> SectionG3Score { get; set; }
        public Nullable<decimal> SectionA3Max { get; set; }
        public Nullable<decimal> SectionB3Max { get; set; }
        public Nullable<decimal> SectionC3Max { get; set; }
        public Nullable<decimal> SectionD3Max { get; set; }
        public Nullable<decimal> SectionE3Max { get; set; }
        public Nullable<decimal> SectionF3Max { get; set; }
        public Nullable<decimal> SectionG3Max { get; set; }
        public string SectionA4Desc { get; set; }
        public string SectionB4Desc { get; set; }
        public string SectionC4Desc { get; set; }
        public string SectionD4Desc { get; set; }
        public string SectionE4Desc { get; set; }
        public string SectionF4Desc { get; set; }
        public string SectionG4Desc { get; set; }
        public Nullable<decimal> SectionA4Score { get; set; }
        public Nullable<decimal> SectionB4Score { get; set; }
        public Nullable<decimal> SectionC4Score { get; set; }
        public Nullable<decimal> SectionD4Score { get; set; }
        public Nullable<decimal> SectionE4Score { get; set; }
        public Nullable<decimal> SectionF4Score { get; set; }
        public Nullable<decimal> SectionG4Score { get; set; }
        public Nullable<decimal> SectionA4Max { get; set; }
        public Nullable<decimal> SectionB4Max { get; set; }
        public Nullable<decimal> SectionC4Max { get; set; }
        public Nullable<decimal> SectionD4Max { get; set; }
        public Nullable<decimal> SectionE4Max { get; set; }
        public Nullable<decimal> SectionF4Max { get; set; }
        public Nullable<decimal> SectionG4Max { get; set; }
        public string SectionA5Desc { get; set; }
        public string SectionB5Desc { get; set; }
        public string SectionC5Desc { get; set; }
        public string SectionD5Desc { get; set; }
        public string SectionE5Desc { get; set; }
        public string SectionF5Desc { get; set; }
        public string SectionG5Desc { get; set; }
        public Nullable<decimal> SectionA5Score { get; set; }
        public Nullable<decimal> SectionB5Score { get; set; }
        public Nullable<decimal> SectionC5Score { get; set; }
        public Nullable<decimal> SectionD5Score { get; set; }
        public Nullable<decimal> SectionE5Score { get; set; }
        public Nullable<decimal> SectionF5Score { get; set; }
        public Nullable<decimal> SectionG5Score { get; set; }
        public Nullable<decimal> SectionA5Max { get; set; }
        public Nullable<decimal> SectionB5Max { get; set; }
        public Nullable<decimal> SectionC5Max { get; set; }
        public Nullable<decimal> SectionD5Max { get; set; }
        public Nullable<decimal> SectionE5Max { get; set; }
        public Nullable<decimal> SectionF5Max { get; set; }
        public Nullable<decimal> SectionG5Max { get; set; }
        public Nullable<decimal> TotalScore { get; set; }
        public Nullable<decimal> TotalMaxScore { get; set; }
        public Nullable<decimal> PercentageScore { get; set; }
        public string Status { get; set; }
        public int InterviewID { get; set; }
        public int CandidateID { get; set; }
        public int AppnID { get; set; }
        public bool SubmitForm { get; set; }
        public string InterviewerName { get; set; }

        public ScoreSheetVM()
        {
            SubmitForm = false;
        }
    }

    public class SSVM
    {
        [Key]
        public int InterviewID { get; set; }
        public Nullable<int> ScheduleID { get; set; }
        public Nullable<int> InterviewerID { get; set; }
        public bool Confirm { get; set; }
    }

    public class ScoreSectionVM
    {
        [Key]
        public int SectionID { get; set; }
        public int TemplateID { get; set; }
        public string SectionNumber { get; set; }
        public string Description { get; set; }
        public decimal SectionScore { get; set; }
    }

    public class ScoreSubSectionVM
    {
        [Key]
        public int SubSectionID { get; set; }
        public int SectionID { get; set; }
        public int TemplateID { get; set; }
        public string SubSectionNumber { get; set; }
        public string Description { get; set; }
        public decimal SubSectionScore { get; set; }
    }
    public class InterviewerVM
    {
        [Key]
        public int InterviewerID { get; set; }
        public int InterviewID { get; set; }

        public Nullable<int> SupplierID { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<int> Alternate { get; set; }
        public bool Autoschedule { get; set; }


    }

    public class InvitationVM
    {
        [Key]
        public int InterviewID { get; set; }
        public bool SendMail { get; set; }
        public bool SendNotification { get; set; }
        public string Comment { get; set; }
        public int ScheduleID { get; set; }
    }

    

    public class InterviewerScheduleVM
    {
        [Key]
        public int ScheduleID { get; set; }
        public int InterviewID { get; set; }
        public string InterviewDescr { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string Username { get; set; }
        public int AppnID { get; set; }
        public string ApplicantName { get; set; }
        public int VacID { get; set; }
        public string VacRef { get; set; }
        public string VacDescr { get; set; }
        public DateTime InterviewDate { get; set; }
        public DateTime StartTime { get; set; }
        public int Duration { get; set; }
        public string Venue { get; set; }
        public int CandidateID { get; set; }
        public string Status { get; set; }
        public bool ConfirmAction { get; set; }
    }

    public class AggregateScoreVM
    {
        [Key]
        public int Id { get; set; }
        public int InterviewID { get; set; }
        public int ScheduleID { get; set; }
        public Nullable<decimal> AverageScore { get; set; }
        public Nullable<decimal> MaxScore { get; set; }
        public Nullable<decimal> MinScore { get; set; }
        public Nullable<decimal> SDScore { get; set; }
        public Nullable<int> Ranking { get; set; }
        public string Assessment { get; set; }
        public string ApprovalStatus { get; set; }
        public string FirstApprover { get; set; }
        public string FirstApproverComments { get; set; }
        public string SecondApprover { get; set; }
        public string SecondApproverComments { get; set; }
        public string ThirdApprover { get; set; }
        public string ThirdApproverComments { get; set; }
        public string CurrentProcessOwner { get; set; }
        public Nullable<decimal> PrevInterviewScore { get; set; }
        public Nullable<decimal> Contribution { get; set; }
        public Nullable<decimal> FinalAverageScore { get; set; }
    }

    public class InteviewAggregateVM
    {
        [Key]
        public int InterviewID { get; set; }
        public string FirstApprover { get; set; }
        public string SecondApprover { get; set; }
        public string ThirdApprover { get; set; }

        //selected actions: View, Create, Update, Approve
        public string SelectedAction { get; set; }
        public bool SubmitForm { get; set; }
        public int VacID { get; set; }
        public int NextInterviewID { get; set; }

        public InteviewAggregateVM()
        {
            SubmitForm = false;
        }

    }

    public class ScoresListVM
    {
        [Key]
        public int Id { get; set; }
        public int InterviewID { get; set; }
        public int ScheduleID { get; set; }
        public Nullable<decimal> AverageScore { get; set; }
        public Nullable<decimal> MaxScore { get; set; }
        public Nullable<decimal> MinScore { get; set; }
        public Nullable<decimal> SDScore { get; set; }
        public Nullable<int> Ranking { get; set; }
        public string Assessment { get; set; }
        public DateTime InterviewDate { get; set; }
        public int CandidateID { get; set; }
        public string Name { get; set; }
        public bool RankSelected { get; set; }
        public bool Selected { get; set; }
        public Nullable<decimal> FinalAverageScore { get; set; }
        public Nullable<decimal> PrevInterviewScore { get; set; }
        public Nullable<decimal> Contribution { get; set; }
        public string ApprovalStatus { get; set; }
        public string SelectionMethod { get; set; }
    }

    public class SelectPlanVM
    {
        [Key]
        public Nullable<int> InterviewID { get; set; }
        public bool ConfirmAction { get; set; }
        public string SelectedAction { get; set; }
        public string ReturnUrl { get; set; }
        public Nullable<int> PlanID { get; set; }
        public bool SubmitForm { get; set; }

        public SelectPlanVM()
        {
            SubmitForm = false;
            ConfirmAction = false;
        }
    }

    public class SelectInterviewPlanVM
    {
        [Key]
        public int PlanID { get; set; }
        public bool ConfirmAction { get; set; }
        public string SelectedAction { get; set; }
    }

    public class SelectCandidateSourceVM
    {
        [Key]
        public int InterviewID { get; set; }
        public string SourceType { get; set; }
        public int? CandidateSourceInterviewID { get; set; }
        public bool ConfirmAction { get; set; }
        public string SelectedAction { get; set; }
        public string SelectedCandidateID { get; set; }

    }

    public class PlanVM
    {
        [Key]
        public Nullable<int> PlanID { get; set; }
        public string PlanName { get; set; }
        public string PlanStatus { get; set; }
        public bool AutoSchedule { get; set; }
        public string VacList { get; set; }

        public PlanVM()
        {
            PlanStatus = "Never Opened";
        }
    }

    public class InterviewSummaryVM
    {
        [Key]
        public int InterviewID { get; set; }
        public int PlanID { get; set; }
        public bool ConfirmAction { get; set; }
        public int TotalScheduled { get; set; }
        public int TotalAssessed { get; set; }
        public int TotalPending { get; set; }
        public int TotalCanceled { get; set; }
        public int TotalPassed { get; set; }
        public int TotalFailed { get; set; }
    }

    public class PlanSummaryVM
    {
        [Key]
        public int PlanID { get; set; }
        public bool ConfirmAction { get; set; }
    }

    public class RankingTemplateVM
    {
        [Key]
        public int RankTemplateID { get; set; }
        public string RankTemplateName { get; set; }
        public Nullable<bool> Enabled { get; set; }
    }

    public class RankingTemplateDetailVM
    {
        [Key]
        public int RankTemplateDetailID { get; set; }
        public int RankTemplateID { get; set; }
        public string RankingArea { get; set; }
        public string Specification { get; set; }
        public int Weight { get; set; }
        public Nullable<int> LowerSpec { get; set; }
        public Nullable<int> UpperSpec { get; set; }
    }

    public class RankingVM
    {
        public int InterviewID { get; set; }
        public bool ConfirmAction { get; set; }
        public bool RankingItemsCreated { get; set; }
    }

    public class SelectInterviewVM
    {
        public int InterviewID { get; set; }
        public int PlanID { get; set; }
    }

    public class ScoreSheetExportVM
    {
       public int SheetID { get; set; }
        public int ScheduleID { get; set; }
        public int InterviewerID { get; set; }
        public int InterviewID { get; set; }
        public string ApplicantName { get; set; }
        public Nullable<decimal> SectionA { get; set; }
        public Nullable<decimal> SectionB { get; set; }
        public Nullable<decimal> SectionC { get; set; }
        public Nullable<decimal> SectionD { get; set; }
        public Nullable<decimal> SectionE { get; set; }
        public Nullable<decimal> SectionF { get; set; }
        public Nullable<decimal> SectionG { get; set; }
        public Nullable<decimal> SectionTotal { get; set; }
        public int CandidateID { get; set; }

    }

    public class CompleteInterviewVM
    {
        public int InterviewID { get; set; }
        public Nullable<int> NextInterviewID { get; set; }
        public bool ConfirmAction { get; set; }
        public string SelectedAction { get; set; }
        public bool SubmitForm { get; set; }
        public int PlanID { get; set; }

        public int TotalScheduled { get; set; }
        public int TotalAssessed { get; set; }
        public int TotalPending { get; set; }
        public int TotalCanceled { get; set; }
        public int TotalPassed { get; set; }
        public int TotalFailed { get; set; }
        public int TotalApproved { get; set; }

        public CompleteInterviewVM()
        {
            SubmitForm = false;
        }
    }

    public class MyInterviewVM
    {
        [Key]
        public int InterviewID { get; set; }
        public Nullable<int> VacID { get; set; }
        public string VacRef { get; set; }
        public string VacDescr { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string SlotType { get; set; }
    }
}
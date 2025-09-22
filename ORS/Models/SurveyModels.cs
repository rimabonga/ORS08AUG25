using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class SurveyVM
    {
        public int SurveyID { get; set; }
        public string Template { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string TargetGroup { get; set; }
        public int VacID { get; set; }

    }

    public class SurveyQuestionVM
    {
        [Key]
        public int QuestionID { get; set; }
        [Required]
        public string Template { get; set; }
        [Required]
        public string Question { get; set; }
        public string AnswerType { get; set; }
        public bool IncludeComment { get; set; }
        public string CommentLeadText { get; set; }
        public Nullable<int> MaxLength { get; set; }
        public string DisplayType { get; set; }
        public string Alignment { get; set; }

        public SurveyQuestionVM()
        {
            IncludeComment = false;
            MaxLength = 800;
            DisplayType = "Text Only";
            Alignment = "Horizontal";
        }
    }

    public class SurveyInvitationVM
    {
        public int InvitationID { get; set; }
        public int SurveyID { get; set; }
        public string Respondent { get; set; }
        public bool Notified { get; set; }
        public bool Responded { get; set; }
    }

    public class RespondentInvitationVM
    {
        public int SurveyID { get; set; }
        public int VacID { get; set; }
        public bool ShowApplicants { get; set; }
        public bool ShowUsers { get; set; }
        public bool ShowVacancyApplicants { get; set; }
        public string Respondents { get; set; }
        public RespondentInvitationVM()
        {
            ShowUsers = false;
            ShowApplicants = false;
            ShowVacancyApplicants = false;
        }
        public RespondentInvitationVM(int surveyID)
        {
            SurveyID = surveyID;
            ShowUsers = false;
            ShowApplicants = false;
            ShowVacancyApplicants = false;
        }
    }

    public class SurveyResponsVM
    {
        public int ResponseID { get; set; }
        public string Respondent { get; set; }
        public int SurveyID { get; set; }
        public int QuestionID { get; set; }
        public string Question { get; set; }
        public string AnswerOption { get; set; }
        public string CommentText { get; set; }
        public string AnswerText { get; set; }
        public string Status { get; set; }
        public string QuestionLabel { get; set; }
        public string CommentLabel { get; set; }
        public List<string> AnswerOptionList { get; set; }
        public int OptionNumber { get; set; }
        public string DisplayType { get; set; }
        public string Alignment { get; set; }
    }

    public class ResponseSummaryVM
    {
        public string Respondent { get; set; }
        public int SurveyID { get; set; }
        public DateTime SubmitDate { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalResponses { get; set; }
        public string ErrorMessage { get; set; }

    }

    public class UserPicVM
    {
        public string Username { get; set; }
        public byte[] SignaturePic { get; set; }
    }
}
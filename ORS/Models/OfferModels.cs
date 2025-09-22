using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class OfferVM
    {
        public int OfferID { get; set; }
        public int VacID { get; set; }
        public int? AppnID { get; set; }
        public string Grade { get; set; }
        public string SalaryScale { get; set; }
        public Nullable<decimal> Salary { get; set; }
        public string DutyStation { get; set; }
        public Nullable<int> DailyWorkHours { get; set; }
        public string NormalStartTime { get; set; }
        public string OtherConditionsOfService { get; set; }
        public Nullable<System.DateTime> OfferSendDate { get; set; }
        public Nullable<System.DateTime> OfferNotificationDate { get; set; }
        public Nullable<System.DateTime> OfferResponseDate { get; set; }
        public string OfferResponse { get; set; }
        public int LastInterviewID { get; set; }
        public int PlanID { get; set; }
        public string ReportingTo { get; set; }
        public string SupervisedRoles { get; set; }
        public string Job { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string EmploymentTerms { get; set; }
        public string Description { get; set; }
        public string VacRef { get; set; }
        public string Purpose { get; set; }
        public string Status { get; set; }
        public bool Approved { get; set; }
        public Nullable<System.DateTime> PromisedReportingDate { get; set; }
        public string ResponseDeadline { get; set; }
    }


    public class SecurityVetVM
    {
        [Key]
        public int OfferID { get; set; }
        public int CandidateID { get; set; }
        public Nullable<bool> SecurityVetted { get; set; }
        public string SecurityVettedBy { get; set; }
        public Nullable<System.DateTime> SecurityVetDate { get; set; }
        public byte[] SecurityVetReport { get; set; }

        public string SecurityAdmin { get; set; }
        public string CandidateName { get; set; }
        public string Position { get; set; }
        public string VacRef { get; set; }
        public string Job { get; set; }
        public string SecurityStatus { get; set; }
        public string SecurityComments { get; set; }
    }

    public class MedicalVetVM
    {
        [Key]
        public int OfferID { get; set; }
        public int CandidateID { get; set; }
        public Nullable<bool> MedicalVetted { get; set; }
        public string MedicalVettedBy { get; set; }
        public Nullable<System.DateTime> MedicalVetDate { get; set; }
        public byte[] MedicalVetReport { get; set; }

        public string MedicalAdmin { get; set; }
        public string CandidateName { get; set; }
        public string Position { get; set; }
        public string VacRef { get; set; }
        public string Job { get; set; }
        public string MedicalStatus { get; set; }
        public string MedicalComments { get; set; }
    }


}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ORS.Models
{
    public class NotificationVM
    {
        [Key]
        public int Id { get; set; }
        public Nullable<int> UserID { get; set; }
        public string Username { get; set; }
        public Nullable<System.DateTime> NotificationDate { get; set; }
        public string Message { get; set; }
        public Nullable<bool> ReadStatus { get; set; }
        public string Subject { get; set; }
        public Nullable<int> LinkID { get; set; }
        public string MessageType { get; set; }
        public string SelectedCandidateID { get; set; }
        public string SelectedUsernames { get; set; }
        public string ListSource { get; set; }
        public int VacID { get; set; }
        public int InterviewID { get; set; }
        public bool IsAdmin { get; set; }
        public bool LimitToList { get; set; }
        public int OfferID { get; set; }
        public string Status { get; set; }
        public string Url { get; set; }
        public string Email { get; set; }
        public int Recipients { get; set; }
        public bool ConfirmAction { get; set; }

        public NotificationVM()
        {
            Subject = "Note";
            MessageType = "Notice";
            ReadStatus = false;
            NotificationDate = DateTime.Now;
            VacID = 0;
            InterviewID = 0;
            ListSource = "Applicants";
            IsAdmin = false;
            LimitToList = false;
            Status = "Active";
            ConfirmAction = false;
        }

    }

    public class NotificationDetailVM
    {
        [Key]
        public int Id { get; set; }
        public Nullable<int> UserID { get; set; }
        public string Username { get; set; }
        public Nullable<System.DateTime> NotificationDate { get; set; }
        public string Message { get; set; }
        public Nullable<bool> ReadStatus { get; set; }
        public string Subject { get; set; }
        public string MessageType { get; set; }
        public string Description { get; set; }

        public string Status { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }

    }


}
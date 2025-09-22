using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace ORS.Models
{
    public class UploadParams
    {
        public string DocumentName { get; set; }
        public string[] AllowedFileExtensions { get; set; }
        public int FileMaximumSize { get; set; }
        public bool AllowMultipleUploads { get; set; }
        public string DestinationTable { get; set; }
        public string DestinationColumn { get; set; }
        public int DestinationID { get; set; }
        public string ReturnUrl { get; set; }
        public bool EnableFileList { get; set; }
        public bool EnableDragAndDrop { get; set; }
        public DevExpress.Web.UploadControlUploadMode UploadMode { get; set; }
        public string CallController { get; set; }
        public string CallAction { get; set; }
        public object ObjectRouteValues { get; set; }
        public string UploadResult { get; set; }
    }

    public class WFVM
    {
        [Key]
        public int WFID { get; set; }
        public string WFType { get; set; }
        public string WFApprover { get; set; }
        public string WFPreparer { get; set; }
        public string WFVerifier1 { get; set; }
        public string WFVerifier2 { get; set; }
        public string WFVerifier3 { get; set; }
        public string WFCurrentOwner { get; set; }
        public string WFStatus { get; set; }
        public string ApproverComment { get; set; }
        public string Verifier1Comment { get; set; }
        public string Verifier2Comment { get; set; }
        public string Verifier3Comment { get; set; }
        public string PreparerComment { get; set; }
        public bool Approved { get; set; }
        public bool Verified1 { get; set; }
        public bool Verified2 { get; set; }
        public bool Verified3 { get; set; }
        public string WFProcess { get; set; }
        public byte[] Attachment { get; set; }
        public Nullable<System.DateTime> Verifier1Date { get; set; }
        public Nullable<System.DateTime> Verifier2Date { get; set; }
        public Nullable<System.DateTime> Verifier3Date { get; set; }
        public Nullable<System.DateTime> ApproverDate { get; set; }
        public Nullable<System.DateTime> SubmitDate { get; set; }
        public Nullable<int> InterviewID { get; set; }
        public string Vacancies { get; set; }
        public bool ShowForwardButton { get; set; }
        public bool ShowReturnButton { get; set; }
        public bool ShowApprovalButton { get; set; }
        public bool ShowEditButton { get; set; }
        public bool ShowNewButton { get; set; }
        public bool ShowRecallButton { get; set; }
        public bool ShowOpenAttachment { get; set; }
        public string NewWFOwner { get; set; }
        public bool ShowChangeWFOwner { get; set; }
        
        public string WFComment { get; set; }
        public int VacID { get; set; }
        public bool SubmitForm { get; set; }
        public bool NewRecord { get; set; }
        
        public WFVM()
        {
            ShowApprovalButton = false;
            ShowEditButton = false;
            ShowForwardButton = false;
            ShowNewButton = false;
            ShowReturnButton = false;
            ShowRecallButton = false;
            ShowOpenAttachment = false;
            ShowChangeWFOwner = false;
            SubmitForm = true;
            NewRecord = true;
        }
    }

    public class WFDetailVM
    {
        [Key]
        public int WFDetailID { get; set; }
        public int WFItemID { get; set; }
        public string WFStatus { get; set; }
        public string WFComments { get; set; }
        public int WFID { get; set; }
    }

    public class WFVacancyVM
    {
        public int WFID { get; set; }
        public List<int> SelectedVacID { get; set; }
    }
}
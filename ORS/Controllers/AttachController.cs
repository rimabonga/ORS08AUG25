using DevExpress.Web;
using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using ORS.Models;
using System.Data.Entity.Validation;

namespace ORS.Controllers
{
    public class AttachController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }


        // GET: Attach
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AttachImage(int id, string imageType)
        {
            Session["CandidateID"] = id;
            Session["ImageType"] = imageType;
            ViewBag.CandidateID = id;
            return View();
        }

        public ActionResult AttachDoc(int id, string docType)
        {
            Session["CandidateID"] = id;
            Session["DocType"] = docType;
            ViewBag.CandidateID = id;
            return View();
        }

        /// <summary>
        /// Opens a page containing the Upload Control to select files
        /// </summary>
        /// <returns></returns>
        public ActionResult AttachFile(int id, string docType)
        {
            //buuld the parameter object and pass to a session variable
            ViewBag.DestinationID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            UploadParams vm = new UploadParams();

            switch (docType)
            {
                case "CV":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "CV";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "Portrait":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "Portrait";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "NIDFront":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "NIDFront";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    vm.CallController = "Candidate";
                    vm.CallAction = "Edit";
                    vm.ObjectRouteValues = new { id = vm.DestinationID };
                    break;
                case "NIDBack":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "NIDBack";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "BirthCertificate":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "BirthCertificate";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "Passport":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "PassportImage";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "Certificate":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "QualfnCopy";
                    vm.DestinationTable = "Qualfns";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "Transcript":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "TranscriptCopy";
                    vm.DestinationTable = "Qualfns";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;
                case "WF":
                    vm.AllowedFileExtensions = new string[] { ".pdf" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "Attachment";
                    vm.DestinationTable = "Workflows";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    vm.EnableFileList = true;
                    vm.EnableDragAndDrop = true;
                    vm.UploadMode = UploadControlUploadMode.Advanced;
                    break;

            }

            Session["UploadParameters"] = vm;
            return View(vm);
        }


        public ActionResult UploadControlUpload()
        {
            string[] errors;


            UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                AttachControllerAttachmentUploadSettings.UploadValidationSettings, out errors, (s, e) => { },
                UploadControl_FilesUploadComplete);

            return null;
        }

        public ActionResult UploadControlUploadDoc()
        {
            string[] errors;


            UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                AttachControllerDocUploadSettings.UploadValidationSettings, out errors, (s, e) => { },
                UploadControl_FilesUploadComplete);

            return null;
        }

        public void UploadControl_FilesUploadComplete(object sender, FilesUploadCompleteEventArgs e)
        {
            UploadedFile[] files = ((MVCxUploadControl)sender).UploadedFiles;

            UploadParams vm = (UploadParams)Session["UploadParameters"];

            if (files.Length > 0)
            {
                if (files[0].IsValid && !string.IsNullOrWhiteSpace(files[0].FileName))
                {
                    string saveFoler = "~/Content/Uploads/Docs/";
                    //string resultFilePath = "~/Content/" + files[i].FileName;
                    //files[i].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    string resultFilePath = saveFoler + files[0].FileName;
                    files[0].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    string file = string.Format("{0} ({1}KB --- {2})", files[0].FileName, files[0].ContentLength / 1024, vm.DocumentName);
                    string url = ((IUrlResolutionService)sender).ResolveClientUrl(resultFilePath);

                    e.CallbackData += file + "|" + url + "|";

                    FileInfo fInfo = new FileInfo(files[0].FileName);


                    string docType = vm.DocumentName;
                    if (vm.DestinationTable == "Candidates")
                    {
                        int candidateID = vm.DestinationID;
                        Candidate candidate = db.Candidates.Find(candidateID);
                        if (candidate != null)
                        {
                            switch (docType)
                            {
                                case "Portrait":

                                    candidate.Portrait = files[0].FileBytes;
                                    break;
                                case "NIDFront":
                                    candidate.NIDFront = files[0].FileBytes;
                                    break;
                                case "NIDBack":
                                    candidate.NIDBack = files[0].FileBytes;
                                    break;
                                case "BirthCertificate":
                                    candidate.BirthCertificate = files[0].FileBytes;
                                    break;
                                case "CV":
                                    candidate.CV = files[0].FileBytes;
                                    break;

                                case "Passport":
                                    candidate.PassportImage = files[0].FileBytes;
                                    break;
                            }


                            db.Entry(candidate).State = System.Data.Entity.EntityState.Modified;
                            //db.SaveChanges();
                            try
                            {
                                db.SaveChanges();
                                //log the event
                                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate " + candidate.CandidateID.ToString() + " profile updated", "Candidates", (string)Session["CurrentUser"]);

                            }
                            catch (DbEntityValidationException er)
                            {
                                var msg = Utils.GetValidatorErrors(er);
                                Utils.LogError(msg);
                            }
                        }
                    }

                    if (vm.DestinationTable == "Qualfns")
                    {
                        int qID = vm.DestinationID;
                        Qualfn qualfn = db.Qualfns.Find(qID);

                        if (qualfn != null)
                        {
                            if (docType == "Certificate")
                            {
                                qualfn.QualfnCopy = files[0].FileBytes;
                            }
                            if (docType == "Transcript")
                            {
                                qualfn.TranscriptCopy = files[0].FileBytes;
                            }

                            db.Entry(qualfn).State = System.Data.Entity.EntityState.Modified;
                            //db.SaveChanges();
                            try
                            {
                                db.SaveChanges();
                                //log the event
                                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate qualification " + qualfn.QualfnID.ToString() + " updated", "Candidates", (string)Session["CurrentUser"]);

                            }
                            catch (DbEntityValidationException er)
                            {
                                var msg = Utils.GetValidatorErrors(er);
                                Utils.LogError(msg);
                            }
                        }
                    }

                    if (vm.DestinationTable == "Workflows")
                    {
                        int wfID = vm.DestinationID;
                        Workflow wf = db.Workflows.Find(wfID);

                        if (wf != null)
                        {
                            if (docType == "WF")
                            {
                                wf.Attachment = files[0].FileBytes;
                            }

                            db.Entry(wf).State = System.Data.Entity.EntityState.Modified;
                            //db.SaveChanges();

                            try
                            {
                                db.SaveChanges();
                                //log the event
                                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Worflow " + wf.WFID.ToString() + "updated", "Workflows", (string)Session["CurrentUser"]);

                            }
                            catch (DbEntityValidationException er)
                            {
                                var msg = Utils.GetValidatorErrors(er);
                                Utils.LogError(msg);
                            }
                        }
                    }



                }
            }


            /*
            for (int i = 0; i < files.Length; i++)
            {
                if (files[i].IsValid && !string.IsNullOrWhiteSpace(files[i].FileName))
                {
                    string resultFilePath = "~/Content/" + files[i].FileName;
                    files[i].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));

                    string file = string.Format("{0} ({1}KB --- {2})", files[i].FileName, files[i].ContentLength / 1024, (int)Session["MemoID"]);
                    string url = ((IUrlResolutionService)sender).ResolveClientUrl(resultFilePath);

                    e.CallbackData += file + "|" + url + "|";

                    FileInfo fInfo = new FileInfo(files[i].FileName);

                    MemoAttachment ma = new MemoAttachment()
                    {
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        DocumentType = fInfo.Extension,
                        AttachedFile = files[i].FileName,
                        MemoID = (int)Session["MemoID"],
                        DocumentContents = files[i].FileBytes,
                        FileExtension = fInfo.Extension,
                        DocumentDescription = files[i].FileName
                    };

                    db.MemoAttachments.Add(ma);
                    db.SaveChanges();
                }
            }
            */


        }


        public void UploadControl_DocFilesUploadComplete(object sender, FilesUploadCompleteEventArgs e)
        {
            UploadedFile[] files = ((MVCxUploadControl)sender).UploadedFiles;

            if (files.Length > 0)
            {
                if (files[0].IsValid && !string.IsNullOrWhiteSpace(files[0].FileName))
                {
                    int candidateID = (int)Session["CandidateID"];
                    string docType = (string)Session["DocType"];
                    Candidate candidate = db.Candidates.Find(candidateID);
                    if (candidate != null)
                    {
                        switch (docType)
                        {
                            case "CV":
                                candidate.CV = files[0].FileBytes;
                                break;

                            case "Transcript":
                                
                                break;
                        }


                        db.Entry(candidate).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                    }
                }
            }


        }

        public ActionResult AttachmentUploadUpload()
        {
            UploadControlExtension.GetUploadedFiles("AttachmentUpload", AttachControllerAttachmentUploadSettings.UploadValidationSettings, AttachControllerAttachmentUploadSettings.FileUploadComplete);
            return null;
        }

        public ActionResult DocUploadUpload()
        {
            UploadControlExtension.GetUploadedFiles("DocUpload", AttachControllerDocUploadSettings.UploadValidationSettings, AttachControllerDocUploadSettings.FileUploadComplete);
            return null;
        }


    }

    public class AttachControllerAttachmentUploadSettings
    {
        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            MaxFileSize = 4194304
        };
        public static void FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.UploadedFile.IsValid)
            {
                // Save uploaded file to some location
            }
        }
    }

    public class AttachControllerDocUploadSettings
    {
        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".doc", ".docx", ".pdf", ".xls", ".xlsx" },
            MaxFileSize = 4194304
        };
        public static void FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.UploadedFile.IsValid)
            {
                // Save uploaded file to some location
            }
        }
    }
}
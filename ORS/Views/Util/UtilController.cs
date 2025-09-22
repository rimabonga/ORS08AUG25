using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web;
using DevExpress.Web.Mvc;
using System.IO;
using ORS.Models;

namespace ORS.Controllers
{
    public class UtilController : Controller
    {
        private static BORDBEntities db = new BORDBEntities();
        // GET: Util
        public ActionResult Index()
        {
            
            return View();
        }

        #region Uploads

        public ActionResult UploadDocument(string docType, int id )
        {
            //Uri urlref = HttpContext.Request.UrlReferrer;
            //string url = urlref.AbsolutePath;
            //if (docType == "Passport")
            //{
            //    return Redirect(urlref.ToString());
            //}
            
            //buuld the parameter object and pass to a session variable
            ViewBag.DestinationID = id;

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
                    break;
                case "Portrait":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "Portrait";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    break;
                case "NIDFront":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "NIDFront";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    break;
                case "NIDBack":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "NIDBack";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    break;
                case "BirthCertificate":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "BirthCertificate";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    break;
                case "Passport":
                    vm.AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "PassportImage";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    break;
                case "Qualification":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "QualfnCopy";
                    vm.DestinationTable = "Qualfns";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 4194304;
                    vm.DocumentName = docType;
                    break;

            }

            Session["UploadParameters"] = vm;

            return View(vm);
        }



        public ActionResult UploadControlUpload()
        {
            string[] errors;

            UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                UtilControllerAttachmentUploadSettings.UploadValidationSettings, out errors, (s, e) => { },
                UploadControl_FilesUploadComplete);

            /*
            if ((string)Session["DocumentType"] == "CV")
            {

                UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                UtilControllerAttachmentUploadSettings.DocUploadValidationSettings, out errors, (s, e) => { },
                UploadControl_FilesUploadComplete);
            }
            else
            {
                UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                UtilControllerAttachmentUploadSettings.ImageUploadValidationSettings, out errors, (s, e) => { },
                UploadControl_FilesUploadComplete);
            }
            */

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
                            db.SaveChanges();
                        }
                    }

                    if (vm.DestinationTable == "Qualfns")
                    {
                        int qID = vm.DestinationID;
                        Qualfn qualfn = db.Qualfns.Find(qID);
                        
                        if (qualfn != null)
                        {
                            qualfn.QualfnCopy = files[0].FileBytes;
                            db.Entry(qualfn).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
                        }
                    }
                    
                    
                }
            }
 


        }
        #endregion Uploads

    }

    public class UtilControllerAttachmentUploadSettings
    {

        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            
            AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            MaxFileSize = 4194304
        };

        /*
        public static DevExpress.Web.UploadControlValidationSettings ImageUploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            MaxFileSize = 4194304
        };

        public static DevExpress.Web.UploadControlValidationSettings DocUploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".pdf" },
            MaxFileSize = 4194304
        };
        */
        public static void FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.UploadedFile.IsValid)
            {
                // Save uploaded file to some location
            }
        }
    }
}
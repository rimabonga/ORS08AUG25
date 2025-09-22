using DevExpress.Web;
using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using System.Web.UI;
using System.IO;
using System.Data.Entity.Validation;


namespace ORS.Controllers
{

    public class MemoAttachController : Controller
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

        
     

        public ActionResult AttachFile(int id)
        {
            Session["MemoID"] = id;
            ViewBag.MemoID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";


            return View();
        }

        public ActionResult AttachFiles()
        {
            Session["MemoID"] = 0;
            ViewBag.MemoID = 0;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";


            return View();
        }

        public ActionResult DownloadAttachment(int id)
        {
            ViewBag.AttachmentID = id;
            ViewBag.MemoID = 0;
            //int memoID = 0;

            /*
            //find the attachment object
            MemoAttachment ma = db.MemoAttachments.FirstOrDefault(it => it.AttachmentID == id);
            if (ma != null)  //if the attach row is found
            {
                string userID = (string)Session["CurrentUser"];
                memoID = ma.MemoID; //corresponding memo ID
                Session["MemoID"] = ma.MemoID;
                byte[] dataCollection = ma.DocumentContents; //document as bytes
                string fileName = ma.AttachedFile;  //name of the document

                //get a temporary folder to write the file
                string tempFilename = EMUtils.GetMemoTempFilename(memoID, fileName);

                //check if the memo is confidential. if so then attachment must be decrypted first
                if (EMDataProvider.IsConfidentialMemo(memoID))
                {
                    dataCollection = DecryptData(dataCollection, memoID, userID);
                }

                //write the bytes to file
                int fileSize = EMUtils.WriteFileBytes(dataCollection, tempFilename);
                
                ViewBag.MemoID = memoID;

            }
            if (ViewBag.MemoID != 0)
            {
                return View();
            }
            else
            {
                return HttpNotFound();
            }
            */

            return null;
        }

        //Changes 15-Jan-2023. To handle opening an encrypted attached. Also verifying that a signature is authentic
        /// <summary>
        /// Opens the selected attachment
        /// </summary>
        /// <param name="id">the attachment id</param>
        /// <returns>view</returns>
        public ActionResult OpenAttachment(int id)
        {
            ViewBag.AttachmentID = id;
            ViewBag.MemoID = 0;
            //int memoID = 0;
            /*
            //find the attachment object
            MemoAttachment ma = db.MemoAttachments.FirstOrDefault(it => it.AttachmentID == id);
            if (ma != null)  //if the attach row is found
            {
                //string userID = (string)Session["CurrentUser"];
                //memoID = ma.MemoID; //corresponding memo ID



                //Session["MemoID"] = ma.MemoID;
                //byte[] dataCollection = ma.DocumentContents; //document as bytes
                //string fileName = ma.AttachedFile;  //name of the document
                bool verified = false;
                string message = "";

                //get a temporary folder to write the file
                string tempFilename = "~/Content/Folder/";


                
                //write the bytes to file
                //int fileSize = EMUtils.WriteFileBytes(dataCollection, tempFilename);



                //|| ma.FileExtension.ToUpper() == ".RTF" excluded
                if (ma.FileExtension.ToUpper() == ".DOCX" || ma.FileExtension.ToUpper() == ".DOC" )  //if this is Word file, then open using Word
                {
                    //open word document
                    Session["WordFile"] = dataCollection;
                    Session["WordFilename"] = tempFilename;
                    Session["ViewMessage"] = message;
                    Session["ProcessResult"] = verified;
                    return RedirectToAction("Index", "WordViewer", new {  });
                }                
                else if (ma.FileExtension.ToUpper() == ".PDF")  //if this is PDF file, then open using pdfViewer
                {
                    
                    //open PDF document                    

                    if (fileSize > 0) //perform the next operation if the WriteFileBytes succeeded and created a file
                    {
                       
                        Session["PdfFile"] = dataCollection;
                        Session["MemoID"] = memoID;
                        Session["MemoTempPDFFilename"] = tempFilename;
                        Session["ViewMessage"] = message;
                        Session["ProcessResult"] = verified;
                        return RedirectToAction("ViewDocumentInPDF", "PdfViewer");
                    }

                        
                }                
                else
                {
                    //call the download controller
                    return RedirectToAction("DownloadAttachment", new { id });
                }

                ViewBag.MemoID = memoID;
                
            }
            if (ViewBag.MemoID != 0)
            {
                return View();
            }
            else
            {
                return HttpNotFound();
            }
            
            */
            return null;
        }

        [ValidateInput(false)]
        public ActionResult FileManagerPartial()
        {
            
            MemoAttachControllerFileManagerSettings maFileManagerSettings = new MemoAttachControllerFileManagerSettings
            {
                Model = "~/Content/Uploads/"
            };
            return PartialView("_FileManagerPartial", maFileManagerSettings.Model);
        }

        public FileStreamResult FileManagerPartialDownload()
        {
            
            MemoAttachControllerFileManagerSettings maFileManagerSettings = new MemoAttachControllerFileManagerSettings
            {
                Model = "~/Content/Uploads/"
            };
            return FileManagerExtension.DownloadFiles(maFileManagerSettings.DownloadSettings, maFileManagerSettings.Model);
        }

        public ActionResult UploadControlUpload()
        {
            UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                MemoAttachControllerAttachmentUploadSettings.UploadValidationSettings, out string[] errors, (s, e) => { },
                UploadControl_FilesUploadComplete);

            return null;
        }

        public void UploadControl_FilesUploadComplete(object sender, FilesUploadCompleteEventArgs e)
        {
            UploadedFile[] files = ((MVCxUploadControl)sender).UploadedFiles;

            for (int i = 0; i < files.Length; i++)
            {
                if (files[i].IsValid && !string.IsNullOrWhiteSpace(files[i].FileName))
                {
                    string saveFoler = "~/Content/Uploads/Docs/";
                    //string resultFilePath = "~/Content/" + files[i].FileName;
                    //files[i].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    string resultFilePath = saveFoler + files[i].FileName;
                    files[i].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    string file = string.Format("{0} ({1}KB --- {2})", files[i].FileName, files[i].ContentLength / 1024, "CurrentUser");
                    string url = ((IUrlResolutionService)sender).ResolveClientUrl(resultFilePath);

                    e.CallbackData += file + "|" + url + "|";

                    FileInfo fInfo = new FileInfo(files[i].FileName);

                }
            }
            
        }


        

        public ActionResult AttachmentUploadUpload()
        {
            UploadControlExtension.GetUploadedFiles("AttachmentUpload", MemoAttachControllerAttachmentUploadSettings.UploadValidationSettings, MemoAttachControllerAttachmentUploadSettings.FileUploadComplete);
            return null;
        }
    }

    public class MemoAttachControllerFileManagerSettings
    {
        private string model = @"~\";


        //public const string RootFolder = @"~\";

        //public static string Model { get { return RootFolder; } }
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        public DevExpress.Web.Mvc.FileManagerSettings DownloadSettings
        {
            get
            {
                var settings = new DevExpress.Web.Mvc.FileManagerSettings { Name = "FileManager" };
                settings.SettingsEditing.AllowDownload = true;
                return settings;
            }
        }
    }
    public class MemoAttachControllerAttachmentUploadSettings
    {
        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png", ".bmp", ".pdf" },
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web.Mvc;
using ORS.Models;
using DevExpress.Pdf;
using System.IO;
using ORS.Attributes;

namespace ORS.Controllers {
    
    public class PdfViewerController : Controller {
        public const string SESSION_KEY = "PdfFile";

        public ActionResult PreviewByFileName(string pdfFileName) {
            Session[SESSION_KEY] = System.IO.File.ReadAllBytes(Server.MapPath(pdfFileName));
            return PartialView("_PdfViewerPartial");
        }

        public ActionResult Preview() {
            return PartialView("_PdfViewerPartial");
        }

        public ActionResult ViewDocumentInPDF()
        {

            
            if ((string)Session["ViewMessage"] != null)
            {
                ViewBag.ProcessResult = (bool)Session["ProcessResult"];
                ViewBag.ViewMessage = (string)Session["ViewMessage"];
            }
            else
            {
                ViewBag.ViewMessage = null;
            }

            
            return View();
        }



        public ActionResult PdfViewPartial()
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            List<PdfPageModel> model = new List<PdfPageModel>();
            PdfDocumentProcessor documentProcessor = new PdfDocumentProcessor();

            MemoryStream stream = new MemoryStream((byte[])Session["PdfFile"]);
            try
            {
                documentProcessor.LoadDocument(stream);
            }
            catch(Exception e)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = e.Message;
                return PartialView("_PdfViewPartial", model);
            }
            

            
            for (int pageNumber = 1; pageNumber <= documentProcessor.Document.Pages.Count; pageNumber++)
            {
                model.Add(new PdfPageModel(documentProcessor)
                {
                    PageNumber = pageNumber
                });
            }


            return PartialView("_PdfViewPartial", model);
        }


       

        public ActionResult DownloadAttachment(int id)
        {
            #region DownloadAttachment
            ViewBag.MemoID = 0;
            //try redirecting to MemoAttach
            if (id != 0)
                return RedirectToAction("DownloadAttachment", "MemoAttach", new { id });

            if (ViewBag.MemoID != 0)
            {
                return View();
            }
            else
            {
                return HttpNotFound();
            }

            #endregion DownloadAttachment
        }

        public ActionResult DocumentViewPartial() {
            PdfDocumentProcessor documentProcessor = new PdfDocumentProcessor();

            MemoryStream stream = new MemoryStream((byte[])Session["PdfFile"]);
            documentProcessor.LoadDocument(stream);

            List<PdfPageModel> model = new List<PdfPageModel>();
            for (int pageNumber = 1; pageNumber <= documentProcessor.Document.Pages.Count; pageNumber++)
            {
                model.Add(new PdfPageModel(documentProcessor)
                {
                    PageNumber = pageNumber
                });
            }
            return PartialView("_DocumentViewPartial", model);
        }
    }
}

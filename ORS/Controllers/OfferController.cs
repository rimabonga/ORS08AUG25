using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using ORS.Attributes;

namespace ORS.Controllers
{
    public class OfferController : Controller
    {
        private BORDBEntities db = new BORDBEntities();


        #region Vetting

        [CustomAuthorize("Offer_MedicalCheckOffers")]
        public ActionResult MedicalCheckOffers()
        {
            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvMedicalCheckOffersPartial()
        {
            string userName = (string)Session["CurrentUser"];


            var offer = (from m in db.Offers
                     from n in db.Appns
                     where m.AppnID == n.AppnID && m.MedicalAdmin == userName
                     select m).FirstOrDefault();

            var model = from m in db.Offers
                        from n in db.Appns
                        from v in db.Vacs
                        where m.OfferID == offer.OfferID && m.AppnID == n.AppnID && n.VacID == v.VacID && !m.MedicalVetted
                        select new
                        {
                            m.OfferID,
                            Applicant = n.FirstName + " " + n.MiddleName.Trim() + " " + n.Surname,
                            v.Description,
                            v.VacRef,
                            m.Grade,
                            m.Salary,
                            m.SalaryScale,
                            m.Department,
                            m.DutyStation,
                            m.ReportingTo,
                            m.Status,
                            m.EmploymentTerms,
                            m.OfferNotificationDate,
                            m.OfferResponse,
                            m.OfferResponseDate,
                            m.OfferSendDate,
                            m.Job,
                            m.Position
                        };

            return PartialView("_gvMedicalCheckOffersPartial", model.ToList());
        }
        /// <summary>
        /// send the candidate for medical checkups
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>
        [CustomAuthorize("Offer_SendMedicalCheck")]
        public ActionResult SendMedicalCheck(int id)
        {
            var model = (from m in db.Offers
                        from n in db.Appns
                        where m.AppnID == n.AppnID && m.Status == "Approved" && m.OfferResponse == "Accept"
                        select new { 
                        m.Position,
                        m.Job,
                        m.OfferID,
                        n.FirstName,
                        n.MiddleName,
                        n.Surname,
                        n.CandidateID

                        }
                        
                        
                        ).FirstOrDefault();

            if (model == null)
            {
                return HttpNotFound();
            }


            MedicalVetVM vm = new MedicalVetVM
            {
                OfferID = model.OfferID,
                CandidateID = model.CandidateID,
                CandidateName = (model.FirstName + " " + model.MiddleName).Trim() + model.Surname,
                Job = model.Job,
                Position = model.Position

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendMedicalCheck(MedicalVetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.MedicalAdmin == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The medical admin is required!";
                    return View(vm);
                }

                Offer offer = db.Offers.Find(vm.OfferID);
                offer.MedicalAdmin = vm.MedicalAdmin;
                offer.LastUpdateDate = DateTime.Now;
                offer.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(offer).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The medical admin is required! " + e.Message;
                    return View(vm);
                }

                Notification notfn = new Notification
                {
                    Username = vm.MedicalAdmin,
                    MessageType = "Offer",
                    Message = "Candidate " + vm.CandidateName + " has been offered a job. This is to request you to do the required medical checks",
                    Subject = "Medical check up",
                    CreateDate = DateTime.Now,
                    NotificationDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Active"
                };

                db.Notifications.Add(notfn);
                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The notification was not sent! " + e.Message;
                    return View(vm);
                }

                return RedirectToAction("Index");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            return View(vm);
        }


        [CustomAuthorize("Offer_SecurityVettingOffers")]
        public ActionResult SecurityVettingOffers()
        {
            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvSecurityVettingOffersPartial()
        {
            string userName = (string)Session["CurrentUser"];
            var offer = (from m in db.Offers
                     from n in db.Appns
                     where m.AppnID == n.AppnID && m.SecurityAdmin == userName
                     select m).FirstOrDefault();

            var model = from m in db.Offers
                        from n in db.Appns
                        from v in db.Vacs
                        where m.OfferID == offer.OfferID && m.AppnID == n.AppnID && n.VacID == v.VacID && !m.SecurityVetted
                        select new
                        {
                            m.OfferID,
                            Applicant = n.FirstName + " " + n.MiddleName.Trim() + " " + n.Surname,
                            v.Description,
                            v.VacRef,
                            m.Grade,
                            m.Salary,
                            m.SalaryScale,
                            m.Department,
                            m.DutyStation,
                            m.ReportingTo,
                            m.Status,
                            m.EmploymentTerms,
                            m.OfferNotificationDate,
                            m.OfferResponse,
                            m.OfferResponseDate,
                            m.OfferSendDate,
                            m.Job,
                            m.Position
                        };
            return PartialView("_gvSecurityVettingOffersPartial", model.ToList());
        }

        /// <summary>
        /// send the candidate for medical checkups
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>
        [CustomAuthorize("Offer_SendSecurityVet")]
        public ActionResult SendSecurityVet(int id)
        {
            var model = (from m in db.Offers
                         from n in db.Appns
                         where m.AppnID == n.AppnID && m.Status == "Approved" && m.OfferResponse == "Accept"
                         select new
                         {
                             m.Position,
                             m.Job,
                             m.OfferID,
                             n.FirstName,
                             n.MiddleName,
                             n.Surname,
                             n.CandidateID

                         }


                        ).FirstOrDefault();

            if (model == null)
            {
                return HttpNotFound();
            }


            SecurityVetVM vm = new SecurityVetVM
            {
                OfferID = model.OfferID,
                CandidateID = model.CandidateID,
                CandidateName = (model.FirstName + " " + model.MiddleName).Trim() + model.Surname,
                Job = model.Job,
                Position = model.Position

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendSecurityVet(SecurityVetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.SecurityAdmin == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The security admin is required!";
                    return View(vm);
                }

                Offer offer = db.Offers.Find(vm.OfferID);
                offer.SecurityAdmin = vm.SecurityAdmin;
                offer.LastUpdateDate = DateTime.Now;
                offer.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(offer).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The security admin is required! " + e.Message;
                    return View(vm);
                }

                Notification notfn = new Notification
                {
                    Username = vm.SecurityAdmin,
                    MessageType = "Offer",
                    Message = "Candidate " + vm.CandidateName + " has been offered a job. This is to request you to do the required security vetting",
                    Subject = "Security vetting",
                    CreateDate = DateTime.Now,
                    NotificationDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Active"
                };

                db.Notifications.Add(notfn);
                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The notification was not sent! " + e.Message;
                    return View(vm);
                }

                return RedirectToAction("Index");



            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            return View(vm);
        }


        /// <summary>
        /// Used to do security assessment
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>
        [CustomAuthorize("Offer_SecurityVet")]
        public ActionResult SecurityVet(int id)
        {
            string userName = (string)Session["CurrentUser"];
            Offer offer = db.Offers.FirstOrDefault(it => it.OfferID == id && !it.SecurityVetted && it.SecurityAdmin == userName);
            if (offer == null)
            {
                return HttpNotFound();
            }

            SecurityVetVM vm = new SecurityVetVM
            {
                OfferID = offer.OfferID,
                SecurityAdmin = offer.SecurityAdmin,
                SecurityVetted = offer.SecurityVetted,
                SecurityVetReport = offer.SecurityVetReport,
                SecurityVettedBy = offer.SecurityVettedBy,
                SecurityVetDate = offer.SecurityVetDate,
                SecurityComments = offer.SecurityComments,
                SecurityStatus = offer.SecurityStatus
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SecurityVet(SecurityVetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            string userName = (string)Session["CurrentUser"];
            if (ModelState.IsValid)
            {

                Offer offer = db.Offers.FirstOrDefault(it => it.OfferID == vm.OfferID && !it.SecurityVetted && it.SecurityAdmin == userName);
                if (offer == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Offer was not found!";
                    return View(vm);
                }

                offer.SecurityAdmin = vm.SecurityAdmin;
                offer.SecurityVetDate = vm.SecurityVetDate;
                offer.SecurityVetted = (bool)vm.SecurityVetted;
                offer.SecurityVettedBy = vm.SecurityVettedBy;
                offer.SecurityStatus = vm.SecurityStatus;
                offer.SecurityComments = vm.SecurityComments;

                db.Entry(offer).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! " + e.Message;
                }
                
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, offer.OfferID.ToString() + " vetted", "Candidate Security Vetting", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation erros";

            }

            return View(vm);

        }

        /// <summary>
        /// Used to record medical assessment
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>
        [CustomAuthorize("Offer_MedicalCheck")]
        public ActionResult MedicalCheck(int id)
        {
            string userName = (string)Session["CurrentUser"];
            Offer offer = db.Offers.FirstOrDefault(it => it.OfferID == id && !it.MedicalVetted && it.MedicalAdmin == userName);
            if (offer == null)
            {
                return HttpNotFound();
            }

            MedicalVetVM vm = new MedicalVetVM
            {
                OfferID = offer.OfferID,
                MedicalAdmin = offer.MedicalAdmin,
                MedicalVetted = offer.MedicalVetted,
                MedicalVettedBy = offer.MedicalVettedBy,
                MedicalVetDate = offer.MedicalVetDate,
                MedicalComments = offer.MedicalComments,
                MedicalStatus = offer.MedicalStatus
                

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult MedicalCheck(MedicalVetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            string userName = (string)Session["CurrentUser"];
            if (ModelState.IsValid)
            {

                Offer offer = db.Offers.FirstOrDefault(it => it.OfferID == vm.OfferID && !it.MedicalVetted && it.MedicalAdmin == userName);
                if (offer == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Offer was not found!";
                    return View(vm);
                }

                offer.MedicalAdmin = vm.MedicalAdmin;
                offer.MedicalVetDate = vm.MedicalVetDate;
                offer.MedicalVetted = (bool)vm.MedicalVetted;
                offer.MedicalVettedBy = vm.MedicalVettedBy;
                offer.MedicalStatus = vm.MedicalStatus;
                offer.MedicalComments = vm.MedicalComments;


                db.Entry(offer).State = EntityState.Modified;
                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! " + e.Message;
                    return View(vm);
                }
                
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, offer.OfferID.ToString() + " vetted", "Candidate Medical Vetting", (string)Session["CurrentUser"]);

                return RedirectToAction("MedicalCheckOffers");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation erros";

            }

            return View(vm);

        }


        [CustomAuthorize("Offer_MedicalReport")]
        public ActionResult MedicalReport(int id)
        {
            Offer offer = db.Offers.FirstOrDefault(it => it.OfferID == id && !it.MedicalVetted);
            if (offer == null)
            {
                return HttpNotFound();
            }

            if (offer.MedicalVetReport == null)
            {
                //return RedirectToAction("AttachImage", "Attach", new { id, imageType = "NIDBack" });
                return RedirectToAction("UploadDocument", "Util", new { docType = "Medical Report", id });
            }

            Session["PdfFile"] = offer.MedicalVetReport;
            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(offer);
        }


        [CustomAuthorize("Offer_SecurityReport")]
        public ActionResult SecurityReport(int id)
        {
            Offer offer = db.Offers.FirstOrDefault(it => it.OfferID == id && !it.SecurityVetted);
            if (offer == null)
            {
                return HttpNotFound();
            }

            if (offer.SecurityVetReport == null)
            {
                //return RedirectToAction("AttachImage", "Attach", new { id, imageType = "NIDBack" });
                return RedirectToAction("UploadDocument", "Util", new { docType = "Security Report", id });
            }

            Session["PdfFile"] = offer.SecurityVetReport;
            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(offer);
        }



        #endregion Vetting


        #region Hiring

        [CustomAuthorize("Offer_Hire")]
        public ActionResult Hire(int id)
        {
            Offer offer = db.Offers.Find(id);

            if (offer == null)
            {
                string msg = "The offer was not found!";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Hiring Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }

            if (!offer.Approved)
            {
                string msg = "This offer has not been approved! You cannot hire the applicant";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Hiring Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }

            if (offer.OfferResponse != "Accept")
            {
                string msg = "The offer has not been accepted! You cannot hire the applicant";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Hiring Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }


            if (!offer.MedicalVetted)
            {
                string msg = "The applicant has not passed the required medical checks! You cannot hire the applicant";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Hiring Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }

            if (!offer.SecurityVetted)
            {
                string msg = "The applicant has not passed the required security vetting! You cannot hire the applicant";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Hiring Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }

            offer.Status = "Hired";
            db.Entry(offer).State = EntityState.Modified;
            try
            {
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                string msg = "The changes could not be saved! " + e.Message;
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Hiring Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }

        }

        #endregion Hiring

        #region Offers
        [CustomAuthorize("Offer_OfferLetter")]
        public ActionResult OfferLetter(int id)
        {
            Offer offer = db.Offers.Find(id);
            if (offer == null)
            {
                return HttpNotFound();
            }

            if (offer.OfferLetter == null)
            {
                //return RedirectToAction("AttachImage", "Attach", new { id, imageType = "NIDBack" });
                return RedirectToAction("UploadDocument", "Util", new { docType = "Offer Letter", id });
            }

            Session["PdfFile"] = offer.OfferLetter;
            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(offer);
        }

        [CustomAuthorize("Offer_MyOfferLetter")]
        public ActionResult MyOfferLetter(int id)
        {


            string userName = (string)Session["CurrentUser"];
            var offer = (from m in db.Offers
                         from n in db.Appns
                         where m.OfferID == id && m.AppnID == n.AppnID && n.UserName == userName && m.Status == "Approved"
                         && m.OfferNotificationDate < DateTime.Now
                         select m).FirstOrDefault();

            if (offer == null)
            {
                return HttpNotFound();
            }

            if (offer.OfferLetter == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "The attachment was not found! Contact the recruiter";
                return View();
            }

            Session["PdfFile"] = offer.OfferLetter;
            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View();
        }

        /// <summary>
        /// For an applicant to respond to an offer. Responses: Accepted, Rejected
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Offer_Respond")]
        public ActionResult Respond(int id)
        {

            string userName = (string)Session["CurrentUser"];
            var offer = (from m in db.Offers
                         from n in db.Appns
                         where m.OfferID == id && m.AppnID == n.AppnID && n.UserName == userName && m.Status == "Approved"
                         && m.OfferNotificationDate < DateTime.Now
                         select m).FirstOrDefault();


            if (offer == null)
            {
                return HttpNotFound();
            }
            DateTime a = (DateTime)offer.OfferSendDate;

            OfferVM vm = new OfferVM
            {
                OfferID = id,
                OfferResponse = offer.OfferResponse,
                OfferSendDate = offer.OfferSendDate,
                ResponseDeadline = a.ToString("dd-MMM-yyyy"),
                PromisedReportingDate = offer.PromisedReportingDate
                

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Respond(OfferVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                DateTime a = (DateTime)vm.OfferSendDate;
                vm.ResponseDeadline = a.ToString("dd-MMM-yyyy");

                if (vm.OfferSendDate < DateTime.Now)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The response deadline is passed. You cannot submit a response after the deadline!";
                    return View(vm);
                }

                if (vm.OfferResponse == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Your response is required!";
                    return View(vm);
                }

                if (vm.OfferResponse == "Accept")
                {
                    if (vm.PromisedReportingDate == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Your expected reporting date is required!";
                        return View(vm);
                    }
                }

                Offer offer = db.Offers.Find(vm.OfferID);

                if (offer != null)
                {
                    
                    offer.OfferResponse = vm.OfferResponse;
                    offer.OfferResponseDate = DateTime.Now;
                    offer.PromisedReportingDate = vm.PromisedReportingDate;
                    offer.LastUpdateDate = DateTime.Now;
                    offer.LastUpdatedBy = (string)Session["CurrentUser"];

                    db.Entry(offer).State = EntityState.Modified;
                    try
                    {
                        db.SaveChanges();
                        return RedirectToAction("MyOffer");
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The changes could not be saved! " + e.Message;
                        return View(vm);
                    }
                    
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! Your offer could not be found! Check your connectivity and try again";
                    
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
                
            }

            return View(vm);
        }

        [CustomAuthorize("Offer_MyResponseLetter")]
        public ActionResult MyResponseLetter(int id)
        {
            string userName = (string)Session["CurrentUser"];
            var offer = (from m in db.Offers
                        from n in db.Appns
                        where m.OfferID == id &&  m.AppnID == n.AppnID && n.UserName == userName && m.Status == "Approved"
                        && m.OfferNotificationDate < DateTime.Now
                        select m).FirstOrDefault();


            if (offer == null)
            {
                return HttpNotFound();
            }

            if (offer.ResponseLetter == null)
            {
                if (offer.OfferSendDate < DateTime.Now)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The response deadline is passed!";
                    return View(offer);
                }
                //return RedirectToAction("AttachImage", "Attach", new { id, imageType = "NIDBack" });
                return RedirectToAction("UploadDocument", "Util", new { docType = "Response Letter", id });
            }

            Session["PdfFile"] = offer.ResponseLetter;
            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(offer);
        }

        public ActionResult ResponseLetter(int id)
        {
            string userName = (string)Session["CurrentUser"];
            var offer = (from m in db.Offers
                         where m.OfferID == id && m.Status == "Approved"
                         && m.OfferNotificationDate < DateTime.Now
                         select m).FirstOrDefault();


            if (offer == null)
            {
                return HttpNotFound();
            }

            if (offer.ResponseLetter == null)
            {

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No response letter ws found!";
                    return View(offer);
                
            }

            Session["PdfFile"] = offer.ResponseLetter;
            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(offer);
        }

        [CustomAuthorize("Offer_SendNotification")]
        public ActionResult SendNotification(int id)
        {

            var offer = (from m in db.Offers
                         from n in db.Appns
                         where m.OfferID == id && m.AppnID == n.AppnID && m.Status == "Approved"
                         && m.OfferNotificationDate == null
                         select new
                         {
                             m.OfferID,
                             n.UserName,
                             n.Email,
                             m.VacID
                             
                         }).FirstOrDefault();
            if (offer == null)
            {
                string msg = "The notification was already sent or there is no offer!";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Offer Notification Error", "The operation is aborted", true, "Offers", "Index", "Offer", new { });
                return RedirectToAction("ShowError", "Error", new { });
            }

            NotificationVM vm = new NotificationVM
            {
                Username = offer.UserName,
                MessageType = "Notice",
                OfferID = offer.OfferID,
                VacID = offer.VacID
                
            };

            ViewBag.OfferID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendNotification(NotificationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                Notification n = new Notification
                {
                    Message = vm.Message,
                    MessageType = vm.MessageType,
                    NotificationDate = DateTime.Now,
                    ReadStatus = false,
                    Subject = vm.Subject,
                    Username = vm.Username,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Active"
                    
                };
                db.Notifications.Add(n);
                try
                {
                    db.SaveChanges();

                    //update the Offer

                    Offer offer = db.Offers.Find(vm.OfferID);
                    if (offer != null)
                    {
                        offer.OfferNotificationDate = n.NotificationDate;
                        offer.LastUpdateDate = DateTime.Now;
                        offer.LastUpdatedBy = (string)Session["CurrentUser"];
                        db.Entry(offer).State = EntityState.Modified;
                        db.SaveChanges();

                    };

                    return RedirectToAction("Edit", new { id = vm.OfferID });

                }
                catch (Exception e)
                {

                    db.Notifications.Remove(n);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! " + e.Message;
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            return View(vm);
        }

        [CustomAuthorize("Offer_MyOffer")]
        public ActionResult MyOffer(int? id)
        {
            string userName = (string)Session["CurrentUser"];
            ViewBag.OfferID = id;
            if (id == null)
            {
                var model = from m in db.Offers
                            from n in db.Appns
                            where m.AppnID == n.AppnID && n.UserName == userName
                            select m;

                return View(model.ToList());
            }
            else
            {
                var model = from m in db.Offers
                            from n in db.Appns
                            where m.OfferID == (int)id && m.AppnID == n.AppnID && n.UserName == userName
                            select m;
                SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

                return View(model.ToList());
            }
            
        }

        [ValidateInput(false)]
        public ActionResult gvMyOfferPartial(int? id)
        {

            string userName = (string)Session["CurrentUser"];
            var offer = (from m in db.Offers
                        where m.OfferID == 0
                        select m).FirstOrDefault();

            if (id == null)
            {
                offer = (from m in db.Offers
                         from n in db.Appns
                         where m.AppnID == n.AppnID && n.UserName == userName
                         select m).FirstOrDefault();
            }
            else
            {
                offer = (from m in db.Offers
                         from n in db.Appns
                         where m.OfferID == (int)id && m.AppnID == n.AppnID && n.UserName == userName
                         select m).FirstOrDefault();
            }
            
            if (offer != null)
            {
                var model = from m in db.Offers
                            from n in db.Appns
                            from v in db.Vacs
                            where m.OfferID == offer.OfferID && m.AppnID == n.AppnID && n.VacID == v.VacID
                            select new
                            {
                                m.OfferID,
                                Applicant = n.FirstName + " " + n.MiddleName.Trim() + " " + n.Surname,
                                v.Description,
                                v.VacRef,
                                m.Grade,
                                m.Salary,
                                m.SalaryScale,
                                m.Department,
                                m.DutyStation,
                                m.ReportingTo,
                                m.Status,
                                m.EmploymentTerms,
                                m.OfferNotificationDate,
                                m.OfferResponse,
                                m.OfferResponseDate,
                                m.OfferSendDate,
                                m.Job,
                                m.Position
                            };
                return PartialView("_gvMyOfferPartial", model.ToList());
            }
            else
            {
                var model = from m in db.Offers
                            from n in db.Appns
                            from v in db.Vacs
                            where m.OfferID == 0 && m.AppnID == n.AppnID && n.VacID == v.VacID
                            select new
                            {
                                m.OfferID,
                                Applicant = n.FirstName + " " + n.MiddleName.Trim() + " " + n.Surname,
                                v.Description,
                                v.VacRef,
                                m.Grade,
                                m.Salary,
                                m.SalaryScale,
                                m.Department,
                                m.DutyStation,
                                m.ReportingTo,
                                m.Status,
                                m.EmploymentTerms,
                                m.OfferNotificationDate,
                                m.OfferResponse,
                                m.OfferResponseDate,
                                m.OfferSendDate,
                                m.Job,
                                m.Position
                            };
                return PartialView("_gvMyOfferPartial", model.ToList());
            }


            
        }

        // GET: Offer

        [CustomAuthorize("Offer_Index")]
        public ActionResult Index()
        {
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Offer_Index", (string)Session["CurrentUser"]);


            var offers = db.Offers.Include(o => o.Appn).Include(o => o.Vac);
            return View(offers.ToList());
        }

        // GET: Offer/Details/5
        [CustomAuthorize("Offer_Details")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Offer offer = db.Offers.Find(id);
            if (offer == null)
            {
                return HttpNotFound();
            }



            var model = (from m in db.Interviews
                         from v in db.Vacs
                         where m.InterviewID == offer.LastInterviewID && m.VacID == v.VacID
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();

            OfferVM vm = new OfferVM
            {
                PlanID = model.PlanID,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,
                OfferID = offer.OfferID,
                AppnID = offer.AppnID,
                VacID = offer.VacID,
                Salary = offer.Salary,
                SalaryScale = offer.SalaryScale,
                DailyWorkHours = offer.DailyWorkHours,
                DutyStation = offer.DutyStation,
                Grade = offer.Grade,

                NormalStartTime = offer.NormalStartTime,
                OtherConditionsOfService = offer.OtherConditionsOfService,
                ReportingTo = offer.ReportingTo,
                SupervisedRoles = offer.SupervisedRoles,
                EmploymentTerms = offer.EmploymentTerms,
                Position = offer.Position,
                Job = offer.Job,
                Department = offer.Department,
                LastInterviewID = (int)offer.LastInterviewID,
                Approved = offer.Approved,
                Status = offer.Status
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        public ActionResult ResponseDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Offer offer = db.Offers.Find(id);
            if (offer == null)
            {
                return HttpNotFound();
            }



            var model = (from m in db.Interviews
                         from v in db.Vacs
                         where m.InterviewID == offer.LastInterviewID && m.VacID == v.VacID
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();

            OfferVM vm = new OfferVM
            {
                PlanID = model.PlanID,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,
                OfferID = offer.OfferID,
                AppnID = offer.AppnID,
                VacID = offer.VacID,
                Salary = offer.Salary,
                SalaryScale = offer.SalaryScale,
                DailyWorkHours = offer.DailyWorkHours,
                DutyStation = offer.DutyStation,
                Grade = offer.Grade,

                NormalStartTime = offer.NormalStartTime,
                OtherConditionsOfService = offer.OtherConditionsOfService,
                ReportingTo = offer.ReportingTo,
                SupervisedRoles = offer.SupervisedRoles,
                EmploymentTerms = offer.EmploymentTerms,
                Position = offer.Position,
                Job = offer.Job,
                Department = offer.Department,
                LastInterviewID = (int)offer.LastInterviewID,
                Approved = offer.Approved,
                Status = offer.Status,
                OfferNotificationDate = offer.OfferNotificationDate,
                OfferResponse = offer.OfferResponse,
                OfferResponseDate = offer.OfferResponseDate,
                OfferSendDate = offer.OfferSendDate,
                PromisedReportingDate = offer.PromisedReportingDate
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [CustomAuthorize("Offer_MyOfferDetails")]
        public ActionResult MyOfferDetails(int? id)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string userName = (string)Session["CurrentUser"];

            Offer offer = db.Offers.Find(id);
            if (offer == null)
            {
                return HttpNotFound();
            }

            var model = (from m in db.Interviews
                         from v in db.Vacs
                         from p in db.Appns
                         where m.InterviewID == offer.LastInterviewID && p.AppnID == offer.AppnID && m.VacID == v.VacID && v.VacID == p.VacID &&
                         p.UserName == userName
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();

            OfferVM vm = new OfferVM
            {
                PlanID = model.PlanID,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,
                OfferID = offer.OfferID,
                AppnID = offer.AppnID,
                VacID = offer.VacID,
                Salary = offer.Salary,
                SalaryScale = offer.SalaryScale,
                DailyWorkHours = offer.DailyWorkHours,
                DutyStation = offer.DutyStation,
                Grade = offer.Grade,

                NormalStartTime = offer.NormalStartTime,
                OtherConditionsOfService = offer.OtherConditionsOfService,
                ReportingTo = offer.ReportingTo,
                SupervisedRoles = offer.SupervisedRoles,
                EmploymentTerms = offer.EmploymentTerms,
                Position = offer.Position,
                Job = offer.Job,
                Department = offer.Department,
                LastInterviewID = (int)offer.LastInterviewID,
                Approved = offer.Approved,
                Status = offer.Status
            };
            
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }
        /// <summary>
        /// Submit an offer for approval
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>

        [CustomAuthorize("Offer_SubmitOffer")]
        public ActionResult SubmitOffer(int id)
        {
            Offer offer = db.Offers.Find(id);
            if (offer == null)
            {
                return HttpNotFound();
            }
            List<int> appnList = new List<int>();
            appnList.Add(offer.AppnID);
            Session["VacID"] = offer.VacID;
            Session["InterviewID"] = offer.LastInterviewID;
            Session["WorkflowList"] = appnList;
            return RedirectToAction("BulkCreateWF", "Util", new { wfType = "Applications", wfProcess = "Offer Approval" });

        }
        // GET: Offer/Create

        /// <summary>
        /// Creates an offer to successful candidates in a plan.  The controller selects the last interview task in the plan and then gets the candidates 
        /// scheduled for that interview.  if the assessment type is pass or fail, then only passed candidates will be listed.
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("Offer_Create")]
        public ActionResult Create(int? id)
        {
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Offer_Create", (string)Session["CurrentUser"]);

            //if (id == null)
            //{
            //    return RedirectToAction("SelectVacancy", "Vac", new { id = "CreateOffer" });
            //}

            if (id == null)
            {
                return RedirectToAction("SelectPlan", "Interview", new { id = "Offer" });
            }

            var model = (from m in db.Interviews
                         from v in db.Vacs
                         where m.InterviewID == id && m.VacID == v.VacID
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();
            if (model == null)
            {

                //return an error                
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject("Vacancy not found! See System Administrator for help");
                return RedirectToAction("ShowError", "Error", new { });
            }

            OfferVM vm = new OfferVM
            {
                VacID = (int)model.VacID,
                LastInterviewID = model.InterviewID,
                PlanID = model.PlanID,
                DutyStation = model.DutyStation,
                Grade = model.Grade,
                SalaryScale =  model.SalaryScale,
                ReportingTo = model.ReportingTo,
                SupervisedRoles = model.SupervisedRoles,
                EmploymentTerms = model.EmploymentTerms,
                Position = model.Description,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,
                Salary = 3430000
                
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        // POST: Offer/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OfferVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                
                
                Offer offer = new Offer
                {
                    AppnID = (int)vm.AppnID,
                    VacID = vm.VacID,
                    Salary = vm.Salary,
                    SalaryScale = vm.SalaryScale,
                    DailyWorkHours = vm.DailyWorkHours,
                    DutyStation = vm.DutyStation,
                    Grade = vm.Grade,
                    CreatedBy = (string)Session["CurrentUser"],
                    CreateDate = DateTime.Now,
                    ReportingTo = vm.ReportingTo,
                    SupervisedRoles = vm.SupervisedRoles,
                    EmploymentTerms = vm.EmploymentTerms,
                    Position = vm.Position,
                    Job = vm.Job,
                    Department = vm.Department,
                    NormalStartTime = vm.NormalStartTime,
                    OtherConditionsOfService = vm.OtherConditionsOfService,
                    LastInterviewID = vm.LastInterviewID,
                    Status = "New",
                    Approved = false,
                    OfferSendDate = ORSDataProvider.NormalizeDateEnd( (DateTime)vm.OfferSendDate)


                };

                db.Offers.Add(offer);
                try
                {
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The record could not be saved! Error " + e.Message;
                    //return View(vm);
                }
                
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            var model = (from m in db.Interviews
                         from v in db.Vacs
                         where m.InterviewID == vm.LastInterviewID && m.VacID == v.VacID
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();

            OfferVM vm1 = new OfferVM
            {
                VacID = (int)model.VacID,
                LastInterviewID = model.InterviewID,
                PlanID = model.PlanID,
                SalaryScale = model.SalaryScale,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,                 
                DutyStation = vm.DutyStation,
                Grade = vm.Grade,
                ReportingTo = vm.ReportingTo,
                SupervisedRoles = vm.SupervisedRoles,
                EmploymentTerms = vm.EmploymentTerms,
                Position = vm.Description,
                Salary = vm.Salary,
                AppnID = vm.AppnID,
                Job = vm.Job,
                DailyWorkHours = vm.DailyWorkHours,
                Department = vm.Department,
                NormalStartTime = vm.NormalStartTime,
                OtherConditionsOfService = vm.OtherConditionsOfService,
                OfferSendDate = vm.OfferSendDate

            };

            return View(vm1);
        }

        /// <summary>
        /// Is called to create offers in bulf after approval of aggregate scores.
        /// Required is the list of applicants for a specified vacancy
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>

        [CustomAuthorize("Offer_BulkCreate")]
        public ActionResult BulkCreate(int id)
        {
            if (id == 0)
            {
                return HttpNotFound();
            }

            Interview interview = db.Interviews.Find(id);
            if (interview == null)
            {
                return HttpNotFound();
            }

            OfferVM vm = new OfferVM
            {
                VacID = (int)interview.VacID,
                LastInterviewID = id,
                PlanID = interview.PlanID
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkCreate(OfferVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The vacancy is required";
                    return View(vm);
                }

                List<int> appnList = (List<int>)Session["ApplicantList"];
                //check for applicant list
                if (appnList.Count() == 0)
                {

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There are no applicants!";
                    return View(vm);
                }
                int successful = 0;
                int unsuccessful = 0;
                for (int i = 0; i < appnList.Count(); i++)
                {
                    int appnID = appnList[i];

                    Offer offer = new Offer
                    {
                        AppnID = (int)vm.AppnID,
                        VacID = vm.VacID,
                        Salary = vm.Salary,
                        SalaryScale = vm.SalaryScale,
                        Grade = vm.Grade,
                        DailyWorkHours = vm.DailyWorkHours,
                        DutyStation = vm.DutyStation,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]


                    };
                    db.Offers.Add(offer);

                    try
                    {
                        db.SaveChanges();
                        successful++;
                    }
                    catch
                    {
                        unsuccessful++;
                        continue;
                    }
                }
                
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            return View(vm);
        }


        // GET: Offer/Edit/5
        [CustomAuthorize("Offer_Edit")]
        public ActionResult Edit(int? id)
        {
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Offer_Edit", (string)Session["CurrentUser"]);

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Offer offer = db.Offers.Find(id);

            if (offer == null)
            {

                //return an error                
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject("Offer was not found! See System Administrator for help");
                return RedirectToAction("ShowError", "Error", new { });
            }


            var model = (from m in db.Interviews
                         from v in db.Vacs
                         where m.InterviewID == offer.LastInterviewID && m.VacID == v.VacID
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();

            OfferVM vm = new OfferVM
            {
                PlanID = model.PlanID,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,
                OfferID = offer.OfferID,
                AppnID = offer.AppnID,
                VacID = offer.VacID,
                Salary = offer.Salary,
                SalaryScale = offer.SalaryScale,
                DailyWorkHours = offer.DailyWorkHours,
                DutyStation = offer.DutyStation,
                Grade = offer.Grade,
               
                NormalStartTime = offer.NormalStartTime,
                OtherConditionsOfService = offer.OtherConditionsOfService,
                ReportingTo = offer.ReportingTo,
                SupervisedRoles = offer.SupervisedRoles,
                EmploymentTerms = offer.EmploymentTerms,
                Position = offer.Position,
                Job = offer.Job,
                Department = offer.Department,
                LastInterviewID = (int)offer.LastInterviewID,
                Approved = offer.Approved,
                Status = offer.Status
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Offer/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OfferVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                Offer offer = db.Offers.Find(vm.OfferID);
                if (offer == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Offer could not be found!";
                    return View(vm);
                }

                if (vm.Status != "Approved" && !vm.Approved)
                {
                    offer.AppnID = (int)vm.AppnID;
                    offer.Salary = vm.Salary;
                    offer.SalaryScale = vm.SalaryScale;
                    offer.DailyWorkHours = vm.DailyWorkHours;
                    offer.DutyStation = vm.DutyStation;
                    offer.Grade = vm.Grade;
                    offer.NormalStartTime = vm.NormalStartTime;
                    offer.OtherConditionsOfService = vm.OtherConditionsOfService;

                    offer.ReportingTo = vm.ReportingTo;
                    offer.SupervisedRoles = vm.SupervisedRoles;
                    offer.EmploymentTerms = vm.EmploymentTerms;
                    offer.Position = vm.Position;
                    offer.Job = vm.Job;
                    offer.Department = vm.Department;
                    offer.LastUpdateDate = DateTime.Now;
                    offer.LastUpdatedBy = (string)Session["CurrentUser"];
                    offer.OfferSendDate = ORSDataProvider.NormalizeDateEnd( (DateTime)vm.OfferSendDate);


                    db.Entry(offer).State = EntityState.Modified;
                    try
                    {
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The changes could not be saved! " + e.Message;
                    }
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "This offer is already approved. It cannot be modified";
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            var model = (from m in db.Interviews
                         from v in db.Vacs
                         where m.InterviewID == vm.LastInterviewID && m.VacID == v.VacID
                         select new
                         {
                             m.InterviewID,
                             m.VacID,
                             m.PlanID,
                             v.VacRef,
                             v.Description,
                             v.EmploymentTerms,
                             v.ReportingTo,
                             v.Purpose,
                             v.SupervisedRoles,
                             v.SalaryRange,
                             v.SalaryScale,
                             v.Grade,
                             v.DutyStation,

                         }).FirstOrDefault();

            OfferVM vm1 = new OfferVM
            {
                PlanID = model.PlanID,
                Purpose = model.Purpose,
                VacRef = model.VacRef,
                Description = model.Description,
                OfferID = vm.OfferID,
                AppnID = vm.AppnID,
                VacID = vm.VacID,
                Salary = vm.Salary,
                SalaryScale = vm.SalaryScale,
                DailyWorkHours = vm.DailyWorkHours,
                DutyStation = vm.DutyStation,
                Grade = vm.Grade,

                NormalStartTime = vm.NormalStartTime,
                OtherConditionsOfService = vm.OtherConditionsOfService,
                ReportingTo = vm.ReportingTo,
                SupervisedRoles = vm.SupervisedRoles,
                EmploymentTerms = vm.EmploymentTerms,
                Position = vm.Position,
                Job = vm.Job,
                Department = vm.Department,
                LastInterviewID = (int)vm.LastInterviewID
            };

            return View(vm1);
        }

        // GET: Offer/Delete/5
        [CustomAuthorize("Offer_Delete")]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Offer offer = db.Offers.Find(id);
            if (offer == null)
            {
                return HttpNotFound();
            }
            return View(offer);
        }

        // POST: Offer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Offer offer = db.Offers.Find(id);
            db.Offers.Remove(offer);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvOfferPartial()
        {
            var model = from m in db.Offers
                        from n in db.Appns
                        from v in db.Vacs
                        where m.AppnID == n.AppnID && n.VacID == v.VacID
                        select new
                        {
                            m.OfferID,
                            Applicant = n.FirstName + " " + n.MiddleName.Trim() + " " + n.Surname,
                            v.Description,
                            v.VacRef,
                            m.Grade,
                            m.Salary,
                            m.SalaryScale,
                            m.Department,
                            m.DutyStation,
                            m.ReportingTo,
                            m.Status,
                            m.EmploymentTerms,
                            m.OfferNotificationDate,
                            m.OfferResponse,
                            m.OfferResponseDate,
                            m.OfferSendDate,
                            m.SecurityVetted,
                            m.SecurityStatus,
                            m.MedicalStatus,
                            m.MedicalVetted
                        };
            return PartialView("_gvOfferPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvOfferPartialDelete(System.Int32 OfferID)
        {
            var model = db.Offers;
            if (OfferID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.OfferID == OfferID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Offers
                        from n in db.Appns
                        from v in db.Vacs
                        where m.AppnID == n.AppnID && n.VacID == v.VacID
                        select new
                        {
                            Applicant = n.FirstName + " " + n.MiddleName.Trim() + " " + n.Surname,
                            v.Description,
                            v.VacRef,
                            m.Grade,
                            m.Salary,
                            m.SalaryScale,
                            m.Department,
                            m.DutyStation,
                            m.ReportingTo,
                            m.Status,
                            m.EmploymentTerms
                        };
            return PartialView("_gvOfferPartial", model1.ToList());
        }

#endregion Offers
    }
}

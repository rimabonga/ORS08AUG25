using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web;
using DevExpress.Web.Mvc;
using System.IO;
using System.Web.UI;
using ORS.Models;
using System.Data.Entity;
using ORS.Attributes;

namespace ORS.Controllers
{
    public class UtilController : Controller
    {
        private static BORDBEntities db = new BORDBEntities();

        #region Send Workflow
        [CustomAuthorize("Util_ApproveWF")]
        public ActionResult ApproveWF(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                return HttpNotFound();
            }

            int userID = (int)Session["CurrentUserID"];

            

            WFVM vm = new WFVM
            {
                WFID = id,
                ApproverComment = "Approved"
            };

            if (!ORSDataProvider.IsWFApprover(id, userID))
            {

                //return an error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You have no permission to approve this document",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Workflows",
                    ControllerName2 = "Util",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Workflow Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
                
            }
            ViewBag.WFID = id;
            
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApproveWF(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {


                if (vm.ApproverComment == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "A comment is required";
                    return View(vm);
                }
                string wfType = "";
                string wfProcess = "";

                Workflow wf = db.Workflows.Find(vm.WFID);
                if (wf != null)
                {

                    //check if the current logged in user is the current workflow owner. if not bail out
                    if (wf.WFCurrentOwner != ((int)Session["CurrentUserID"]).ToString())
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "You do not have permission to approve this workflow";
                        return View(vm);
                    }

                    wf.Approved = vm.Approved;
                    wf.WFStatus = vm.WFStatus;
                    wf.ApproverComment = vm.ApproverComment;
                    wf.ApproverDate = DateTime.Now;
                    wf.LastUpdateDate = DateTime.Now;
                    wf.LastUpdatedBy = (string)Session["CurrentUser"];

                    wfType = wf.WFType;
                    wfProcess = wf.WFProcess;
                    db.Entry(wf).State = EntityState.Modified;
                    try
                    {
 
                        db.SaveChanges();
                        SecurityDataProvider.CreateAuditLog((int)AuditEventType.UPDATE, "Approved workflow ID " + vm.WFID.ToString(), "Workflows", (string)Session["CurrentUser"]);

                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Failed to save changes! " + e.Message;
                        return View(vm);
                    }

                    //approve the details
                    var model = (from m in db.WFDetails
                                where m.WFID == vm.WFID
                                select m).ToList();

                    for (int i = 0; i < model.Count(); i++)
                    {
                        model[i].WFComments = vm.ApproverComment;
                        model[i].WFStatus = vm.WFStatus;
                        db.Entry(model[i]).State = EntityState.Modified;
                        
                    }
                    SaveAllChanges();
                    //approve the source documents
                    //if WFProcess = Shortlisted Applications Approval then source document is the application itself
                    //if WFProcess = Interview Stage Approval then source document is the aggregate score
                    var wfDetails = (from m in db.WFDetails
                                     from n in db.Workflows
                                     where n.WFID == m.WFID && m.WFID == vm.WFID
                                     select new
                                     {
                                         n.WFID,
                                         n.WFType,
                                         n.InterviewID,
                                         n.WFProcess,
                                         n.VacID,
                                         n.WFApprover,
                                         n.ApproverComment,
                                         n.ApproverDate,
                                         m.WFItemID,
                                         m.WFStatus,
                                         m.WFDetailID,
                                         m.WFComments
                                     }).ToList();

                    for (int i = 0; i < wfDetails.Count(); i++)
                    {
                        int itemID = wfDetails[i].WFItemID; //get the identifier
                        if (wfDetails[i].WFType == "Applications")
                        {
                            if (wfDetails[i].WFProcess == "Interview Stage Approval")
                            {
                                //update the AggregateScores table
                                int agID = ORSDataProvider.GetAggregateID((int)wfDetails[i].InterviewID ,wfDetails[i].WFItemID, (int)wfDetails[i].VacID);

                                AggregateScore ags = db.AggregateScores.Find(agID);

                                if (ags != null)
                                {
                                    ags.ApprovalStatus = wfDetails[i].WFStatus;
                                    ags.FirstApprover = wfDetails[i].WFApprover;
                                    ags.FirstApproverComments = wfDetails[i].ApproverComment;
                                    ags.LastUpdateDate = DateTime.Now;
                                    ags.LastUpdatedBy = (string)Session["CurrentUser"];

                                    db.Entry(ags).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }
                            else if (wfDetails[i].WFProcess == "Shortlisted Application Approval")
                            {
                                int apnID = wfDetails[i].WFItemID;
                                int vacID = (int)wfDetails[i].VacID;
                                //update the Appns
                                Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID && it.VacID == vacID);
                                if (ap != null)
                                {
                                    ap.ShortlistApprovalDate = wfDetails[i].ApproverDate;
                                    ap.ShortlistApprovalStatus = wfDetails[i].WFStatus;
                                    ap.ShortlistApprover = wfDetails[i].WFApprover;
                                    ap.ShortlistApproverComment = wfDetails[i].WFComments;
                                    ap.LastUpdateDate = DateTime.Now;
                                    ap.LastUpdatedBy = (string)Session["CurrentUser"];

                                    db.Entry(ap).State = EntityState.Modified;
                                    db.SaveChanges();
                                }

                            }
                            else if (wfDetails[i].WFProcess == "Offer Approval")
                            {
                                int appnID = wfDetails[i].WFItemID;
                                int vacID = (int)wfDetails[i].VacID;
                                var offer = (from m in db.Offers
                                            where m.AppnID == appnID && m.VacID == vacID
                                            select m).FirstOrDefault();
                                
                                if (offer != null)
                                {
                                    offer.Status = wfDetails[i].WFStatus;
                                    offer.LastUpdateDate = DateTime.Now;
                                    offer.LastUpdatedBy = (string)Session["CurrentUser"];
                                    db.Entry(offer).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }
                        }
                    }
                    SaveAllChanges();

                    //create notification
                    CreateNotification(wf.WFID, wf.WFCurrentOwner, wf.WFPreparer);
                    //SendEmailNotification(wf.WFID, wf.WFCurrentOwner, wf.WFPreparer);
                    return RedirectToAction("ViewWFDetails", new { id = wf.WFID });

                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }
            return View(vm);
        }

        public void SaveAllChanges()
        {
            try
            {

                db.SaveChanges();
            }
            catch (Exception e)
            {
                string msg = Utils.GetErrors(e);
                Utils.LogError(msg);
            }

        }

        [CustomAuthorize("Util_RecallWF")]
        public ActionResult RecallWF(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                return HttpNotFound();
            }

            WFVM vm = new WFVM
            {
                WFID = id,
            };
         
            ViewBag.WFID = id;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RecallWF(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.ApproverComment == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "A comment is required";
                    return View(vm);
                }


                Workflow wf = db.Workflows.Find(vm.WFID);
                if (wf != null)
                {
                    //cannot recall an approved or rejected workflow
                    if (wf.WFStatus == "Approved" || wf.WFStatus == "Rejected" || wf.WFStatus == "Incomplete")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Invalid operation!";
                        return View(vm);
                    }
                    //only the preparer can recall the workflow
                    if (wf.WFPreparer != (string)Session["CurrentUser"])
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "You do not have the permission to recall the workflow!";
                        return View(vm);
                    }


                    wf.WFStatus = "Incomplete";
                    wf.PreparerComment = vm.WFComment;
                    wf.WFCurrentOwner = (string)Session["CurrentUser"];
                    wf.LastUpdateDate = DateTime.Now;
                    wf.LastUpdatedBy = (string)Session["CurrentUser"];
                    try
                    {
                        db.Entry(wf).State = EntityState.Modified;
                        db.SaveChanges();
                        return RedirectToAction("CreateWF", new { id = wf.WFID });
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Filed to save changes! " + e.Message;
                    }
     
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! Workflow was not found!";
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }
            return View(vm);
        }


        /// <summary>
        /// Sends the work to the next approver and create a corresponding notification
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Util_ForwardWF")]
        public ActionResult ForwardWF(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                return HttpNotFound();
            }

            WFVM vm = new WFVM
            {
                WFID = wf.WFID
            };


            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForwardWF(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.WFComment == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please add a comment for next approver";
                    return View(vm);
                }

                Workflow wf = db.Workflows.Find(vm.WFID);
                if (wf == null)
                {
                    return HttpNotFound();
                }

                string userID = ORSDataProvider.GetUserID((string)Session["CurrentUser"]).ToString();

                //check if the current logged in user is the current workflow owner. if not bail out
                if (wf.WFCurrentOwner != userID)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "You do not have permission to forward this workflow";
                    return View(vm);
                }

                if (wf.WFStatus == "Approved" || wf.WFStatus == "Rejected")
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Invalid operation!";
                    return View(vm);

                }

                if (wf.WFStatus == "Incomplete")
                {
                    string currentOwner = wf.WFCurrentOwner;
                    string receiver = "";

                    //check for verifiers if any
                    if (wf.WFVerifier1 != null)
                    {
                        receiver = wf.WFVerifier1;
                    }
                    else
                    {
                        receiver = wf.WFApprover;
                    }

                    wf.PreparerComment = vm.WFComment;
                    wf.SubmitDate = DateTime.Now;
                    wf.WFStatus = "In Process";
                    wf.LastUpdateDate = DateTime.Now;
                    wf.LastUpdatedBy = (string)Session["CurrentUser"];
                    wf.WFCurrentOwner = receiver;


                    try
                    {
                        db.Entry(wf).State = EntityState.Modified;
                        db.SaveChanges();

                        CreateNotification(wf.WFID, currentOwner, receiver);

                        //SendEmailNotification(wf.WFID, currentOwner, receiver);

                        return RedirectToAction("ViewWFDetails", new { id = wf.WFID });
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Failed to save changes! " + e.Message;
                    }
                    
                }

                if (wf.WFStatus == "In Process")
                {
                    string currentOwner = wf.WFCurrentOwner;
                    string receiver = "";

                    if (currentOwner == wf.WFApprover)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Next approver was not found!";
                        return View(vm);
                    }

                    //check for verifiers if any
                    if (wf.WFVerifier1 != null && wf.WFVerifier1 == currentOwner)
                    {
                        wf.Verifier1Comment = vm.WFComment;
                        wf.Verifier1Date = DateTime.Now;
                        if (wf.WFVerifier2 != null)
                        {
                            receiver = wf.WFVerifier2;
                        }
                        else
                        {
                            receiver = wf.WFApprover;
                        }

                    }

                    if (wf.WFVerifier2 != null && wf.WFVerifier2 == currentOwner)
                    {
                        wf.Verifier2Comment = vm.WFComment;
                        wf.Verifier2Date = DateTime.Now;
                        if (wf.WFVerifier3 != null)
                        {
                            receiver = wf.WFVerifier3;
                        }
                        else
                        {
                            receiver = wf.WFApprover;
                        }

                    }

                    if (wf.WFVerifier3 != null && wf.WFVerifier3 == currentOwner)
                    {
                        wf.Verifier3Comment = vm.WFComment;
                        wf.Verifier3Date = DateTime.Now;
                        receiver = wf.WFApprover;
                    }

                    wf.WFCurrentOwner = receiver;
                    wf.LastUpdateDate = DateTime.Now;
                    wf.LastUpdatedBy = (string)Session["CurrentUser"];

                    try
                    {
                        db.Entry(wf).State = EntityState.Modified;
                        db.SaveChanges();

                        CreateNotification(wf.WFID, currentOwner, receiver);

                        //SendEmailNotification(wf.WFID, currentOwner, receiver);

                        return RedirectToAction("ViewWFDetails", new { id = wf.WFID });
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Failed to save changes! " + e.Message;
                    }
                }

                //if you reach this point then abort
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "The workflow cannot be forwarded";
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }
            return View(vm);
        }

        [CustomAuthorize("Util_ReturnWF")]
        public ActionResult ReturnWF(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                return HttpNotFound();
            }

            WFVM vm = new WFVM
            {
                WFID = wf.WFID
            };


            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReturnWF(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.WFComment == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please add a comment for next approver";
                    return View(vm);
                }

                Workflow wf = db.Workflows.Find(vm.WFID);
                if (wf == null)
                {
                    return HttpNotFound();
                }

                //check if the current logged in user is the current workflow owner. if not bail out
                if (wf.WFCurrentOwner != (string)Session["CurrentUser"])
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "You do not have permission to return this workflow";
                    return View(vm);
                }

                if (wf.WFStatus == "Incomplete" || wf.WFStatus == "Approved" || wf.WFStatus == "Rejected")
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Invalid operation!";
                    return View(vm);

                }


                if (wf.WFStatus == "In Process")
                {
                    string currentOwner = wf.WFCurrentOwner;
                    string receiver = "";

                    if (currentOwner == wf.WFApprover)
                    {
                        wf.ApproverComment = vm.WFComment;
                        if (wf.WFVerifier3 != null)
                        {
                            receiver = wf.WFVerifier3;
                        }
                        else
                        {
                            if (wf.WFVerifier2 != null)
                            {
                                receiver = wf.WFVerifier2;
                            }
                            else
                            {
                                if (wf.WFVerifier1 != null)
                                {
                                    receiver = wf.WFVerifier1;
                                }
                                else
                                {
                                    receiver = wf.WFPreparer;
                                    wf.WFStatus = "Incomplete";
                                }
                            }
                        }
                    }

                    //check for verifiers if any
                    if (wf.WFVerifier1 != null && wf.WFVerifier1 == currentOwner)
                    {
                        wf.Verifier1Comment = vm.WFComment;
                        receiver = wf.WFPreparer;
                        wf.WFStatus = "Incomplete";

                    }

                    if (wf.WFVerifier2 != null && wf.WFVerifier2 == currentOwner)
                    {
                        wf.Verifier2Comment = vm.WFComment;
                        receiver = wf.WFVerifier1;

                    }

                    if (wf.WFVerifier3 != null && wf.WFVerifier3 == currentOwner)
                    {
                        wf.Verifier3Comment = vm.WFComment;
                        receiver = wf.WFVerifier2;
                    }

                    wf.WFCurrentOwner = receiver;
                    wf.LastUpdateDate = DateTime.Now;
                    wf.LastUpdatedBy = (string)Session["CurrentUser"];

                    try
                    {
                        db.Entry(wf).State = EntityState.Modified;
                        db.SaveChanges();

                        CreateNotification(wf.WFID, currentOwner, receiver);

                        //SendEmailNotification(wf.WFID, currentOwner, receiver);

                        return RedirectToAction("ViewWFDetails", new { id = wf.WFID });
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Failed to save changes! " + e.Message;
                    }
                }

                //if you reach this point then abort
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "The workflow cannot be returned";
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }
            return View(vm);
        }


        [CustomAuthorize("Util_ChangeWFOwner")]
        public ActionResult ChangeWFOwner(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                return HttpNotFound();
            }

            WFVM vm = new WFVM
            {
                WFID = wf.WFID,
                WFCurrentOwner = wf.WFCurrentOwner
            };


            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeWFOwner(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                Workflow wf = db.Workflows.Find(vm.WFID);
                vm.WFCurrentOwner = wf.WFCurrentOwner;

                if (vm.NewWFOwner == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "New Workflow Owner is required!";
                    return View(vm);
                }

                
                if (wf != null)
                {
                    wf.WFCurrentOwner = vm.NewWFOwner;
                    wf.LastUpdateDate = DateTime.Now;
                    wf.LastUpdatedBy = (string)Session["CurrentUser"];

                    try
                    {
                        db.Entry(wf).State = EntityState.Modified;
                        db.SaveChanges();

                        CreateNotification(wf.WFID, (string)Session["CurrentUser"], vm.NewWFOwner);
                        return RedirectToAction("ViewWFDetails", new { id = wf.WFID });
                    }
                    catch(Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "Failed to save changes! " + e.Message;
                    }
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! Workflow was not found!";
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors!";
            }

            return View(vm);
        }


        public void CreateNotification(int wfid, string currentOwner, string receiver)
        {
            string msg = "You have a document sent by " + currentOwner + " that needs your attention! Click the link in this notification or go to workflows to act on this message.";
            Notification ntf = new Notification
            {
                Username = receiver,
                Message = msg,
                MessageType = "Workflow",
                Subject = "Workflow",
                ReadStatus = false,
                NotificationDate = DateTime.Now,
                CreateDate = DateTime.Now,
                CreatedBy = (string)Session["CurrentUser"],
                UserID = (int)Session["CurrentUserID"],
                Url = Url.Action("CreateWF", "Util", new { id =  wfid }),
                Status = "Active"

            };

            db.Notifications.Add(ntf);
            db.SaveChanges();

        }

        public void SendEmailNotification(int wfid, string currentOwner, string receiver)
        {

        }

        #endregion Send Workflow



        #region Workflows


        /// <summary>
        /// Creates a workflow. must WFType: Applications, Vacancies; Process: Shortlisted Application Approval, Interview Stage Approval, Hiring Approval
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Util_CreateWF")]
        public ActionResult CreateWF(int? id)
        {
            WFVM vm = new WFVM();
            if (id == null)
            {
                vm.WFID = 0;
                vm.WFType = "Applications";
                vm.NewRecord = true;
            }
            else
            {
                Workflow wf = db.Workflows.Find(id);
                if (wf != null)
                {
                    vm.WFID = wf.WFID;
                    vm.WFType = wf.WFType;
                    vm.WFProcess = wf.WFProcess;
                    vm.InterviewID = wf.InterviewID;
                    vm.Vacancies = wf.Vacancies;
                    vm.WFApprover = wf.WFApprover;
                    vm.WFVerifier1 = wf.WFVerifier1;
                    vm.WFVerifier2 = wf.WFVerifier2;
                    vm.WFVerifier3 = wf.WFVerifier3;
                    vm.InterviewID = wf.InterviewID;
                    vm.VacID = (int)wf.VacID;
                    vm.NewRecord = false;
                }

            }
            //initiatialize these TempData variables for later use
            TempData["InterviewID"] = null;
            TempData["SelectedWFVacancies"] = null;


            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateWF(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }
                /*
                if (vm.WFID > 0)
                {
                    ViewBag.NewRecord = false;
                }
                else
                {
                    ViewBag.NewRecord = true;
                }
                */

                if (vm.WFApprover == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The approver is required";
                    return View(vm);
                }


                if (vm.WFVerifier2 != null)
                {
                    if (vm.WFVerifier1 == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The first verifier is required";
                        return View(vm);
                    }
                }

                if (vm.WFVerifier3 != null)
                {
                    if (vm.WFVerifier2 == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The second verifier is required";
                        return View(vm);
                    }
                }

                if (vm.WFID != 0)  //edit
                {
                    Workflow wf = db.Workflows.Find(vm.WFID);
                    if (wf != null)
                    {
                        wf.WFApprover = vm.WFApprover;
                        wf.WFVerifier1 = vm.WFVerifier1;
                        wf.WFVerifier2 = vm.WFVerifier2;
                        wf.WFVerifier3 = vm.WFVerifier3;
                        wf.WFProcess = vm.WFProcess;
                        wf.InterviewID = vm.InterviewID;
                        wf.Vacancies = vm.Vacancies;
                        wf.LastUpdateDate = DateTime.Now;
                        wf.LastUpdatedBy = (string)Session["CurrentUser"];
                        wf.VacID = vm.VacID;
                    }

                    try
                    {
                        db.Entry(wf).State = EntityState.Modified;
                        db.SaveChanges();
                        ViewBag.WFID = wf.WFID;
                        ViewBag.NewRecord = false;
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = e.Message;
                    }
                }
                else
                {
                    vm.Vacancies = vm.VacID.ToString() + ";";
                    Workflow wf = new Workflow
                    {
                        WFType = vm.WFType,
                        WFApprover = vm.WFApprover,
                        WFCurrentOwner = ((int)Session["CurrentUserID"]).ToString(),
                        WFPreparer = ((int)Session["CurrentUserID"]).ToString(),
                        WFStatus = "Incomplete",
                        WFVerifier1 = vm.WFVerifier1,
                        WFVerifier2 = vm.WFVerifier2,
                        WFVerifier3 = vm.WFVerifier3,
                        Approved = false,
                        Verified1 = false,
                        Verified2 = false,
                        Verified3 = false,
                        WFProcess = vm.WFProcess,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        InterviewID = vm.InterviewID,
                        VacID = vm.VacID,
                        Vacancies = vm.Vacancies
                    };
                    try
                    {
                        db.Workflows.Add(wf);
                        db.SaveChanges();

                        ViewBag.WFID = wf.WFID;
                        ViewBag.NewRecord = false;

                        //return RedirectToAction("WorkflowDetails", new { id = wid });
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = e.Message;
                    }
                }



            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }

            return View(vm);
        }



        /// <summary>
        /// Creates a workflow. A Vacancy is required for all workflows. Also required is a list passed in Session["WorkflowList"]
        /// Parameters: WFType: Applications, Vacancies; 
        /// Process: Shortlisted Application Approval, Interview Stage Approval, Hiring Approval
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Util_BulkCreateWF")]
        public ActionResult BulkCreateWF(string wfType = "Applications", string wfProcess = "Shortlisted Application Approval")
        {
            
            WFVM vm = new WFVM();
            vm.WFID = 0;
            vm.WFType = wfType;
            vm.WFProcess = wfProcess;
            vm.NewRecord = true;

            ViewBag.NewRecord = true;
            ViewBag.WFID = 0;

            if (Session["VacID"] != null)
            {
                vm.VacID = (int)Session["VacID"];
            }
            else
            {
                vm.VacID = 0;
            }

            if (Session["InterviewID"] != null)
            {
                vm.InterviewID = (int)Session["InterviewID"];
                var model = (from m in db.InterviewPlans
                            from n in db.Interviews
                            where m.PlanID == n.PlanID && n.InterviewID == vm.InterviewID
                             select m.VacList).FirstOrDefault();
                if (model != null)
                {
                    vm.Vacancies = model;
                }
                
            }

            //initiatialize these TempData variables for later use
            TempData["InterviewID"] = null;
            TempData["SelectedWFVacancies"] = null;


            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkCreateWF(WFVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {

                ViewBag.NewRecord = true;
                
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }

                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The vacancy is required";
                    return View(vm);
                }

                if (vm.WFProcess == "Interview Stage Approval" && vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The interview is required for the specified process";
                    return View(vm);
                }

                if (vm.WFApprover == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The approver is required";
                    return View(vm);
                }


                if (vm.WFVerifier2 != null)
                {
                    if (vm.WFVerifier1 == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The first verifier is required";
                        return View(vm);
                    }
                }

                if (vm.WFVerifier3 != null)
                {
                    if (vm.WFVerifier2 == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The second verifier is required";
                        return View(vm);
                    }
                }


                Workflow wf = new Workflow
                {
                    WFType = vm.WFType,
                    WFApprover = vm.WFApprover,
                    WFCurrentOwner = ((int)Session["CurrentUserID"]).ToString(),
                    WFPreparer = ((int)Session["CurrentUserID"]).ToString(),
                    WFStatus = "Incomplete",
                    WFVerifier1 = vm.WFVerifier1,
                    WFVerifier2 = vm.WFVerifier2,
                    WFVerifier3 = vm.WFVerifier3,
                    Approved = false,
                    Verified1 = false,
                    Verified2 = false,
                    Verified3 = false,
                    WFProcess = vm.WFProcess,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    InterviewID = vm.InterviewID,
                    Vacancies = vm.Vacancies,
                    VacID = vm.VacID
                    
                };

                db.Workflows.Add(wf);
                try
                {
                    
                    db.SaveChanges();

                    ViewBag.WFID = wf.WFID;
                    ViewBag.NewRecord = false;

                    //return RedirectToAction("WorkflowDetails", new { id = wid });
                }
                catch (Exception e)
                {
                    db.Workflows.Remove(wf);
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    return View(vm);
                }
                //the list of applications to add to the workflow
                List<int> listCommon = (List<int>)Session["WorkflowList"];
                if (listCommon.Count() > 0)
                {

                    var model = (from m in listCommon
                                 from n in db.vAppnShortlistings
                                 where n.AppnID == m
                                 select n).ToList();

                    //populate the WF details
                    for (int i = 0; i < model.Count(); i++)
                    {
                        WFDetail wfd = new WFDetail
                        {
                            WFID = ViewBag.WFID,
                            WFItemID = model[i].AppnID,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };
                        db.WFDetails.Add(wfd);
                    }

                    try
                    {
                        db.SaveChanges();
                    }
                    catch(Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = e.Message;
                        return View(vm);
                    }

                    Session["WorkflowList"] = new List<int>();
                    return RedirectToAction("Workflows");
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Util_Workflows")]
        public ActionResult Workflows()
        {

            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvWFPartial()
        {

            var model = (from m in db.Workflows.AsEnumerable()

                         select new
                         {
                             m.WFID,
                             m.WFType,
                             m.WFProcess,
                             m.SubmitDate,
                             m.WFPreparer,
                             m.PreparerComment,
                             m.WFApprover,
                             m.Approved,
                             m.ApproverComment,
                             m.WFStatus,
                             m.ApproverDate,
                             m.WFCurrentOwner,
                             ApproverName = m.WFApprover == null ? null : ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFApprover)),
                             PreparerName = m.WFPreparer == null ? null : ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFPreparer)),
                             CurrentOwnerName = m.WFCurrentOwner == null ? null : ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFCurrentOwner))
                         }).ToList();
            //,
            //ApproverName = ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFAppro
            //vPreparerName = ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFPreparer))

            return PartialView("~/Views/Util/_gvWFPartial.cshtml", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvWFPartialDelete(System.Int32 WFID)
        {
            var model = db.Workflows;
            if (WFID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.WFID == WFID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = (from m in db.Workflows.AsEnumerable()

                          select new
                          {
                              m.WFID,
                              m.WFType,
                              m.WFProcess,
                              m.SubmitDate,
                              m.WFPreparer,
                              m.PreparerComment,
                              m.WFApprover,
                              m.Approved,
                              m.ApproverComment,
                              m.WFStatus,
                              m.ApproverDate,
                              m.WFCurrentOwner,
                              ApproverName = m.WFApprover == null ? null : ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFApprover)),
                              PreparerName = m.WFPreparer == null ? null : ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFPreparer)),
                              CurrentOwnerName = m.WFCurrentOwner == null ? null : ORSDataProvider.GetUserFullName(Convert.ToInt32(m.WFCurrentOwner))
                          }).ToList();
            return PartialView("_gvWFPartial", model1.ToList());
        }

        /// <summary>
        /// View workflow details
        /// </summary>
        /// <param name="id">WFID</param>
        /// <returns></returns>
        [CustomAuthorize("Util_ViewWFDetails")]
        public ActionResult ViewWFDetails(int id)
        {
            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                return HttpNotFound();
            }
            WFVM vm = new WFVM
            {
                Approved = wf.Approved,
                ApproverComment = wf.ApproverComment,
                WFApprover = wf.WFApprover != null ? ORSDataProvider.GetUserFullName(Convert.ToInt32(wf.WFApprover)) : null,
                WFCurrentOwner = wf.WFCurrentOwner != null ? ORSDataProvider.GetUserFullName(Convert.ToInt32(wf.WFCurrentOwner)) : null,
                WFID = wf.WFID,
                WFPreparer = wf.WFPreparer != null ? ORSDataProvider.GetUserFullName(Convert.ToInt32(wf.WFPreparer)) : null,
                WFProcess = wf.WFProcess,
                WFStatus = wf.WFStatus,
                WFType = wf.WFType,
                WFVerifier1 = wf.WFVerifier1 != null ? ORSDataProvider.GetUserFullName(Convert.ToInt32(wf.WFVerifier1)) : null,
                WFVerifier2 = wf.WFVerifier2 != null ? ORSDataProvider.GetUserFullName(Convert.ToInt32(wf.WFVerifier2)) : null,
                WFVerifier3 = wf.WFVerifier3 != null ? ORSDataProvider.GetUserFullName(Convert.ToInt32(wf.WFVerifier3)) : null,
                PreparerComment = wf.PreparerComment,
                Verified1 = wf.Verified1,
                Verified2 = wf.Verified2,
                Verified3 = wf.Verified3,
                Verifier1Comment = wf.Verifier1Comment,
                Verifier2Comment = wf.Verifier2Comment,
                Verifier3Comment = wf.Verifier3Comment,
                ApproverDate = wf.ApproverDate,
                Attachment = wf.Attachment,
                SubmitDate = wf.SubmitDate,
                Verifier1Date = wf.Verifier1Date,
                Verifier2Date = wf.Verifier2Date,
                Verifier3Date = wf.Verifier3Date,
                Vacancies = wf.Vacancies,
                InterviewID = wf.InterviewID

            };

            if (wf.WFStatus == "Incomplete")
            {
                vm.ShowEditButton = true;
                vm.ShowNewButton = true;
                vm.ShowForwardButton = true;
                vm.ShowOpenAttachment = true;
            }

            if (wf.WFStatus == "In Process")
            {
                vm.ShowChangeWFOwner = true;
                if (wf.WFCurrentOwner == ((int)Session["CurrentUserID"]).ToString())
                {
                    //check if the current owner is the approver
                    if (wf.WFApprover == wf.WFCurrentOwner)
                    {
                        vm.ShowApprovalButton = true;
                        vm.ShowReturnButton = true;
                        vm.ShowOpenAttachment = true;
                    }
                    else
                    {
                        if (wf.WFPreparer == wf.WFCurrentOwner)
                        {
                            vm.ShowRecallButton = true;
                            vm.ShowOpenAttachment = true;
                        }
                        else
                        {  
                            vm.ShowForwardButton = true;
                            vm.ShowReturnButton = true;
                            vm.ShowOpenAttachment = true;
                        }
                    }
                }
                   
            }

            if (wf.WFStatus == "Approved" || wf.WFStatus == "Rejected")
            {
                vm.ShowOpenAttachment = true;
            }

            return View(vm);
        }

        /// <summary>
        /// Page to display items in workflow. Same page is used to select items for the workflow.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Util_WorkflowDetails")]
        public ActionResult WorkflowDetails(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            Workflow wf = db.Workflows.Find(id);
            if (wf == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "The specified workflow was not found! Please select an existing workflow";
                return View();
            }



            if (wf.WFProcess == "Shortlisted Application Approval") //if the process is for shortlisting then select all shortlisted applications for the selected vacancies
            {
                //check for list of vacancies
                if (wf.Vacancies == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "There are no selected vacacies to select the shortlisted applications!";
                    return View();
                }
                List<int> vacList = new List<int>();

                string[] s = wf.Vacancies.Split(';');
                for (int i = 0; i < s.Count(); i++)
                {
                    if (s[i].Length > 0)
                    vacList.Add(Convert.ToInt32(s[i]));
                }

                var model = (from m in vacList
                             from n in db.vAppnShortlistings
                             where n.VacID == m
                             select n).ToList();
                List<int> errorList = new List<int>();
                //populate the WF details
                for (int i = 0; i < model.Count(); i++)
                {
                    WFDetail wfd = new WFDetail
                    {
                        WFID = id,
                        WFItemID = model[i].AppnID,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    try
                    {
                        db.WFDetails.Add(wfd);
                        db.SaveChanges();
                    }
                    catch
                    {
                        errorList.Add(model[i].AppnID);
                        continue;
                    }

                    ViewBag.ErrorList = errorList;
                    return RedirectToAction("CreateWF", new { id });
                }

                
            }

            
            if (wf.WFProcess == "Interview Stage Approval")//if it is the interviewing process
            {
                //check for existence of the interview ID
                if (wf.InterviewID == null || wf.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please specify the interview to continue!";
                    return View();
                }

                int interviewID = (int)wf.InterviewID;
                var model1 = (from m in db.Interviews
                              from n in db.InterviewSchedules
                              from a in db.AggregateScores
                              where m.InterviewID == interviewID && n.InterviewID == m.InterviewID && a.ScheduleID == n.ScheduleID
                              && (bool)a.Selected
                              select n.AppnID).ToList();

                for (int i = 0; i < model1.Count(); i++)
                {
                    WFDetail wfd = new WFDetail
                    {
                        WFID = id,
                        WFItemID = (int)model1[i],
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    try
                    {
                        db.WFDetails.Add(wfd);
                        db.SaveChanges();
                    }
                    catch
                    {
                        db.WFDetails.Remove(wfd);
                        continue;
                    }
                }
                
                return RedirectToAction("CreateWF", new { id });
            }
            
            if (wf.WFProcess == "Hiring")
            {

            }

            ViewBag.WFID = wf.WFID;
            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvWFDetailPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }

            var model = from m in db.WFDetails
                        from n in db.Appns
                        from v in db.Vacs
                        where m.WFID == id && m.WFItemID == n.AppnID && n.VacID == v.VacID
                        select new
                        {
                            m.WFDetailID,
                            m.WFID,
                            m.WFItemID,
                            m.WFStatus,
                            m.WFComments,
                            n.CandidateID,
                            n.VacID,
                            v.VacRef,
                            v.Description,
                            n.FirstName,
                            n.Surname,
                            n.BirthDate
                        };

            return PartialView("~/Views/Util/_gvWFDetailPartial.cshtml", model.ToList());
        }

        /// <summary>
        /// Selects applications into a workflow
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Util_SelectWFApplications")]
        public ActionResult SelectWFApplications()
        {

            return View();
        }
        // GET: Util
        [CustomAuthorize("Util_Index")]
        public ActionResult Index()
        {

            return View();
        }
        /// <summary>
        /// Selects vacancies that will be used to select applications for a workflow. 
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Util_SelectVacancies")]
        public ActionResult SelectVacancies(int id)
        {
            WFVacancyVM vm = new WFVacancyVM
            {
                WFID = id
            };
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SelectVacancies(WFVacancyVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.SelectedVacID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please select at least one vacancy to continue";
                    return View(vm);
                }

                TempData["SelectedWFVacancies"] = vm.SelectedVacID;
                return RedirectToAction("WorkflowDetails");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }
            return View(vm);
        }

        #endregion Workflows


        #region Uploads
        [CustomAuthorize("Util_OpenAttachment")]
        public ActionResult OpenAttachment(string docType, int id)
        {
            if (docType == "WF")
            {
                Workflow wf = db.Workflows.Find(id);
                if (wf != null)
                {
                    if (wf.Attachment != null)
                    {
                        Session["pdfFile"] = wf.Attachment;
                        return RedirectToAction("ViewDocumentInPDF", "PdfViewer");
                    }

                }
            }
            ViewBag.ProcessResult = false;
            ViewBag.ProcessMessage = "There was an error in the request.  Please try again";
            return View();
        }

        [CustomAuthorize("Util_UploadDocument")]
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
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Candidate";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "Portrait":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "Portrait";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Candidate";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "NIDFront":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "NIDFront";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Candidate";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "NIDBack":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "NIDBack";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Candidate";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "BirthCertificate":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "BirthCertificate";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Candidate";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "Passport":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "PassportImage";
                    vm.DestinationTable = "Candidates";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Candidate";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "Certificate":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "QualfnCopy";
                    vm.DestinationTable = "Qualfns";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    Qualfn qfn = db.Qualfns.Find(id);
                    if (qfn != null)
                    {
                        vm.CallAction = "Edit";
                        vm.CallController = "Candidate";
                        vm.ObjectRouteValues = new { id = qfn.CandidateID };
                    }
                    else
                    {
                        vm.CallAction = "Index";
                        vm.CallController = "Home";
                        vm.ObjectRouteValues = new { };
                    }
                    break;
                case "Transcript":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "TranscriptCopy";
                    vm.DestinationTable = "Qualfns";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    Qualfn qfn1 = db.Qualfns.Find(id);
                    if (qfn1 != null)
                    {
                        vm.CallAction = "Edit";
                        vm.CallController = "Candidate";
                        vm.ObjectRouteValues = new { id = qfn1.CandidateID};
                    }
                    else
                    {
                        vm.CallAction = "Index";
                        vm.CallController = "Home";
                        vm.ObjectRouteValues = new {  };
                    }
                    
                    break;
                case "WF":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "Attachment";
                    vm.DestinationTable = "Workflows";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "CreateWF";
                    vm.CallController = "Util";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "Offer Letter":
                    vm.AllowedFileExtensions = new string[] { ".pdf", ".PDF" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "OfferLetter";
                    vm.DestinationTable = "Offers";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "Edit";
                    vm.CallController = "Offer";
                    vm.ObjectRouteValues = new { id };
                    break;
                case "Response Letter":
                    vm.AllowedFileExtensions = new string[] { ".pdf" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "ResponseLetter";
                    vm.DestinationTable = "Offers";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "MyOffer";
                    vm.CallController = "Offer";
                    break;
                case "Medical Report":
                    vm.AllowedFileExtensions = new string[] { ".pdf" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "MedicalVetReport";
                    vm.DestinationTable = "Offers";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "MedicalCheckOffers";
                    vm.CallController = "Offer";
                    break;
                case "Security Report":
                    vm.AllowedFileExtensions = new string[] { ".pdf" };
                    vm.AllowMultipleUploads = false;
                    vm.DestinationColumn = "SecurityVetReport";
                    vm.DestinationTable = "Offers";
                    vm.DestinationID = id;
                    vm.FileMaximumSize = 494304;
                    vm.DocumentName = docType;
                    vm.CallAction = "SecurityVet";
                    vm.CallController = "Offer";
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

                    string saveFoler = "~/Content/Uploads/Docs/";
                    //string resultFilePath = "~/Content/" + files[i].FileName;
                    //files[i].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    string resultFilePath = saveFoler + files[0].FileName;
                    //files[0].SaveAs(System.Web.HttpContext.Current.Request.MapPath(resultFilePath));
                    string file = string.Format("{0} --- {1}KB)", files[0].FileName, files[0].ContentLength / 1024);
                    //string url = ((IUrlResolutionService)sender).ResolveClientUrl(resultFilePath);

                    e.CallbackData += file + "|";

                    //e.CallbackData += file + "|" + url + "|";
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
                            if (docType == "Certificate")
                            {
                                qualfn.QualfnCopy = files[0].FileBytes;
                            }
                            if (docType == "Transcript")
                            {
                                qualfn.TranscriptCopy = files[0].FileBytes;
                            }
                            
                            db.Entry(qualfn).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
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
                            db.SaveChanges();
                        }
                    }

                    if (vm.DestinationTable == "Offers")
                    {
                        int offerID = vm.DestinationID;
                        Offer offer = db.Offers.Find(offerID);

                        if (offer != null)
                        {
                            /*
                            if (offer.OfferSendDate >= DateTime.Now)
                            {
                                if (docType == "Offer Letter")
                                {
                                    offer.OfferLetter = files[0].FileBytes;
                                }
                                else if (docType == "Response Letter")
                                {
                                    offer.ResponseLetter = files[0].FileBytes;
                                }

                                db.Entry(offer).State = System.Data.Entity.EntityState.Modified;
                                db.SaveChanges();
                            }
                            else
                            {
                                vm.UploadResult = "Response deadline is passed. Operation aborted!";
                            }
                            */
                            if (docType == "Offer Letter")
                            {
                                if (offer.OfferSendDate >= DateTime.Now)
                                {
                                    offer.OfferLetter = files[0].FileBytes;
                                    db.Entry(offer).State = System.Data.Entity.EntityState.Modified;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    e.CallbackData = "Offer already sent. Operation aborted!";
                                }
                            }
                            else if (docType == "Response Letter")
                            {
                                if (offer.OfferSendDate >= DateTime.Now)
                                {
                                    offer.ResponseLetter = files[0].FileBytes;
                                    db.Entry(offer).State = System.Data.Entity.EntityState.Modified;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    e.CallbackData = "Response deadline is passed. Operation aborted!";
                                }
                            }

                                if (docType == "Medical Report")
                            {
                                offer.MedicalVetReport = files[0].FileBytes;
                                db.Entry(offer).State = System.Data.Entity.EntityState.Modified;
                                db.SaveChanges();
                            }

                            if (docType == "Security Report")
                            {
                                offer.SecurityVetReport = files[0].FileBytes;
                                db.Entry(offer).State = System.Data.Entity.EntityState.Modified;
                                db.SaveChanges();
                            }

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
            MaxFileSize = 494304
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
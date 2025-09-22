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
using DevExpress.Web;
using System.Web.UI;
using System.IO;
using Microsoft.Office.Interop.Excel;
using ORS.Attributes;

namespace ORS.Controllers
{
    
    public class InterviewerController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        #region Interviews
        [CustomAuthorize("Interviewer_MyInterviews")]
        public ActionResult MyInterviews()
        {
            string userName = (string)Session["CurrentUser"];

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            var interviews = from m in db.Interviews
                             join n in db.Vacs on m.VacID equals n.VacID
                             into eVacs
                             from x in eVacs.DefaultIfEmpty()
                             select new
                             {
                                 InterviewID = m.InterviewID,
                                 InterviewStatus = m.InterviewStatus,
                                 VacID = m.VacID,
                                 Description = m.Description,
                                 Type = m.Type,
                                 SlotType = m.SlotType,
                                 MinimumScore = m.MinimumScore,
                                 ScoreTemplateID = m.ScoreTemplateID,
                                 VacRef = x.VacRef,
                                 VacDescr = x.Description
                             };

            var model = from m in interviews
                        from p in db.Interviewers
                        from s in db.Suppliers
                        from u in db.wzUsers
                        where m.InterviewID == p.InterviewID && m.InterviewStatus == "Scheduled"
                        && p.SupplierID == s.SupplierID && s.UserID == u.UserID
                        && u.UserName == userName
                        select new MyInterviewVM
                        {
                            InterviewID = m.InterviewID,
                            VacID = m.VacID,
                            VacRef = m.VacRef,
                            VacDescr = m.VacDescr,
                            Description = m.Description,
                            Type = m.Type,
                            SlotType = m.SlotType

                        };

            return View(model.ToList());
        }



        [ValidateInput(false)]
        public ActionResult gvInterviewPartial()
        {
            string userName = (string)Session["CurrentUser"];

            var interviews = from m in db.Interviews
                             join n in db.Vacs on m.VacID equals n.VacID
                             into eVacs
                             from x in eVacs.DefaultIfEmpty()
                             select new
                             {
                                 InterviewID = m.InterviewID,
                                 InterviewStatus = m.InterviewStatus,
                                 VacID = m.VacID,
                                 Description = m.Description,
                                 Type = m.Type,
                                 SlotType = m.SlotType,
                                 MinimumScore = m.MinimumScore,
                                 ScoreTemplateID = m.ScoreTemplateID,
                                 VacRef = x.VacRef,
                                 VacDescr = x.Description
                             };

            var model = from m in interviews
                        from p in db.Interviewers
                        from s in db.Suppliers
                        from u in db.wzUsers
                        where m.InterviewID == p.InterviewID && m.InterviewStatus == "Scheduled"
                        && p.SupplierID == s.SupplierID && s.UserID == u.UserID
                        && u.UserName == userName
                        select new MyInterviewVM
                        {
                            InterviewID = m.InterviewID,
                            VacID = m.VacID,
                            VacRef = m.VacRef,
                            VacDescr = m.VacDescr,
                            Description = m.Description,
                            Type = m.Type,
                            SlotType = m.SlotType

                        };

            return PartialView("_gvInterviewPartial", model.ToList());
        }


        #endregion Interviews


        #region General

        //[CustomAuthorize("Interviewer_SelectPlan")]
        public ActionResult SelectPlan(string id)
        {
            SelectPlanVM vm = new SelectPlanVM
            {
                SelectedAction = id,
                ConfirmAction = false
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult SelectPlan(SelectPlanVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }

                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Select an interview to continue";
                    return View(vm);
                }
                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Action not confirmed";
                    return View(vm);
                }

                switch (vm.SelectedAction)
                {
                    case "Interviewers":
                        return RedirectToAction("InterviewerList", new { id = vm.InterviewID });

                    case "Create":
                        return RedirectToAction("Create", new { id = vm.InterviewID });

                    case "Scores":
                        return RedirectToAction("Scores", new { id = vm.InterviewID });

                    case "MyScores":
                        return RedirectToAction("MyScores", new { id = vm.InterviewID });

                    case "Complete All":
                        return RedirectToAction("CompleteAll", new { id = vm.InterviewID });


                }



            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);

        }

        /// <summary>
        /// lists interviewers for an interview
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // GET: Interviewer
        [CustomAuthorize("Interviewer_InterviewerList")]
        public ActionResult InterviewerList(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Interviewers" });
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            var model = from m in db.Interviewers
                        where m.InterviewID == id
                        select new InterviewerVM
                        {
                            InterviewerID = m.InterviewerID,
                            InterviewID = m.InterviewID,
                            StartDate = m.StartDate,
                            EndDate = m.EndDate,
                            Alternate = m.Alternate,
                            SupplierID = m.SupplierID
                        };

            ViewBag.InterviewID = id;
            ViewBag.PlanID = ORSDataProvider.GetPlanID((int)id);
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(model.ToList());
        }

        // GET: Interviewer/Details/5


        // GET: Interviewer/Create
        [CustomAuthorize("Interviewer_Create")]
        public ActionResult Create(int? id)
        {
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "Interviewer_Create", (string)Session["CurrentUser"]);

            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Create" });
            }

            //check if there are existing schedules on the selected interview. If so then user should indicate if they should be scheduled 
            //on the new interviewer 

            

            InterviewerVM vm = new InterviewerVM
            {
                InterviewID = (int)id
            };
            ViewBag.InterviewID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Interviewer/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InterviewerVM vm)
        {
            ViewBag.InterviewID = vm.InterviewID;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.InterviewID == 0 )
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview is required";
                    return View(vm);
                }

                if (vm.SupplierID == 0 || vm.SupplierID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interviewer is required";
                    return View(vm);
                }

                if (vm.StartDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Assignment start date is required!";
                    return View(vm);
                }

                if (ORSDataProvider.IsInitiated(vm.InterviewID))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "This interview has already been initiated! You cannot add an interviewer";
                    return View(vm);
                }

                

                Interviewer interviewer = new Interviewer
                {
                    InterviewID = vm.InterviewID,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate,
                    Alternate = vm.Alternate,
                    SupplierID = (int)vm.SupplierID
                };

                db.Interviewers.Add(interviewer);

                try
                {
                    db.SaveChanges();

                    
                }
                catch (Exception e)
                {
                    db.Interviewers.Remove(interviewer);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }
                
                return RedirectToAction("InterviewerList", new { id = vm.InterviewID});
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation Aborted";
            }

            
            return View(vm);
        }

        // GET: Interviewer/Edit/5
        [CustomAuthorize("Interviewer_Edit")]
        public ActionResult Edit(int? id)
        {
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Interviewer_Edit", (string)Session["CurrentUser"]);

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Interviewer interviewer = db.Interviewers.Find(id);
            if (interviewer == null)
            {
                return HttpNotFound();
            }

            InterviewerVM vm = new InterviewerVM
            {
                InterviewerID = interviewer.InterviewerID,
                InterviewID = interviewer.InterviewID,
                StartDate = interviewer.StartDate,
                EndDate = interviewer.EndDate,
                Alternate = interviewer.Alternate,
                SupplierID = interviewer.SupplierID
            };
            ViewBag.InterviewID = interviewer.InterviewID;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        // POST: Interviewer/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(InterviewerVM vm)
        {
            ViewBag.InterviewID = vm.InterviewID;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                Interviewer interviewer = db.Interviewers.Find(vm.InterviewerID);

                if (interviewer == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Record not found. Operation aborted";
                    return View(vm);
                }

                Interview interview = db.Interviews.Find(vm.InterviewID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Interview not found. Operation aborted";
                    return View(vm);
                }

                if (interview.InterviewStatus != "New")
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "You cannot modify this assignment!";
                    return View(vm);
                }

                if (vm.StartDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Assignment start date is required!";
                    return View(vm);
                }

                if (vm.SupplierID == 0 || vm.SupplierID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interviewer is required";
                    return View(vm);
                }

                interviewer.StartDate = vm.StartDate;
                interviewer.EndDate = vm.EndDate;
                interviewer.SupplierID = (int)vm.SupplierID;

                db.Entry(interviewer).State = EntityState.Modified;

                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }
                
                return RedirectToAction("InterviewerList", new { id = vm.InterviewID});
            }
            
            return View(vm);
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        

        [ValidateInput(false)]
        public ActionResult gvInterviewerPartial(int id)
        {
            var model = from m in db.Interviewers
                        where m.InterviewID == id
                        select m;
            ViewBag.InterviewID = id;
            return PartialView("_gvInterviewerPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvInterviewerPartialDelete(System.Int32 InterviewerID)
        {

            var model = db.Interviewers;

            var interviewID = 0;
            if (InterviewerID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.InterviewerID == InterviewerID);
                    if (item != null)
                    {
                        interviewID = item.InterviewID;
                        if (!ORSDataProvider.IsInterviewerInitiated(InterviewerID))
                        {
                            model.Remove(item);
                        }

                    }

                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = Utils.GetErrors(e);
                }
            }

            var model1 = from m in model
                         where m.InterviewID == interviewID
                         select m;
            ViewBag.InterviewID = interviewID;
            return PartialView("_gvInterviewerPartial", model1.ToList());
        }
        /// <summary>
        /// Displays scheduled interviews for a particular interviewer
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Interviewer_MySchedules")]
        public ActionResult MySchedules()
        {


            //this function is only available to a user who is logged in
            if (Session["CurrentUser"] == null)
            {
                Session["CurrentUser"] = SecurityDataProvider.GetCurrentUserName();
            }

            string userName = (string)Session["CurrentUser"];

            if (userName == null)
            {
                return HttpNotFound();
            }


            List<int> interviewerIDList = ORSDataProvider.GetInterviewerIDList(userName);
            

            var model = from m in db.Interviews
                        from n in db.InterviewSchedules
                        from p in db.Interviewers
                        from x in interviewerIDList
                        from s in db.Suppliers
                        from u in db.wzUsers
                        from c in db.Candidates
                        where p.InterviewerID == x
                        && m.InterviewID == n.InterviewID
                        && m.InterviewStatus == "Scheduled"
                        && m.InterviewID == p.InterviewID
                        && p.SupplierID == s.SupplierID
                        && n.CandidateID == c.CandidateID
                        && s.UserID == u.UserID && u.UserName == userName
                        && n.Status == "Initiated"
                        select new InterviewerScheduleVM
                        {
                            InterviewDate = (DateTime)n.InterviewDate,
                            InterviewID = m.InterviewID,
                            InterviewDescr = m.Description,
                            ApplicantName = c.FirstName + " " + c.Surname,
                            AppnID = 0,
                            StartTime = (DateTime)n.StartTime,
                            SupplierID = p.SupplierID,
                            Duration = n.Duration == null ? 0 : (int)n.Duration,
                            SupplierName = s.ContactName,
                            Username = s.Username,
                            Venue = n.Venue,
                            VacDescr = null,
                            VacRef = null,
                            VacID = m.VacID == null ? 0 : (int)m.VacID,
                            ScheduleID = n.ScheduleID
                        };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.UserName = userName;


            return View(model.ToList());
        }

        /// <summary>
        /// Displays all the schedules for the current users
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Interviewer_Schedules")]
        public ActionResult Schedules()
        {
            //var strUser = (string)Session["CurrentUser"];

            //the schedules displayed must be for the current

            var model = from m in db.Interviews
                        from n in db.InterviewSchedules
                        from p in db.Interviewers
                        from s in db.Suppliers
                        from k in db.Appns
                        from v in db.Vacs
                        where m.InterviewID == n.InterviewID && m.InterviewID == p.InterviewID && p.SupplierID == s.SupplierID
                        && n.AppnID == k.AppnID && v.VacID == k.VacID 
                        select new InterviewerScheduleVM
                        {
                            InterviewDate = (DateTime)n.InterviewDate,
                            InterviewID = m.InterviewID,
                            InterviewDescr = m.Description,
                            ApplicantName = k.FirstName + " " +k.Surname,
                            AppnID = (int)n.AppnID,
                            StartTime = (DateTime)n.StartTime,
                            SupplierID = p.SupplierID,
                            Duration = (int)n.Duration,
                            SupplierName = s.ContactName,
                            Username = s.Username,
                            Venue = n.Venue,
                            VacDescr = v.Description,
                            VacRef = v.VacRef,
                            VacID = k.VacID,
                            ScheduleID = n.ScheduleID
                        };

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            return View(model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvMySchedule1Partial()
        {
            //this function is only available to a user who is logged in
            if (Session["CurrentUser"] == null)
            {
                Session["CurrentUser"] = SecurityDataProvider.GetCurrentUserName();
            }

            string userName = (string)Session["CurrentUser"];

            if (userName == null)
            {
                return HttpNotFound();
            }

            var interviews = from m in db.Interviews
                            join n in db.Vacs on m.VacID equals n.VacID
                            into eVacs
                            from x in eVacs.DefaultIfEmpty()
                            select new
                            {
                                InterviewID = m.InterviewID,
                                InterviewStatus = m.InterviewStatus,
                                VacID = m.VacID,
                                Description = m.Description,
                                Type = m.Type,
                                SlotType = m.SlotType,
                                MinimumScore = m.MinimumScore,
                                ScoreTemplateID = m.ScoreTemplateID,
                                VacRef = x.VacRef,
                                VacDescr = x.Description
                            };

            //&& p.SupplierID == interviewerID
            var model = from m in interviews
                        from n in db.InterviewSchedules
                        from p in db.Interviewers
                        from s in db.Suppliers
                        from u in db.wzUsers
                        from h in db.ScoreSheets
                        from c in db.Candidates
                        where m.InterviewID == n.InterviewID 
                        && m.InterviewStatus == "Scheduled"
                        && m.InterviewID == p.InterviewID 
                        && p.SupplierID == s.SupplierID
                        && n.CandidateID == c.CandidateID
                        && s.UserID == u.UserID  && u.UserName == userName
                        && n.Status == "Initiated"
                        && h.ScheduleID == n.ScheduleID
                        && h.InterviewerID == p.InterviewerID
                        select new InterviewerScheduleVM
                        {
                            InterviewDate = (DateTime)n.InterviewDate,
                            InterviewID = m.InterviewID,
                            InterviewDescr = m.Description,
                            ApplicantName = c.FirstName + " " + c.Surname,
                            AppnID = n.AppnID == null? 0 : (int)n.AppnID,
                            StartTime = (DateTime)n.StartTime,
                            SupplierID = p.SupplierID,
                            Duration = n.Duration == null? 0 : (int)n.Duration,
                            SupplierName = s.ContactName,
                            Username = s.Username,
                            Venue = n.Venue,
                            VacDescr = m.VacDescr,
                            VacRef = m.VacRef,
                            VacID = m.VacID == null? 0 : (int)m.VacID,
                            ScheduleID = n.ScheduleID,
                            Status = h.Status
                        };
            return PartialView("_gvMySchedule1Partial", model.ToList());
        }

        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvSchedule1Partial()
        {
            //var model = db1.InterviewSchedules;
            var model = from m in db.Interviews
                        from n in db.InterviewSchedules
                        from p in db.Interviewers
                        from s in db.Suppliers
                        from k in db.Appns
                        from v in db.Vacs
                        where m.InterviewID == n.InterviewID && m.InterviewID == p.InterviewID && p.SupplierID == s.SupplierID
                        && n.AppnID == k.AppnID && v.VacID == k.VacID
                        select new InterviewerScheduleVM
                        {
                            InterviewDate = (DateTime)n.InterviewDate,
                            InterviewID = m.InterviewID,
                            InterviewDescr = m.Description,
                            ApplicantName = k.FirstName + " " + k.Surname,
                            AppnID = (int)n.AppnID,
                            StartTime = (DateTime)n.StartTime,
                            SupplierID = p.SupplierID,
                            Duration = (int)n.Duration,
                            SupplierName = s.ContactName,
                            Username = s.Username,
                            Venue = n.Venue,
                            VacDescr = v.Description,
                            VacRef = v.VacRef,
                            VacID = k.VacID,
                            ScheduleID = n.ScheduleID
                        };
            return PartialView("_gvSchedule1Partial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvSchedule1PartialAddNew(ORS.Models.InterviewSchedule item)
        {
            var model = db.InterviewSchedules;
            if (ModelState.IsValid)
            {
                try
                {
                    model.Add(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("_gvSchedule1Partial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvSchedule1PartialUpdate(ORS.Models.InterviewSchedule item)
        {
            var model = db.InterviewSchedules;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.ScheduleID == item.ScheduleID);
                    if (modelItem != null)
                    {
                        this.UpdateModel(modelItem);
                        db.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("_gvSchedule1Partial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvSchedule1PartialDelete(System.Int32 ScheduleID)
        {
            var model = db.InterviewSchedules;
            if (ScheduleID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.ScheduleID == ScheduleID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvSchedule1Partial", model.ToList());
        }



        /// <summary>
        /// Opens a form to capture scores for a particular schedule
        /// </summary>
        /// <param name="id">ScheduleID</param>
        /// <returns></returns>
        [CustomAuthorize("Interviewer_Assess")]
        public ActionResult Assess(int id)
        {
            InterviewSchedule schedule = db.InterviewSchedules.FirstOrDefault(it => it.ScheduleID == id);

            if (schedule == null)
            {
                return HttpNotFound();
            }
            int interviewID = schedule.InterviewID;
            //get the current user. assessment is done by the current user
            string userName = (string)Session["CurrentUser"];
            int interviewerID = ORSDataProvider.GetInterviewerID(userName, interviewID);

            //check if interviewer is active 
            if (!ORSDataProvider.IsInterviewerActive(interviewerID))
            {
                //open error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "The interviewer assignment expired! Please renew to continue",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "MySchedules",
                    ControllerName2 = "Interviewer",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Assessment Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            int planID = ORSDataProvider.GetPlanID(interviewID);
            List<int> applicants = ORSDataProvider.ListPlanApplicants(planID);

            //interviewerID = 1;

            ScoreSheet ss = db.ScoreSheets.FirstOrDefault(it => it.InterviewerID == interviewerID && it.ScheduleID == id);
            if (ss == null)
            {
                return HttpNotFound();
            }
            //get the interview schedule
            var model = (from m in db.InterviewSchedules
                        from p in applicants
                        where m.CandidateID == p && m.ScheduleID == id
                        select new
                        {
                            ApplicantIndex = m.CandidateID.ToString()
                        }).FirstOrDefault();

            if (model == null)
            {
                return HttpNotFound();
            }

            ScoreSheetVM vm = new ScoreSheetVM
            {
                SheetID =  ss.SheetID,
                InterviewerID = ss.InterviewerID,
                ScheduleID = ss.ScheduleID,
                ApplicantIndex = model.ApplicantIndex,
                ShowSectionA = ss.ShowSectionA,
                ShowSectionB = ss.ShowSectionB,
                ShowSectionC = ss.ShowSectionC,
                ShowSectionD = ss.ShowSectionD,
                ShowSectionE = ss.ShowSectionE,
                ShowSectionF = ss.ShowSectionF,
                ShowSectionG = ss.ShowSectionG,
                SectionADesc = ss.SectionADesc,
                SectionAMax = ss.SectionAMax,
                SectionAScore = ss.SectionAScore,
                SectionBDesc = ss.SectionBDesc,
                SectionBMax = ss.SectionBMax,
                SectionBScore = ss.SectionBScore,
                SectionCDesc = ss.SectionCDesc,
                SectionCMax = ss.SectionCMax,
                SectionCScore = ss.SectionCScore,
                SectionDDesc = ss.SectionDDesc,
                SectionDMax = ss.SectionDMax,
                SectionDScore = ss.SectionDScore,
                SectionEDesc = ss.SectionEDesc,
                SectionEMax = ss.SectionEMax,
                SectionEScore = ss.SectionEScore,
                SectionFDesc = ss.SectionFDesc,
                SectionFMax = ss.SectionFMax,
                SectionFScore = ss.SectionFScore,
                SectionGDesc = ss.SectionGDesc,
                SectionGMax = ss.SectionGMax,
                SectionGScore = ss.SectionGScore,

                ShowSectionA1 = ss.ShowSectionA1,
                ShowSectionA2 = ss.ShowSectionA2,
                ShowSectionA3 = ss.ShowSectionA3,
                ShowSectionA4 = ss.ShowSectionA4,
                ShowSectionA5 = ss.ShowSectionA5,

                ShowSectionB1 = ss.ShowSectionB1,
                ShowSectionB2 = ss.ShowSectionB2,
                ShowSectionB3 = ss.ShowSectionB3,
                ShowSectionB4 = ss.ShowSectionB4,
                ShowSectionB5 = ss.ShowSectionB5,

                ShowSectionC1 = ss.ShowSectionC1,
                ShowSectionC2 = ss.ShowSectionC2,
                ShowSectionC3 = ss.ShowSectionC3,
                ShowSectionC4 = ss.ShowSectionC4,
                ShowSectionC5 = ss.ShowSectionC5,

                ShowSectionD1 = ss.ShowSectionD1,
                ShowSectionD2 = ss.ShowSectionD2,
                ShowSectionD3 = ss.ShowSectionD3,
                ShowSectionD4 = ss.ShowSectionD4,
                ShowSectionD5 = ss.ShowSectionD5,

                ShowSectionE1 = ss.ShowSectionE1,
                ShowSectionE2 = ss.ShowSectionE2,
                ShowSectionE3 = ss.ShowSectionE3,
                ShowSectionE4 = ss.ShowSectionE4,
                ShowSectionE5 = ss.ShowSectionE5,

                ShowSectionF1 = ss.ShowSectionF1,
                ShowSectionF2 = ss.ShowSectionF2,
                ShowSectionF3 = ss.ShowSectionF3,
                ShowSectionF4 = ss.ShowSectionF4,
                ShowSectionF5 = ss.ShowSectionF5,

                ShowSectionG1 = ss.ShowSectionG1,
                ShowSectionG2 = ss.ShowSectionG2,
                ShowSectionG3 = ss.ShowSectionG3,
                ShowSectionG4 = ss.ShowSectionG4,
                ShowSectionG5 = ss.ShowSectionG5,

                SectionA1Desc = ss.SectionA1Desc,
                SectionA2Desc = ss.SectionA2Desc,
                SectionA3Desc = ss.SectionA3Desc,
                SectionA4Desc = ss.SectionA4Desc,
                SectionA5Desc = ss.SectionA5Desc,

                SectionB1Desc = ss.SectionB1Desc,
                SectionB2Desc = ss.SectionB2Desc,
                SectionB3Desc = ss.SectionB3Desc,
                SectionB4Desc = ss.SectionB4Desc,
                SectionB5Desc = ss.SectionB5Desc,

                SectionC1Desc = ss.SectionC1Desc,
                SectionC2Desc = ss.SectionC2Desc,
                SectionC3Desc = ss.SectionC3Desc,
                SectionC4Desc = ss.SectionC4Desc,
                SectionC5Desc = ss.SectionC5Desc,

                SectionD1Desc = ss.SectionD1Desc,
                SectionD2Desc = ss.SectionD2Desc,
                SectionD3Desc = ss.SectionD3Desc,
                SectionD4Desc = ss.SectionD4Desc,
                SectionD5Desc = ss.SectionD5Desc,

                SectionE1Desc = ss.SectionE1Desc,
                SectionE2Desc = ss.SectionE2Desc,
                SectionE3Desc = ss.SectionE3Desc,
                SectionE4Desc = ss.SectionE4Desc,
                SectionE5Desc = ss.SectionE5Desc,

                SectionF1Desc = ss.SectionF1Desc,
                SectionF2Desc = ss.SectionF2Desc,
                SectionF3Desc = ss.SectionF3Desc,
                SectionF4Desc = ss.SectionF4Desc,
                SectionF5Desc = ss.SectionF5Desc,

                SectionG1Desc = ss.SectionG1Desc,
                SectionG2Desc = ss.SectionG2Desc,
                SectionG3Desc = ss.SectionG3Desc,
                SectionG4Desc = ss.SectionG4Desc,
                SectionG5Desc = ss.SectionG5Desc,

                SectionA1Max = ss.SectionA1Max,
                SectionA2Max = ss.SectionA2Max,
                SectionA3Max = ss.SectionA3Max,
                SectionA4Max = ss.SectionA4Max,
                SectionA5Max = ss.SectionA5Max,

                SectionB1Max = ss.SectionB1Max,
                SectionB2Max = ss.SectionB2Max,
                SectionB3Max = ss.SectionB3Max,
                SectionB4Max = ss.SectionB4Max,
                SectionB5Max = ss.SectionB5Max,

                SectionC1Max = ss.SectionC1Max,
                SectionC2Max = ss.SectionC2Max,
                SectionC3Max = ss.SectionC3Max,
                SectionC4Max = ss.SectionC4Max,
                SectionC5Max = ss.SectionC5Max,

                SectionD1Max = ss.SectionD1Max,
                SectionD2Max = ss.SectionD2Max,
                SectionD3Max = ss.SectionD3Max,
                SectionD4Max = ss.SectionD4Max,
                SectionD5Max = ss.SectionD5Max,

                SectionE1Max = ss.SectionE1Max,
                SectionE2Max = ss.SectionE2Max,
                SectionE3Max = ss.SectionE3Max,
                SectionE4Max = ss.SectionE4Max,
                SectionE5Max = ss.SectionE5Max,

                SectionF1Max = ss.SectionF1Max,
                SectionF2Max = ss.SectionF2Max,
                SectionF3Max = ss.SectionF3Max,
                SectionF4Max = ss.SectionF4Max,
                SectionF5Max = ss.SectionF5Max,

                SectionG1Max = ss.SectionG1Max,
                SectionG2Max = ss.SectionG2Max,
                SectionG3Max = ss.SectionG3Max,
                SectionG4Max = ss.SectionG4Max,
                SectionG5Max = ss.SectionG5Max,

                SectionA1Score = ss.SectionA1Score,
                SectionA2Score = ss.SectionA2Score,
                SectionA3Score = ss.SectionA3Score,
                SectionA4Score = ss.SectionA4Score,
                SectionA5Score = ss.SectionA5Score,

                SectionB1Score = ss.SectionB1Score,
                SectionB2Score = ss.SectionB2Score,
                SectionB3Score = ss.SectionB3Score,
                SectionB4Score = ss.SectionB4Score,
                SectionB5Score = ss.SectionB5Score,

                SectionC1Score = ss.SectionC1Score,
                SectionC2Score = ss.SectionC2Score,
                SectionC3Score = ss.SectionC3Score,
                SectionC4Score = ss.SectionC4Score,
                SectionC5Score = ss.SectionC5Score,

                SectionD1Score = ss.SectionD1Score,
                SectionD2Score = ss.SectionD2Score,
                SectionD3Score = ss.SectionD3Score,
                SectionD4Score = ss.SectionD4Score,
                SectionD5Score = ss.SectionD5Score,

                SectionE1Score = ss.SectionE1Score,
                SectionE2Score = ss.SectionE2Score,
                SectionE3Score = ss.SectionE3Score,
                SectionE4Score = ss.SectionE4Score,
                SectionE5Score = ss.SectionE5Score,

                SectionF1Score = ss.SectionF1Score,
                SectionF2Score = ss.SectionF2Score,
                SectionF3Score = ss.SectionF3Score,
                SectionF4Score = ss.SectionF4Score,
                SectionF5Score = ss.SectionF5Score,

                SectionG1Score = ss.SectionG1Score,
                SectionG2Score = ss.SectionG2Score,
                SectionG3Score = ss.SectionG3Score,
                SectionG4Score = ss.SectionG4Score,
                SectionG5Score = ss.SectionG5Score,



                Status = ss.Status,
                PercentageScore = ss.PercentageScore,
                TotalMaxScore = ss.TotalMaxScore,
                TotalScore = ss.TotalScore


            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Assess(ScoreSheetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                ScoreSheet ss = db.ScoreSheets.FirstOrDefault(it => it.SheetID == vm.SheetID);
                if (ss == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Selected sheet not found. Operation aborted";
                    return View(vm);
                }

                ss.SectionAScore = vm.SectionAScore == null ? 0 : vm.SectionAScore;
                ss.SectionBScore = vm.SectionBScore == null ? 0 : vm.SectionBScore;
                ss.SectionCScore = vm.SectionCScore == null ? 0 : vm.SectionCScore;
                ss.SectionDScore = vm.SectionDScore == null ? 0 : vm.SectionDScore;
                ss.SectionEScore = vm.SectionEScore == null ? 0 : vm.SectionEScore;
                ss.SectionFScore = vm.SectionFScore == null ? 0 : vm.SectionFScore;
                ss.SectionGScore = vm.SectionGScore == null ? 0 : vm.SectionGScore;

                ss.SectionA1Score = vm.SectionA1Score == null ? 0 : vm.SectionA1Score;
                ss.SectionA2Score = vm.SectionA2Score == null ? 0 : vm.SectionA2Score;
                ss.SectionA3Score = vm.SectionA3Score == null ? 0 : vm.SectionA3Score;
                ss.SectionA4Score = vm.SectionA4Score == null ? 0 : vm.SectionA4Score;
                ss.SectionA5Score = vm.SectionA5Score == null ? 0 : vm.SectionA5Score;

                ss.SectionB1Score = vm.SectionB1Score == null ? 0 : vm.SectionB1Score;
                ss.SectionB2Score = vm.SectionB2Score == null ? 0 : vm.SectionB2Score;
                ss.SectionB3Score = vm.SectionB3Score == null ? 0 : vm.SectionB3Score;
                ss.SectionB4Score = vm.SectionB4Score == null ? 0 : vm.SectionB4Score;
                ss.SectionB5Score = vm.SectionB5Score == null ? 0 : vm.SectionB5Score;

                ss.SectionC1Score = vm.SectionC1Score == null ? 0 : vm.SectionC1Score;
                ss.SectionC2Score = vm.SectionC2Score == null ? 0 : vm.SectionC2Score;
                ss.SectionC3Score = vm.SectionC3Score == null ? 0 : vm.SectionC3Score;
                ss.SectionC4Score = vm.SectionC4Score == null ? 0 : vm.SectionC4Score;
                ss.SectionC5Score = vm.SectionC5Score == null ? 0 : vm.SectionC5Score;

                ss.SectionD1Score = vm.SectionD1Score == null ? 0 : vm.SectionD1Score;
                ss.SectionD2Score = vm.SectionD2Score == null ? 0 : vm.SectionD2Score;
                ss.SectionD3Score = vm.SectionD3Score == null ? 0 : vm.SectionD3Score;
                ss.SectionD4Score = vm.SectionD4Score == null ? 0 : vm.SectionD4Score;
                ss.SectionD5Score = vm.SectionD5Score == null ? 0 : vm.SectionD5Score;

                ss.SectionE1Score = vm.SectionE1Score == null ? 0 : vm.SectionE1Score;
                ss.SectionE2Score = vm.SectionE2Score == null ? 0 : vm.SectionE2Score;
                ss.SectionE3Score = vm.SectionE3Score == null ? 0 : vm.SectionE3Score;
                ss.SectionE4Score = vm.SectionE4Score == null ? 0 : vm.SectionE4Score;
                ss.SectionE5Score = vm.SectionE5Score == null ? 0 : vm.SectionE5Score;

                ss.SectionF1Score = vm.SectionF1Score == null ? 0 : vm.SectionF1Score;
                ss.SectionF2Score = vm.SectionF2Score == null ? 0 : vm.SectionF2Score;
                ss.SectionF3Score = vm.SectionF3Score == null ? 0 : vm.SectionF3Score;
                ss.SectionF4Score = vm.SectionF4Score == null ? 0 : vm.SectionF4Score;
                ss.SectionF5Score = vm.SectionF5Score == null ? 0 : vm.SectionF5Score;

                ss.SectionG1Score = vm.SectionG1Score == null ? 0 : vm.SectionG1Score;
                ss.SectionG2Score = vm.SectionG2Score == null ? 0 : vm.SectionG2Score;
                ss.SectionG3Score = vm.SectionG3Score == null ? 0 : vm.SectionG3Score;
                ss.SectionG4Score = vm.SectionG4Score == null ? 0 : vm.SectionG4Score;
                ss.SectionG5Score = vm.SectionG5Score == null ? 0 : vm.SectionG5Score;




                ss.TotalScore = ss.SectionAScore + ss.SectionBScore + ss.SectionCScore + ss.SectionDScore
                    + ss.SectionEScore + ss.SectionEScore + ss.SectionFScore + ss.SectionGScore;
                if (ss.TotalMaxScore == 0 || ss.TotalMaxScore == null)
                {
                    ss.PercentageScore = 0;
                }
                else
                {
                    ss.PercentageScore = (ss.TotalScore / ss.TotalMaxScore)*100;
                }

                //check for how to fill in status. if there is a specified pass mark then use it to auto select the status
                //if there is no pass mark then selection can be by overall assessment
                /*
                if (ORSDataProvider.GetInterviewPassMark(vm.InterviewID) > 0)
                {
                    if (ss.PercentageScore >= ORSDataProvider.GetInterviewPassMark(vm.InterviewID))
                    {
                        ss.Status = "Pass";
                    }
                    else
                    {
                        ss.Status = "Fail";
                    }
                }
                */
                //check if already submitted
                if (vm.Status != "Submitted")
                {
                    if (vm.SubmitForm)
                    {
                        ss.Status = "Submitted";
                    }
                    else
                    {
                        ss.Status = "Draft";
                    }


                    db.Entry(ss).State = EntityState.Modified;
                    try
                    {
                        db.SaveChanges();
                        //CompleteAssessment(ss.ScheduleID);

                        //create notification
                        Notification notfn = new Notification
                        {
                            Username = ORSDataProvider.GetScheduledAdmin(ss.ScheduleID),
                            MessageType = "Interview",
                            Message = "Interviewer: " + ORSDataProvider.GetInterviewerUsername(ss.InterviewerID) + " has submitted an assessment!",
                            Subject = "Assessment Submission",
                            CreateDate = DateTime.Now,
                            NotificationDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"],
                            Status = "Active"
                        };
                        db.Notifications.Add(notfn);
                        db.SaveChanges();

                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = e.Message;
                        return View();
                    }
                }
                

                //check if all
                return RedirectToAction("MySchedules");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        
        public void CompleteAssessment(int scheduleID)
        {
            var model = (from m in db.ScoreSheets
                         where m.ScheduleID == scheduleID && m.Status != "Submitted"
                         select m).ToList();
            if (model.Count() > 0)  //there are existing uncompleted assessments
            {
                return;
            }

            //all sheets have been scored so update the status of the schedule
            InterviewSchedule schedule = db.InterviewSchedules.FirstOrDefault(it => it.ScheduleID == scheduleID);
            if (schedule != null)
            {
                schedule.Status = "Assessed";
                db.Entry(schedule).State = EntityState.Modified;
                db.SaveChanges();
            }
        }


        /// <summary>
        /// Displays scores for the current interviewer. the InterviewID is required
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("Interviewer_MyScores")]
        public ActionResult MyScores(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "MyScores" });
            }

            Session["InterviewID"] = id;
            //this function is only available to a user who is logged in
            if (Session["CurrentUser"] == null)
            {
                Session["CurrentUser"] = SecurityDataProvider.GetCurrentUserName();
            }

            string userName = (string)Session["CurrentUser"];

            if (userName == null)
            {
                return HttpNotFound();
            }

            int interviewerID = ORSDataProvider.GetInterviewerID(userName, (int)id);

            var model = from n in db.InterviewSchedules
                        from m in db.ScoreSheets
                        where m.InterviewerID == interviewerID && n.ScheduleID == m.ScheduleID 
                        select new ScoreSheetVM
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            InterviewID = n.InterviewID,
                            AppnID = n.AppnID == null ? 0 : (int)n.AppnID,
                            CandidateID = n.CandidateID,
                            SectionAScore = m.SectionAScore,
                            SectionBScore = m.SectionBScore,
                            SectionCScore = m.SectionCScore,
                            SectionDScore = m.SectionDScore,
                            SectionEScore = m.SectionEScore,
                            SectionFScore = m.SectionFScore,
                            SectionGScore = m.SectionGScore,
                            TotalMaxScore = m.TotalMaxScore,
                            TotalScore = m.TotalScore,
                            PercentageScore = m.PercentageScore,
                            Status = m.Status
                        };

            //Session["TemplateID"] = ORSDataProvider.GetInterviewTemplateID(interviewerID);
            //ORSDataProvider.GTemplateID = ORSDataProvider.GetInterviewTemplateID(interviewerID);
            Session["TemplateID"] = ORSDataProvider.GetInterviewTemplateID((int)id);
            ORSDataProvider.GTemplateID = ORSDataProvider.GetInterviewTemplateID((int)id);
            ORSDataProvider.GInterviewID = (int)id;

            ViewBag.InterviewName = ORSDataProvider.GetInterviewName((int)id);
            return View(model.ToList());
        }


        /// <summary>
        /// Lists a specified interview's scores
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("Interviewer_Scores")]
        public ActionResult Scores(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Scores" });
            }


            /*
            var model = from n in db.InterviewSchedules
                        from m in db.ScoreSheets
                        where n.InterviewID == id && n.ScheduleID == m.ScheduleID
                        select new ScoreSheetVM
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            InterviewID = n.InterviewID,
                            AppnID = n.AppnID == null? 0 : (int)n.AppnID,
                            CandidateID = n.CandidateID,
                            SectionAScore = m.SectionAScore,
                            SectionBScore = m.SectionBScore,
                            SectionCScore = m.SectionCScore,
                            SectionDScore = m.SectionDScore,
                            SectionEScore = m.SectionEScore,
                            SectionFScore = m.SectionFScore,
                            SectionGScore = m.SectionGScore,
                            TotalMaxScore = m.TotalMaxScore,
                            TotalScore = m.TotalScore,
                            PercentageScore = m.PercentageScore,
                            Status = m.Status
                        };
            */
            Session["TemplateID"] = ORSDataProvider.GetInterviewTemplateID((int)id);
            ORSDataProvider.GTemplateID = ORSDataProvider.GetInterviewTemplateID((int)id);
            ViewBag.InterviewID = id;
            return View();
        }

        public ActionResult Tester(string id)
        {
            ViewBag.Message = id;
            return View();
        }



        //ORS.Models.BORDBEntities db2 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvScoresPartial(int? id)
        {

            if (id == null)
                id = 0;
            //var model = db.ScoreSheets;
            
            var model = from n in db.InterviewSchedules 
                        from m in db.ScoreSheets
                        where n.InterviewID == id && n.ScheduleID == m.ScheduleID 
                        select new ScoreSheetVM
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            InterviewID = n.InterviewID,
                            AppnID = n.AppnID == null ? 0 : (int)n.AppnID,
                            CandidateID = n.CandidateID,
                            SectionAScore = m.SectionAScore,
                            SectionBScore = m.SectionBScore,
                            SectionCScore = m.SectionCScore,
                            SectionDScore = m.SectionDScore,
                            SectionEScore = m.SectionEScore,
                            SectionFScore = m.SectionFScore,
                            SectionGScore = m.SectionGScore,
                            TotalMaxScore = m.TotalMaxScore,
                            TotalScore = m.TotalScore,
                            PercentageScore = m.PercentageScore,
                            Status = m.Status
                  
                        };
            
            string userName = (string)Session["CurrentUser"];
            
            return PartialView("_gvScoresPartial", model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvMyScoresPartial()
        {
            int interviewID = 0;
            if (Session["InterviewID"] != null)
            {
                interviewID = (int)Session["InterviewID"];
            }

            //this function is only available to a user who is logged in
            if (Session["CurrentUser"] == null)
            {
                Session["CurrentUser"] = SecurityDataProvider.GetCurrentUserName();
            }

            string userName = (string)Session["CurrentUser"];

            if (userName == null)
            {
                return HttpNotFound();
            }

            int interviewerID = ORSDataProvider.GetInterviewerID(userName, interviewID);


            //var model = db.ScoreSheets;
            

            var model = from n in db.InterviewSchedules
                        from m in db.ScoreSheets
                        where m.InterviewerID == interviewerID && n.ScheduleID == m.ScheduleID
                        select new ScoreSheetVM
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            InterviewID = n.InterviewID,
                            AppnID = n.AppnID == null ? 0 : (int)n.AppnID,
                            CandidateID = n.CandidateID,
                            SectionAScore = m.SectionAScore,
                            SectionBScore = m.SectionBScore,
                            SectionCScore = m.SectionCScore,
                            SectionDScore = m.SectionDScore,
                            SectionEScore = m.SectionEScore,
                            SectionFScore = m.SectionFScore,
                            SectionGScore = m.SectionGScore,
                            TotalMaxScore = m.TotalMaxScore,
                            TotalScore = m.TotalScore,
                            PercentageScore = m.PercentageScore,
                            Status = m.Status
                        };

            /*

            var model = from n in db.InterviewSchedules
                        from m in db.ScoreSheets
                        from s in db.Suppliers
                        from u in db.wzUsers
                        from i in db.Interviewers
                        where m.InterviewerID == i.InterviewerID && n.ScheduleID == m.ScheduleID &&
                         s.UserID == u.UserID && u.UserName == userName && i.SupplierID == s.SupplierID
                        select new
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            InterviewID = n.InterviewID,
                            AppnID = n.AppnID == null ? 0 : (int)n.AppnID,
                            CandidateID = n.CandidateID,
                            SectionAScore = m.SectionAScore,
                            SectionBScore = m.SectionBScore,
                            SectionCScore = m.SectionCScore,
                            SectionDScore = m.SectionDScore,
                            SectionEScore = m.SectionEScore,
                            SectionFScore = m.SectionFScore,
                            SectionGScore = m.SectionGScore,
                            TotalMaxScore = m.TotalMaxScore,
                            TotalScore = m.TotalScore,
                            PercentageScore = m.PercentageScore,
                            Status = m.Status
                        };

                        */

            return PartialView("_gvMyScoresPartial", model.ToList());
        }

        /// <summary>
        /// Submits all existing draft scoresheets for the selected interview
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        public ActionResult SubmitAll(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            Interview interview = db.Interviews.Find(id);
            if (interview == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "The requested interview task was not found!";
                return View();
            }

            var model = (from m in db.InterviewSchedules
                                         where m.InterviewID == id && m.ScheduleStatus == "Initiated"
                                         select m).ToList();
            string msg = "";

            for (int i = 0; i < model.Count(); i++)
            {
                int scheduleID = model[i].ScheduleID;
                InterviewSchedule schedule = db.InterviewSchedules.FirstOrDefault(it => it.ScheduleID == scheduleID);

                if (schedule == null)
                {
                    if (msg.Length == 0)
                    {
                        msg = "Schedule ID " + scheduleID.ToString() + " not found! ";
                    }
                    else
                    {
                        msg = msg + " - schedule ID " + scheduleID.ToString() + " not found! ";
                    }
                    continue;
                }
                int interviewID = id;
                //get the current user. assessment is done by the current user
                string userName = (string)Session["CurrentUser"];
                int interviewerID = ORSDataProvider.GetInterviewerID(userName, interviewID);

                //check if interviewer is active 
                if (!ORSDataProvider.IsInterviewerActive(interviewerID))
                {
                    //open error
                    ErrorVM e = new ErrorVM
                    {

                        ErrorMessage = "The interviewer assignment expired! Please renew to continue",
                        LinkText1 = "Home",
                        ActionName1 = "Index",
                        ControllerName1 = "Home",
                        ObjectRouteValues1 = new { },
                        LinkText2 = "Back",
                        ActionName2 = "MySchedules",
                        ControllerName2 = "Interviewer",
                        ObjectRouteValues2 = new { },
                        Prompt = "The operation is aborted",
                        Title = "Assessment Error",
                        ErrorID = 1

                    };
                    TempData["ErrorObject"] = e;
                    return RedirectToAction("ShowError", "Error", new { });
                }

                //get the scoresheet
                ScoreSheet ss = db.ScoreSheets.FirstOrDefault(it => it.InterviewerID == interviewerID && it.ScheduleID == id && it.Status == "Draft");
                if (ss == null)
                {
                    msg = msg + " score sheet for interviewer " + interviewerID.ToString() + " was not found!";
                    continue;
                }

                ss.Status = "Submitted";

                db.Entry(ss).State = EntityState.Modified;
                db.SaveChanges();

            }

            if (msg.Length > 0)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There some errors during the submission! Errors: " + msg;
            }


            return View();
        }

        public ActionResult Complete(int id)
        {
            InterviewSchedule schedule = db.InterviewSchedules.FirstOrDefault(it => it.ScheduleID == id);
            if (schedule == null)
            {
                return HttpNotFound();
            }
            CompleteAssessment(id);
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "Assessment completed. The item will be removed from your schedule list!";
            return View();
        }


        public ActionResult CompleteAll(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Complete All" });
            }

            InterviewerVM vm = new InterviewerVM
            {
                InterviewID = (int)id
            };

            InterviewSchedule schedule = db.InterviewSchedules.FirstOrDefault(it => it.InterviewID == id);
            var model = (from m in db.InterviewSchedules
                        where m.InterviewID == id
                        select m).ToList();

            for (int i = 0; i < model.Count(); i++)
            {
                int scheduleID = model[i].ScheduleID;
                CompleteAssessment(scheduleID);
            }
            
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "Assessments were completed for the selected task!";
            return View();
        }
        #endregion General

        #region Score Sheets

        /// <summary>
        /// Used to download scores for a specified interview for the current interviewer to an Excel file
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("Interviewer_DownloadScores")]
        public ActionResult DownloadScores(int id)
        {
            //int interviewID = id;
            string userName = (string)Session["CurrentUser"];
            List<int> interviewerIDList = ORSDataProvider.GetInterviewerIDList(userName);
            var model = from m in db.ScoreSheets
                        from n in db.InterviewSchedules
                        from x in interviewerIDList
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == id && m.InterviewerID == x 
                        select new ScoreSheetExportVM
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            CandidateID = n.CandidateID,
                            InterviewID = id,
                            SectionA = m.SectionAScore,
                            SectionB = m.SectionBScore,
                            SectionC = m.SectionCScore,
                            SectionD = m.SectionDScore,
                            SectionE = m.SectionEScore,
                            SectionF = m.SectionFScore,
                            SectionG = m.SectionGScore,
                            SectionTotal = m.TotalScore
                        };

            ViewBag.InterviewID = id;
            Session["InterviewID"] = id;

            Session["TemplateID"] = ORSDataProvider.GetInterviewTemplateID((int)id);
            ORSDataProvider.GTemplateID = ORSDataProvider.GetInterviewTemplateID((int)id);
            return View(model.ToList());

        }

        [ValidateInput(false)]
        public ActionResult gvDownloadScoresPartial()
        {
            
            int id = 0;
            if (Session["InterviewID"] != null)
            {
                id = (int)Session["InterviewID"];
            }
            
            string userName = (string)Session["CurrentUser"];
            List<int> interviewerIDList = ORSDataProvider.GetInterviewerIDList(userName);
            var model = from m in db.ScoreSheets
                        from n in db.InterviewSchedules
                        from c in db.Candidates
                        from x in interviewerIDList
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == id && m.InterviewerID == x && n.CandidateID == c.CandidateID
                        select new ScoreSheetExportVM
                        {
                            SheetID = m.SheetID,
                            ScheduleID = m.ScheduleID,
                            InterviewerID = m.InterviewerID,
                            CandidateID = n.CandidateID,
                            ApplicantName = c.FirstName + " " + c.Surname,
                            InterviewID = id,
                            SectionA = m.SectionAScore,
                            SectionB = m.SectionBScore,
                            SectionC = m.SectionCScore,
                            SectionD = m.SectionDScore,
                            SectionE = m.SectionEScore,
                            SectionF = m.SectionFScore,
                            SectionG = m.SectionGScore,
                            SectionTotal = m.TotalScore
                        };


            return PartialView("_gvDownloadScoresPartial", model.ToList());
        }

        [CustomAuthorize("Interviewer_UploadScores")]
        public ActionResult UploadScores()
        {
            return View();
        }

        #endregion Score Sheets

        #region Upload Control

        public ActionResult UploadControlUpload()
        {
            string[] errors;


            UploadedFile[] files = UploadControlExtension.GetUploadedFiles("UploadControl",
                InterviewerControllerScoresUploadSettings.UploadValidationSettings, out errors, (s, e) => { },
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
                    string resultFilePath = "~/Content/" + files[i].FileName;
                    string savePath = System.Web.HttpContext.Current.Request.MapPath(resultFilePath);
                    files[i].SaveAs(savePath);

                    string file = string.Format("{0} --- {1}KB)", files[i].FileName, files[i].ContentLength / 1024);
                    string url = ((IUrlResolutionService)sender).ResolveClientUrl(resultFilePath);

                    e.CallbackData += file + "|" + url + "|";

                    FileInfo fInfo = new FileInfo(files[i].FileName);

                    //write code to process file and save contents in db
                    ReadExcelFile(savePath);
                }
            }
            

        }

        public void ReadExcelFile(string filepath)
        {
            //List<double> finalScores = new List<double>();
            //string testingExcel = path;
            Application xlApp = new Application();
            Workbook xlWorkbook = xlApp.Workbooks.Open(filepath, Type.Missing, true);
            _Worksheet xlWorksheet = (_Worksheet)xlWorkbook.Sheets[1];
            Range xlRange = xlWorksheet.UsedRange;
            int currentRow = 0;
            int colCount = 0;
            foreach (Range r in xlRange.Rows)
            {
                //skip heading row
                if (currentRow != 0)
                {
                    int currentColumn = 0;
                    int sheetID = 0;
                    int scheduleID = 0;
                    int candidateID = 0;
                    decimal? secA = null;
                    decimal? secB = null;
                    decimal? secC = null;
                    decimal? secD = null;
                    decimal? secE = null;
                    decimal? secF = null;
                    decimal? secG = null;
                    decimal? total = null;
                    foreach (Range c in r.Cells)
                    {
                        Console.WriteLine("Address: " + c.Address + " - Value: " + c.Value);

                        currentColumn++;
                        if (currentColumn < colCount)
                        {
                            switch (currentColumn)
                            {
                                case 1: //get SheetID
                                    sheetID = (int)c.Value;
                                    break;
                                case 2:
                                    scheduleID = (int)c.Value;
                                    break;
                                case 3: //get SheetID
                                    candidateID = (int)c.Value;
                                    break;
                                case 4:
                                    secA = (decimal?)c.Value;
                                    break;
                                case 5: //get SheetID
                                    secB = (decimal?)c.Value;
                                    break;
                                case 6:
                                    secC = (decimal?)c.Value;
                                    break;
                                case 7: //get SheetID
                                    secD = (decimal?)c.Value;
                                    break;
                                case 8:
                                    secE = (decimal?)c.Value;
                                    break;
                                case 9:
                                    secF = (decimal?)c.Value;
                                    break;
                                case 10: //get SheetID
                                    secG = (decimal?)c.Value;
                                    break;
                                
                            }
                        }
                        else
                        {
                            total = (decimal?)c.Value;
                            //finalScores.Add((double)c.Value);

                        }
                        
                    }

                    //update the scoresheet
                    ScoreSheet score = db.ScoreSheets.FirstOrDefault(it => it.SheetID == sheetID && it.ScheduleID == scheduleID);
                    if (score != null)
                    {
                        score.SectionAScore = secA;
                        score.SectionBScore = secB;
                        score.SectionCScore = secC;
                        score.SectionDScore = secD;
                        score.SectionEScore = secE;
                        score.SectionFScore = secF;
                        score.SectionGScore = secG;
                        score.TotalScore = total;
                        if (score.TotalMaxScore != 0)
                        score.PercentageScore = (total / score.TotalMaxScore) * 100;

                        score.LastUpdateDate = DateTime.Now;
                        score.LastUpdatedBy = (string)Session["CurrentUser"];

                        score.Status = "Draft";

                        db.Entry(score).State = EntityState.Modified;

                        try
                        {
                            db.SaveChanges();
                            //CompleteAssessment(score.ScheduleID);
                        }
                        catch
                        {
                            continue;
                        }
                    }
                    
                }
                else
                {
                    //count the number of columns
                    foreach (Range c in r.Cells)
                    {
                        colCount++;
                    }

                    if (colCount < 4) //there should be at least 4 columns. First three are identity columns
                    {
                        break;
                    }
                }
                currentRow++;


            }
            xlWorkbook.Close();
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkbook);
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);


        }

        public ActionResult ScoresUploadUpload()
        {
            UploadControlExtension.GetUploadedFiles("ScoresUpload", InterviewerControllerScoresUploadSettings.UploadValidationSettings, InterviewerControllerScoresUploadSettings.FileUploadComplete);
            return null;
        }



        #endregion Upload Control

    }

    public class InterviewerControllerScoresUploadSettings
    {
        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            //AllowedFileExtensions = new string[] { ".jpg", ".jpeg" },
            //MaxFileSize = 4000000
            AllowedFileExtensions = new string[] { ".xlsx", ".csv" },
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



public static class GridViewHelper
{
    private static GridViewSettings exportGridViewSettings;
    private static GridViewSettings myExportGridViewSettings;
    private static GridViewSettings downloadExportSettings;
    private static BORDBEntities db1 = new BORDBEntities();
    private static int templateID = ORSDataProvider.GTemplateID;
    private static int sections = ORSDataProvider.GetTemplateSections(templateID);
    private static string userName = SecurityDataProvider.GetCurrentUserName();
    private static int? vacID = ORSDataProvider.GetInterviewVacID(ORSDataProvider.GInterviewID);
    private static bool isExternalSupplier = ORSDataProvider.IsSupplier(userName,"Supplier");
    public static GridViewSettings ExportGridViewSettings
    {
        get
        {
            if (exportGridViewSettings == null)
                exportGridViewSettings = CreateExportGridViewSettings();
            return exportGridViewSettings;
        }
    }

    public static GridViewSettings MyExportGridViewSettings
    {
        get
        {
            if (myExportGridViewSettings == null)
                myExportGridViewSettings = CreateMyExportGridViewSettings();
            return myExportGridViewSettings;
        }
    }

    public static GridViewSettings DownloadExportSettings
    {
        get
        {
            if (downloadExportSettings == null)
                downloadExportSettings = CreateDownloadExportSettings();
            return downloadExportSettings;
        }
    }

    private static GridViewSettings CreateExportGridViewSettings()
    {
        //InterviewController inv = new InterviewController();
        //string x = (string)inv.Session["CurrentUser"];
        //int templateID = (int)inv.Session["TemplateID"];


        GridViewSettings settings = new GridViewSettings();

        settings.Name = "gvScores";
        settings.CallbackRouteValues = new { Controller = "Interviewer", Action = "gvScoresPartial" };

        settings.SettingsEditing.Mode = GridViewEditingMode.EditFormAndDisplayRow;
        settings.SettingsBehavior.ConfirmDelete = true;

        settings.CommandColumn.Visible = true;
        settings.CommandColumn.ShowNewButton = false;
        settings.CommandColumn.ShowDeleteButton = false;
        settings.CommandColumn.ShowEditButton = false;

        settings.KeyFieldName = "SheetID";

        settings.SettingsPager.Visible = true;
        settings.Settings.ShowGroupPanel = true;
        settings.Settings.ShowFilterRow = true;
        settings.SettingsBehavior.AllowSelectByRowClick = true;

        settings.SettingsAdaptivity.AdaptivityMode = GridViewAdaptivityMode.Off;
        settings.SettingsAdaptivity.AdaptiveColumnPosition = GridViewAdaptiveColumnPosition.Right;
        settings.SettingsAdaptivity.AdaptiveDetailColumnCount = 1;
        settings.SettingsAdaptivity.AllowOnlyOneAdaptiveDetailExpanded = false;
        settings.SettingsAdaptivity.HideDataCellsAtWindowInnerWidth = 0;

        settings.Columns.Add("ScheduleID");
        //settings.Columns.Add("InterviewerID");

        var col1 = settings.Columns.Add("InterviewerID", MVCxGridViewColumnType.ComboBox);
        col1.Caption = "Interviewer";
        var cmbProperties1 = col1.PropertiesEdit as ComboBoxProperties;
        cmbProperties1.DataSource = ORS.Models.ORSDataProvider.GetInterviewers();
        cmbProperties1.TextField = "InterviewerName";
        cmbProperties1.ValueField = "InterviewerID";
        cmbProperties1.ValueType = typeof(int);

        if (isExternalSupplier)
        {
            settings.Columns.Add("CandidateID");
            settings.Columns.Add("AppnID");
        }
        else
        {
            var col2 = settings.Columns.Add("CandidateID", MVCxGridViewColumnType.ComboBox);
            col2.Caption = "Candidate";
            var cmbProperties2 = col2.PropertiesEdit as ComboBoxProperties;
            cmbProperties2.DataSource = ORS.Models.ORSDataProvider.GetCandidates();
            cmbProperties2.TextField = "Name";
            cmbProperties2.ValueField = "CandidateID";
            cmbProperties2.ValueType = typeof(int);

            var col3 = settings.Columns.Add("AppnID", MVCxGridViewColumnType.ComboBox);
            col3.Caption = "Application";
            var cmbProperties3 = col3.PropertiesEdit as ComboBoxProperties;
            cmbProperties3.DataSource = ORS.Models.ORSDataProvider.GetAllAppns();
            cmbProperties3.TextField = "Description";
            cmbProperties3.ValueField = "AppnID";
            cmbProperties3.ValueType = typeof(int);
        }
        


        if (sections >= 1)
        {
            settings.Columns.Add("SectionAScore").Caption = "Section A";
        }
        if (sections >= 2)
        {
            settings.Columns.Add("SectionBScore").Caption = "Section B";
        }
        if (sections >= 3)
        {
            settings.Columns.Add("SectionCScore").Caption = "Section C";
        }

        if (sections >= 4)
        {
            settings.Columns.Add("SectionDScore").Caption = "Section D";
        }

        if (sections >= 5)
        {
            settings.Columns.Add("SectionEScore").Caption = "Section E";
        }

        if (sections >= 6)
        {
            settings.Columns.Add("SectionFScore").Caption = "Section F";
        }
        if (sections >= 7)
        {
            settings.Columns.Add("SectionGScore").Caption = "Section G";
        }

        settings.Columns.Add("TotalScore").Caption = "Total";
        settings.Columns.Add("TotalMaxScore").Caption = "Maximum";
        settings.Columns.Add("PercentageScore").Caption = "Percentage";


        return settings;
    }

    private static GridViewSettings CreateMyExportGridViewSettings()
    {
        //InterviewController inv = new InterviewController();
        //string x = (string)inv.Session["CurrentUser"];
        //int templateID = (int)inv.Session["TemplateID"];


        GridViewSettings settings = new GridViewSettings();

        settings.Name = "gvMyScores";
        settings.CallbackRouteValues = new { Controller = "Interviewer", Action = "gvMyScoresPartial" };

        settings.SettingsEditing.Mode = GridViewEditingMode.EditFormAndDisplayRow;
        settings.SettingsBehavior.ConfirmDelete = true;

        settings.CommandColumn.Visible = true;
        settings.CommandColumn.ShowNewButton = false;
        settings.CommandColumn.ShowDeleteButton = false;
        settings.CommandColumn.ShowEditButton = false;

        settings.KeyFieldName = "SheetID";

        settings.SettingsPager.Visible = true;
        settings.Settings.ShowGroupPanel = true;
        settings.Settings.ShowFilterRow = true;
        settings.SettingsBehavior.AllowSelectByRowClick = true;

        settings.SettingsAdaptivity.AdaptivityMode = GridViewAdaptivityMode.Off;
        settings.SettingsAdaptivity.AdaptiveColumnPosition = GridViewAdaptiveColumnPosition.Right;
        settings.SettingsAdaptivity.AdaptiveDetailColumnCount = 1;
        settings.SettingsAdaptivity.AllowOnlyOneAdaptiveDetailExpanded = false;
        settings.SettingsAdaptivity.HideDataCellsAtWindowInnerWidth = 0;

        settings.Columns.Add("ScheduleID");
        //settings.Columns.Add("InterviewerID");
        /*
        var col1 = settings.Columns.Add("InterviewerID", MVCxGridViewColumnType.ComboBox);
        col1.Caption = "Interviewer";
        var cmbProperties1 = col1.PropertiesEdit as ComboBoxProperties;
        cmbProperties1.DataSource = ORS.Models.ORSDataProvider.GetInterviewers();
        cmbProperties1.TextField = "InterviewerName";
        cmbProperties1.ValueField = "InterviewerID";
        cmbProperties1.ValueType = typeof(int);
        */
        if (isExternalSupplier)
        {
            settings.Columns.Add("CandidateID");
        }
        else
        {
            var col2 = settings.Columns.Add("CandidateID", MVCxGridViewColumnType.ComboBox);
            col2.Caption = "Candidate";
            var cmbProperties2 = col2.PropertiesEdit as ComboBoxProperties;
            cmbProperties2.DataSource = ORS.Models.ORSDataProvider.GetCandidates();
            cmbProperties2.TextField = "Name";
            cmbProperties2.ValueField = "CandidateID";
            cmbProperties2.ValueType = typeof(int);
        }
        

        if (vacID != null)
        {
            if (isExternalSupplier)
            {
                settings.Columns.Add("AppnID");
            }
            else
            {
                var col3 = settings.Columns.Add("AppnID", MVCxGridViewColumnType.ComboBox);
                col3.Caption = "Application";
                var cmbProperties3 = col3.PropertiesEdit as ComboBoxProperties;
                cmbProperties3.DataSource = ORS.Models.ORSDataProvider.GetAllAppns();
                cmbProperties3.TextField = "Description";
                cmbProperties3.ValueField = "AppnID";
                cmbProperties3.ValueType = typeof(int);
            }
            
        }
        


        if (sections >= 1)
        {
            settings.Columns.Add("SectionAScore").Caption = "Section A";
        }
        if (sections >= 2)
        {
            settings.Columns.Add("SectionBScore").Caption = "Section B";
        }
        if (sections >= 3)
        {
            settings.Columns.Add("SectionCScore").Caption = "Section C";
        }

        if (sections >= 4)
        {
            settings.Columns.Add("SectionDScore").Caption = "Section D";
        }

        if (sections >= 5)
        {
            settings.Columns.Add("SectionEScore").Caption = "Section E";
        }

        if (sections >= 6)
        {
            settings.Columns.Add("SectionFScore").Caption = "Section F";
        }
        if (sections >= 7)
        {
            settings.Columns.Add("SectionGScore").Caption = "Section G";
        }

        settings.Columns.Add("TotalScore").Caption = "Total";
        settings.Columns.Add("TotalMaxScore").Caption = "Maximum";
        settings.Columns.Add("PercentageScore").Caption = "Percentage";


        return settings;
    }

    private static GridViewSettings CreateDownloadExportSettings()
    {
        //InterviewController inv = new InterviewController();
        //string x = (string)inv.Session["CurrentUser"];
        //int templateID = (int)inv.Session["TemplateID"];


        GridViewSettings settings = new GridViewSettings();

        settings.Name = "gvDownloadScores";
        settings.CallbackRouteValues = new { Controller = "Interviewer", Action = "gvDownloadScoresPartial" };

        settings.SettingsEditing.Mode = GridViewEditingMode.EditFormAndDisplayRow;
        settings.SettingsBehavior.ConfirmDelete = true;

        settings.CommandColumn.Visible = true;
        settings.CommandColumn.ShowNewButton = false;
        settings.CommandColumn.ShowDeleteButton = false;
        settings.CommandColumn.ShowEditButton = false;

        settings.KeyFieldName = "SheetID";

        settings.SettingsPager.Visible = true;
        settings.Settings.ShowGroupPanel = false;
        settings.Settings.ShowFilterRow = false;
        settings.SettingsBehavior.AllowSelectByRowClick = false;
        settings.SettingsBehavior.AllowDragDrop = false;

        settings.SettingsAdaptivity.AdaptivityMode = GridViewAdaptivityMode.Off;
        settings.SettingsAdaptivity.AdaptiveColumnPosition = GridViewAdaptiveColumnPosition.Right;
        settings.SettingsAdaptivity.AdaptiveDetailColumnCount = 1;
        settings.SettingsAdaptivity.AllowOnlyOneAdaptiveDetailExpanded = false;
        settings.SettingsAdaptivity.HideDataCellsAtWindowInnerWidth = 0;

        settings.SettingsExport.EnableClientSideExportAPI = true;
        settings.SettingsExport.ExcelExportMode = DevExpress.Export.ExportType.WYSIWYG;

        settings.Columns.Add("SheetID");
        settings.Columns.Add("ScheduleID");
        settings.Columns.Add("CandidateID");

        if (sections >= 1)
        {
            settings.Columns.Add("SectionA").Caption = "Section A";
        }
        if (sections >= 2)
        {
            settings.Columns.Add("SectionB").Caption = "Section B";
        }
        if (sections >= 3)
        {
            settings.Columns.Add("SectionC").Caption = "Section C";
        }

        if (sections >= 4)
        {
            settings.Columns.Add("SectionD").Caption = "Section D";
        }

        if (sections >= 5)
        {
            settings.Columns.Add("SectionE").Caption = "Section E";
        }

        if (sections >= 6)
        {
            settings.Columns.Add("SectionF").Caption = "Section F";
        }
        if (sections >= 7)
        {
            settings.Columns.Add("SectionG").Caption = "Section G";
        }

        settings.Columns.Add("SectionTotal").Caption = "Total";
        //settings.Columns.Add("TotalMaxScore").Caption = "Maximum";
        //settings.Columns.Add("PercentageScore").Caption = "Percentage";

        settings.Toolbars.Add(t =>
        {
            t.SettingsAdaptivity.Enabled = true;
            t.SettingsAdaptivity.EnableCollapseRootItemsToIcons = true;
            //t.Items.Add(GridViewToolbarCommand.ExportToXls);
            t.Items.Add(GridViewToolbarCommand.ExportToXlsx);
            t.Items.Add(GridViewToolbarCommand.ExportToCsv);
        });


        return settings;
    }
}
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
using ORS.Attributes;
using Serilog;
using Microsoft.AspNet.Identity.Owin;
using System.Threading.Tasks;

namespace ORS.Controllers
{
    public class InterviewScheduleController : Controller
    {
        ApplicationUserManager _userManager;
        public ApplicationUserManager UserManager
        {
            get
            {
                if (_userManager == null)
                {
                    _userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
                }
                return _userManager;
            }
        }

        private BORDBEntities db = new BORDBEntities();


        #region Single Schedules
        //[CustomAuthorize("InterviewSchedule_SelectPlan")]
        public ActionResult SelectPlan(string id)
        {
            

            SelectPlanVM vm = new SelectPlanVM
            {
                SelectedAction = id,
                ConfirmAction = true
               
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
                if (vm.InterviewID == 0 || vm.InterviewID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Select an interview task to continue";
                    return View(vm);
                }

                /*
                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Action not confirmed";
                    return View(vm);
                }
                */

                switch (vm.SelectedAction)
                {
                    case "Create":
                        return RedirectToAction("Create", new { id = vm.InterviewID });


                    case "Schedule":
                        return RedirectToAction("Schedule", new { id = vm.InterviewID });

                    case "View Schedule":
                        return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });

                    case "Initiate":
                        return RedirectToAction("InitiateAll", new { id = vm.InterviewID });

                    case "Invitations":
                        return RedirectToAction("Invitations", new { id = vm.InterviewID });

                    case "Aggregates":
                        return RedirectToAction("Aggregates", new { id = vm.InterviewID });
                    case "Assessment Sheet":
                        return RedirectToAction("CreateAssessmentSheet", new { id = vm.InterviewID });
                    case "Candidate Source":
                        return RedirectToAction("SelectCandidateSource", new { id = vm.InterviewID });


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
        /// Select the source of candidates to be scheduled
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("InterviewSchedule_SelectCandidateSource")]
        public ActionResult SelectCandidateSource(int? id)
        {

            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Candidate Source" });
            }

            SelectCandidateSourceVM vm = new SelectCandidateSourceVM
            {
                InterviewID = (int)id,
                SelectedAction = "Schedule",
                ConfirmAction = false,
                SourceType = "Shortlist"

            };



            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult SelectCandidateSource(SelectCandidateSourceVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Interview plan not valid. Select a valid plan";
                    return View(vm);
                }

                //if candidates to schedule are from a previous interview
                if (vm.SourceType == "Interview")
                {
                    //if the source of the candidates for scheduling is a previous interview
                    if (vm.CandidateSourceInterviewID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Candidate source interview plan not valid. Select a valid plan";
                        return View(vm);
                    }

                    TempData["CandidateSourceInterviewID"] = vm.CandidateSourceInterviewID;
                    TempData["CandidateSource"] = vm;

                    return RedirectToAction("SelectCandidate");
                }

                //if the source are shortlisted candidates
                if (vm.SourceType == "Shortlist")
                {
                    return RedirectToAction("Scheduler", new { id = vm.InterviewID });
                }

                

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);

        }

        //[CustomAuthorize("InterviewSchedule_SelectCandidate")]
        public ActionResult SelectCandidate()
        {
            SelectCandidateSourceVM vm = (SelectCandidateSourceVM)TempData["CandidateSource"];

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SelectCandidate(SelectCandidateSourceVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                Session["SelectedCandidateID"] = vm.SelectedCandidateID;
                return RedirectToAction("Schedule", new { id = vm.InterviewID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);

        }

        [ValidateInput(false)]
        public async Task <ActionResult> gvCandidatePartial(int id)
        {
            var model = from m in db.AggregateScores
                        from n in db.InterviewSchedules
                        from x in db.Candidates
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == id && n.CandidateID == x.CandidateID && m.Assessment == "Pass"
                        select new
                        {
                            x.CandidateID,
                            m.MinScore,
                            m.MaxScore,
                            m.AverageScore,
                            m.SDScore,
                            n.InterviewDate,
                            m.Ranking,
                            m.Assessment,
                            Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                        };


            ViewBag.InterviewID = id;
            var items = await model.ToListAsync();

            return PartialView("_gvCandidatePartial", items);
        }



        /// <summary>
        /// Lists all schedules for a selected interview plan
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        // GET: InterviewSchedule
        [CustomAuthorize("InterviewSchedule_ViewSchedule")]
        public async Task<ActionResult> ViewSchedule(int? id)
        {

            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "View Schedule" });
            }
            var interviewSchedules = await (from m in db.InterviewSchedules
                                     where m.InterviewID == id
                                     select new InterviewScheduleVM { 
                                         AppnID = m.AppnID,
                                         InterviewID = m.InterviewID,
                                         InterviewDate = (DateTime)m.InterviewDate,
                                         StartTime = (DateTime)m.StartTime,
                                         Duration = (int)m.Duration,
                                         Venue = m.Venue
                                     
                                     }).ToListAsync();
            ViewBag.InterviewID = id;
            Session["InterviewID"] = id;
            ViewBag.PlanID = ORSDataProvider.GetPlanID((int)id);
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            //GenerateQualfnSampleData();
            //FillEAwardDates();
            //GenerateExperienceSampleData();

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "InterviewSchedule_ViewSchedule", (string)Session["CurrentUser"]);


            return View(interviewSchedules);
        }

        [CustomAuthorize("InterviewSchedule_CreateSingle")]
        public async Task<ActionResult> CreateSingle(int id)
        {
            //check if there is a list of candidates to schedule
            if (Session["SelectedCandidateID"] == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "No list of candidates to schedule";
                return View();
            }

            Interview interview = await db.Interviews.FindAsync(id);

            if (interview == null)
            {
                return HttpNotFound();
            }

            //convert comma delimited string to a list
            List<int> lst = ORSDataProvider.StringToIntList((string)Session["SelectedCandidateID"], ',');
            int candidateID = lst[0];
            int vacID = interview.VacID != null ? (int)interview.VacID : 0;

            InterviewScheduleVM vm = new InterviewScheduleVM
            {
                InterviewID = id,
                SlotType = ORSDataProvider.GetInterviewSlotType(id),
                Status = "New",
                CandidateID = candidateID,
                VacID = vacID,
                AppnID = interview.VacID != null ? ORSDataProvider.GetAppnID(candidateID, vacID) : 0,
                SelectedCandidateID = (string)Session["SelectedCandidateID"]
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreateSingle(InterviewScheduleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID is required. Make necessary corrections to continue";
                    return View(vm);
                }

                //get the interview
                var interview = await db.Interviews.FindAsync(vm.InterviewID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID was not found. Operation aborted";
                    return View(vm);
                }

                //if there is a vacancy, then application must be specified
                if (interview.VacID > 0)
                {
                    if (vm.AppnID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The interview is for a specified vacancy but no application was found. Operation aborted";
                        return View(vm);
                    }
                    else
                    {
                        //the application must be for the specified vacancy
                        if (!ORSDataProvider.IsVacancyAppn((int)interview.VacID, (int)vm.AppnID))
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The specified application is not for the selected vacancy. Operation aborted";
                            return View(vm);
                        }
                    }
                }

                //if the application is selected, then candidate must be determined


                if (vm.InterviewDate == null || vm.StartTime == null || vm.Duration == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There were validation errors. Make necessary corrections to continue";
                    return View(vm);
                }


                //check if the candidate is already scheduled
                if (ORSDataProvider.IsScheduled(vm.InterviewID, vm.CandidateID))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The specified candidate has already been scheduled for the selected interview";
                    return View(vm);
                }


                if (vm.StartTime != null)
                {
                    if (vm.InterviewDate == null)
                    {
                        vm.InterviewDate = DateTime.Now;
                    }
                    //corect the start time to be from the same date as Interview Date
                    DateTime date = (DateTime)vm.InterviewDate;
                    DateTime time = (DateTime)vm.StartTime;
                    var hm = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    vm.StartTime = hm;
                    vm.EndTime = hm.AddMinutes(vm.Duration);
                }

                //if the slot type is Single, check to ensure there is no other candidate scheduled in the same slot
                if (vm.SlotType == "Single")
                {
                    if (!ORSDataProvider.IsSlotAvailable(vm.InterviewID, (DateTime)vm.StartTime, vm.EndTime))
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "For a single slot interview, not more than one candidate can be scheduled in the same slot";
                        return View(vm);
                    }
                }

                InterviewSchedule interviewSchedule = new InterviewSchedule
                {
                    AppnID = vm.AppnID,
                    CandidateID = vm.CandidateID,
                    InterviewID = vm.InterviewID,
                    InterviewDate = vm.InterviewDate,
                    StartTime = vm.StartTime,
                    Duration = vm.Duration,
                    Venue = vm.Venue,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = vm.Status,
                    EndTime = vm.EndTime


                };

                db.InterviewSchedules.Add(interviewSchedule);
                await db.SaveChangesAsync();

                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate " + vm.CandidateID + " scheduled", "Schedule", (string)Session["CurrentUser"]);

                if (vm.AppnID > 0)
                {
                    //update the status of the application from Shortlisted to Interviewing
                    Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == vm.AppnID);
                    if (ap != null)
                    {
                        ap.Status = "Interviewing";
                        ap.StageStatus = ORSDataProvider.GetInterviewType(vm.InterviewID) + ": Scheduled";
                        db.Entry(ap).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                    }
                }

                //update the interview plan status 

                interview.InterviewStatus = "Scheduled";
                db.Entry(interview).State = EntityState.Modified;
                await db.SaveChangesAsync();

                string[] lst = vm.SelectedCandidateID.Split(',');
                string aStr = "";
                for (int i = 0; i < lst.Count(); i++)
                {
                    if (i > 0)
                    {
                        if (i == 1)
                        {
                            aStr = lst[1];
                        }
                        else
                        {
                            aStr = aStr + "," + lst[i];
                        }
                    }
                }

                Session["SelectedCandidateID"] = aStr;
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "Candidate successfully scheduled";
                return RedirectToAction("CreateSingle", new { id = vm.InterviewID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }


            return View(vm);
        }



        /// <summary>
        /// Creates a schedule for an interview. The slot type determines if more than one person can be scheduled in the same slot
        /// for the selected interview
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>

        // GET: InterviewSchedule/Create
        [CustomAuthorize("InterviewSchedule_Create")]
        public async Task<ActionResult> Create(int? id)
        {
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "InterviewSchedule_Create", (string)Session["CurrentUser"]);

            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Create" });
            }
            ViewBag.InterviewID = id;
            //find the interview
            Interview interview = await db.Interviews.FindAsync(id);

            if (interview == null)
            {
                return HttpNotFound();
            }
            //find the plan
            InterviewPlan interviewPlan = await db.InterviewPlans.FindAsync(interview.PlanID);
            if (interviewPlan == null)
            {
                return HttpNotFound();
            }

            int sourceInterviewID = ORSDataProvider.GetPreviousInterview(interview.InterviewID);
            string sourceAssessmentType = "PASS OR FAIL";
            Nullable<int> sourceVacID = null;

            if (sourceInterviewID != 0)
            {
                Interview sourceInterview = await db.Interviews.FindAsync(sourceInterviewID);
                sourceAssessmentType = sourceInterview.AssessmentType;
                sourceVacID = sourceInterview.VacID;
            }
            InterviewScheduleVM vm = new InterviewScheduleVM
            {
                InterviewID = interview.InterviewID,
                Status = "New",
                SlotType = ORSDataProvider.GetInterviewSlotType((int)id),
                VacID = interview.VacID,
                SourceInterviewID = sourceInterviewID,
                SourceAssessmentType = sourceAssessmentType,
                SourceVacID = sourceVacID,
                PlanID = interview.PlanID,
                VacList = interviewPlan.VacList
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: InterviewSchedule/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(InterviewScheduleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                if (vm.InterviewID == 0 )
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID is required. Make necessary corrections to continue";
                    return View(vm);
                }
                
                //get the interview
                var interview = await db.Interviews.FindAsync(vm.InterviewID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID was not found. Operation aborted";
                    return View(vm);
                }

                //if there is a vacancy, then application must be specified
                if (interview.VacID != null || interview.VacID > 0)
                {
                    if (vm.AppnID != null || vm.AppnID > 0)
                    {
                        vm.CandidateID = ORSDataProvider.GetCandidateFromAppn((int)vm.AppnID);
                    }
                    if (vm.CandidateID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Please specify the candidate to continue";
                        return View(vm);
                    }
                    else
                    {
                        vm.AppnID = ORSDataProvider.GetAppnID(vm.CandidateID, (int)interview.VacID);
                        //the application must be for the specified vacancy
                        if (!ORSDataProvider.IsVacancyAppn((int)interview.VacID, (int)vm.AppnID))
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The specified application is not for the selected vacancy. Operation aborted";
                            return View(vm);
                        }
                    }
                }

                //if the application is selected, then candidate must be determined
                if (vm.AppnID > 0 && vm.CandidateID == 0)
                {
                    vm.CandidateID = ORSDataProvider.GetCandidateFromAppn((int)vm.AppnID);
                }

                if (vm.InterviewID == 0 || vm.CandidateID == 0 || vm.SlotType == null || vm.InterviewDate == null || vm.StartTime == null || vm.Duration == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There were validation errors. Make necessary corrections to continue";
                    return View(vm);
                }


                //check if the candidate is already scheduled
                if (ORSDataProvider.IsScheduled(vm.InterviewID, vm.CandidateID))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The specified candidate has already been scheduled for the selected interview";
                    return View(vm);
                }

  
                if (vm.StartTime != null)
                {
                    if (vm.InterviewDate == null)
                    {
                        vm.InterviewDate = DateTime.Now;
                    }
                    //corect the start time to be from the same date as Interview Date
                    DateTime date = (DateTime)vm.InterviewDate;
                    DateTime time = (DateTime)vm.StartTime;
                    var hm = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    vm.StartTime = hm;
                    vm.EndTime = hm.AddMinutes(vm.Duration);
                }

                //if the slot type is Single, check to ensure there is no other candidate scheduled in the same slot
                if (vm.SlotType == "Single")
                {
                    if (!ORSDataProvider.IsSlotAvailable(vm.InterviewID, (DateTime)vm.StartTime, vm.EndTime))
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "For a single slot interview, not more than one candidate can be scheduled in the same slot";
                        return View(vm);
                    }
                }

                InterviewSchedule interviewSchedule = new InterviewSchedule
                {
                    AppnID = vm.AppnID,
                    CandidateID = vm.CandidateID,
                    InterviewID = vm.InterviewID,
                    InterviewDate = vm.InterviewDate,
                    StartTime = vm.StartTime,
                    Duration = vm.Duration,
                    Venue = vm.Venue,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = vm.Status,
                    EndTime = vm.EndTime
                    

                };



                db.InterviewSchedules.Add(interviewSchedule);

                if (vm.AppnID != null && vm.AppnID > 0)
                {
                    //update the status of the application from Shortlisted to Interviewing
                    Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == vm.AppnID);
                    if (ap != null)
                    {
                        ap.Status = "Interviewing";
                        //ap.StageStatus = ORSDataProvider.GetInterviewType(vm.InterviewID) + ": Scheduled";
                        ap.StageStatus = interview.Type;
                        db.Entry(ap).State = EntityState.Modified;
                    }
                }
                else
                {
                    List<int> vacList = ORSDataProvider.StringToIntList(vm.VacList, ';');
                    //set the applications of the candidate
                    var model = await (from m in db.vAppnShortlistings
                                 from v in vacList
                                where m.CandidateID == vm.CandidateID && m.VacID == v
                                select m.AppnID).ToListAsync();
                    for (int i = 0; i < model.Count(); i++)
                    {
                        var apnID = model[i];
                        Appn ap = db.Appns.Find(apnID);
                        if (ap != null)
                        {
                            ap.Status = "Interviewing";
                            ap.StageStatus = interview.Type;
                            db.Entry(ap).State = EntityState.Modified;
                        }
                    }
                }

                //update the interview plan status 
                //if all eligible candidates or applications have been 
                interview.InterviewStatus = "Scheduled";
                db.Entry(interview).State = EntityState.Modified;
                


                //try to save all changes
                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Schedules created", "Schedule", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }

                                            
                return RedirectToAction("ViewSchedule", new { id = vm.InterviewID});
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            ViewBag.InterviewID = vm.InterviewID;
            return View(vm);
        }


        /// <summary>
        /// Creates a schedule for an interview. The slot type determines if more than one person can be scheduled in the same slot
        /// for the selected interview
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>

        // GET: InterviewSchedule/Create

        [CustomAuthorize("InterviewSchedule_CreateSchedule")]
        public ActionResult CreateSchedule()
        {
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "InterviewSchedule_CreateSchedule", (string)Session["CurrentUser"]);


            InterviewScheduleVM vm = new InterviewScheduleVM
            {
                PlanID = 0,
                InterviewID = 0,
                Status = "New",
                SlotType = "",
                VacID = 0,
                SourceInterviewID = 0,
                SourceAssessmentType = "",
                SourceVacID = 0
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: InterviewSchedule/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateSchedule(InterviewScheduleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.PlanID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "An interview plan is required. Please select a valid interview plan";
                    return View(vm);
                }

                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID is required. Make necessary corrections to continue";
                    return View(vm);
                }

                InterviewPlan iplan = await db.InterviewPlans.FindAsync(vm.PlanID);

                vm.VacList = iplan.VacList;

                Interview interview = await db.Interviews.FindAsync(vm.InterviewID);
                int sourceInterviewID = ORSDataProvider.GetPreviousInterview(vm.InterviewID);
                string sourceAssessmentType = "PASS OR FAIL";
                Nullable<int> sourceVacID = null;

                if (sourceInterviewID != 0)
                {
                    Interview sourceInterview = await db.Interviews.FindAsync(sourceInterviewID);
                    sourceAssessmentType = sourceInterview.AssessmentType;
                    sourceVacID = sourceInterview.VacID;
                }

                vm.SlotType = ORSDataProvider.GetInterviewSlotType((int)vm.InterviewID);
                vm.VacID = interview.VacID;
                vm.SourceInterviewID = sourceInterviewID;
                vm.SourceAssessmentType = sourceAssessmentType;
                vm.SourceVacID = sourceVacID;

                if (vm.AppnID == 0 || vm.CandidateID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Select the applicant to schedule";
                    return View(vm);
                }


                //get the interview
                
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID was not found. Operation aborted";
                    return View(vm);
                }

                //if there is a vacancy, then application must be specified
                if (interview.VacID != null || interview.VacID > 0)
                {
                    if (vm.CandidateID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Please specify the candidate to continue";
                        return View(vm);
                    }
                    else
                    {
                        vm.AppnID = ORSDataProvider.GetAppnID(vm.CandidateID, (int)interview.VacID);
                        //the application must be for the specified vacancy
                        if (!ORSDataProvider.IsVacancyAppn((int)interview.VacID, (int)vm.AppnID))
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The specified application is not for the selected vacancy. Operation aborted";
                            return View(vm);
                        }
                    }
                }

                //if the application is selected, then candidate must be determined
                if (vm.AppnID > 0 && vm.CandidateID == 0)
                {
                    vm.CandidateID = ORSDataProvider.GetCandidateFromAppn((int)vm.AppnID);
                }

                if (vm.InterviewID == 0 || vm.CandidateID == 0 || vm.SlotType == null || vm.InterviewDate == null || vm.StartTime == null || vm.Duration == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There were validation errors. Make necessary corrections to continue";
                    return View(vm);
                }


                //check if the candidate is already scheduled
                if (ORSDataProvider.IsScheduled(vm.InterviewID, vm.CandidateID))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The specified candidate has already been scheduled for the selected interview";
                    return View(vm);
                }


                if (vm.StartTime != null)
                {
                    if (vm.InterviewDate == null)
                    {
                        vm.InterviewDate = DateTime.Now;
                    }
                    //corect the start time to be from the same date as Interview Date
                    DateTime date = (DateTime)vm.InterviewDate;
                    DateTime time = (DateTime)vm.StartTime;
                    var hm = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    vm.StartTime = hm;
                    vm.EndTime = hm.AddMinutes(vm.Duration);
                }

                //if the slot type is Single, check to ensure there is no other candidate scheduled in the same slot
                if (vm.SlotType == "Single")
                {
                    if (!ORSDataProvider.IsSlotAvailable(vm.InterviewID, (DateTime)vm.StartTime, vm.EndTime))
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "For a single slot interview, not more than one candidate can be scheduled in the same slot";
                        return View(vm);
                    }
                }

                InterviewSchedule interviewSchedule = new InterviewSchedule
                {
                    AppnID = vm.AppnID,
                    CandidateID = vm.CandidateID,
                    InterviewID = vm.InterviewID,
                    InterviewDate = vm.InterviewDate,
                    StartTime = vm.StartTime,
                    Duration = vm.Duration,
                    Venue = vm.Venue,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = vm.Status,
                    EndTime = vm.EndTime


                };



                db.InterviewSchedules.Add(interviewSchedule);

                if (vm.AppnID != null && vm.AppnID > 0)
                {
                    //update the status of the application from Shortlisted to Interviewing
                    Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == vm.AppnID);
                    if (ap != null)
                    {
                        ap.Status = "Interviewing";
                        ap.StageStatus = ORSDataProvider.GetInterviewType(vm.InterviewID) + ": Scheduled";
                        db.Entry(ap).State = EntityState.Modified;
                    }
                }

                //update the interview plan status 

                interview.InterviewStatus = "Scheduled";
                db.Entry(interview).State = EntityState.Modified;



                //try to save all changes
                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Schedules created", "Schedule", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }


                return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            ViewBag.InterviewID = vm.InterviewID;
            return View(vm);
        }


        /// <summary>
        /// Edits the selected schedule
        /// </summary>
        /// <param name="id">ScheduleID</param>
        /// <returns></returns>
        // GET: InterviewSchedule/Edit/5
        [CustomAuthorize("InterviewSchedule_Edit")]
        public async Task<ActionResult> Edit(int? id)
        {
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "InterviewSchedule_Edit", (string)Session["CurrentUser"]);

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //find the schedule
            InterviewSchedule interviewSchedule = await db.InterviewSchedules.FirstOrDefaultAsync(it => it.ScheduleID == id);
            if (interviewSchedule == null)
            {
                return HttpNotFound();
            }
            
            //perform basic checks
            if (interviewSchedule.Status == "Completed" || interviewSchedule.Status == "Canceled")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Schedules with status 'Completed' or 'Canceled' cannot be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "ViewSchedules",
                    ControllerName2 = "InterviewSchedules",
                    ObjectRouteValues2 = new { id = interviewSchedule.InterviewID },
                    Prompt = "The operation is aborted",
                    Title = "Schedule Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            InterviewScheduleVM vm = new InterviewScheduleVM
            {
                ScheduleID = interviewSchedule.ScheduleID,
                AppnID = interviewSchedule.AppnID,
                InterviewDate = (DateTime)interviewSchedule.InterviewDate,
                StartTime = (DateTime)interviewSchedule.StartTime,
                Duration = (int)interviewSchedule.Duration,
                Venue = interviewSchedule.Venue,
                InterviewID = interviewSchedule.InterviewID,
                CandidateID = (int)interviewSchedule.CandidateID,
                Status = interviewSchedule.Status,
                SlotType = ORSDataProvider.GetInterviewSlotType(interviewSchedule.InterviewID)
            };

            ViewBag.InterviewID = interviewSchedule.InterviewID;
            if (interviewSchedule.Status == "New")
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "This schedule cannot be modified. Only schedules with status 'New' can be modified!";
            }
            
            return View(vm);
        }

        // POST: InterviewSchedule/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(InterviewScheduleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.InterviewID = vm.InterviewID;

            if (ModelState.IsValid)
            {
                if (vm.Status != "New")
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "This schedule cannot be modified. Only schedules with status 'New' can be modified!";
                    return View(vm);
                }

                if ( vm.InterviewDate == null || vm.StartTime == null || vm.Duration == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There were validation errors. Make necessary corrections to continue";
                    return View(vm);
                }

                //check if the candidate is already scheduled
                if (ORSDataProvider.IsScheduled(vm.InterviewID, vm.CandidateID, vm.ScheduleID))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The specified candidate has already been scheduled for the selected interview";
                    return View(vm);
                }


                if (vm.StartTime != null)
                {
                    if (vm.InterviewDate == null)
                    {
                        vm.InterviewDate = DateTime.Now;
                    }
                    //corect the start time to be from the same date as Interview Date
                    DateTime date = (DateTime)vm.InterviewDate;
                    DateTime time = (DateTime)vm.StartTime;
                    var hm = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    vm.StartTime = hm;
                }


                InterviewSchedule interviewSchedule = await db.InterviewSchedules.FirstOrDefaultAsync(it => it.ScheduleID == vm.ScheduleID);

                if (interviewSchedule == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The schedule was not found. Operation was aborted";
                    return View(vm);
                }


                //if there is a change in dates and duration, a slot check is necessary for a single slot interview
                /*
                 * no change in slot type here because it defaults from the interview slot type
                if (interviewSchedule.StartTime != vm.StartTime || interviewSchedule.Duration != vm.Duration)
                {
                    //if the slot type is Single, check to ensure there is no other candidate scheduled in the same slot
                    if (vm.SlotType == "Single")
                    {
                        if (!ORSDataProvider.IsSlotAvailable(vm.InterviewID, (DateTime)vm.StartTime, (int)vm.Duration))
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "A change in time slot was detected but the new time slot is not available";
                            return View(vm);
                        }
                    }
                }
                */
                interviewSchedule.InterviewDate = vm.InterviewDate;
                interviewSchedule.StartTime = vm.StartTime;
                interviewSchedule.Duration = vm.Duration;
                interviewSchedule.Venue = vm.Venue;
                interviewSchedule.LastUpdateDate = DateTime.Now;
                interviewSchedule.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(interviewSchedule).State = EntityState.Modified;
                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate " + vm.CandidateID + " scheduled", "Schedule", (string)Session["CurrentUser"]);

                    //send notification
                    await SendInterviewerNotifications(interviewSchedule.InterviewID, interviewSchedule.ScheduleID);
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }
                          
                return RedirectToAction("ViewSchedule", new { id = vm.InterviewID});
            }
            
            return View(vm);
        }


        [CustomAuthorize("InterviewSchedule_CompleteAssessment")]
        public async Task<ActionResult> CompleteAssessment(int id)
        {

            //all sheets have been scored so update the status of the schedule
            InterviewSchedule schedule = await db.InterviewSchedules.FirstOrDefaultAsync(it => it.ScheduleID == id);
            if (schedule == null)
            {
                return HttpNotFound();
            }


            ConfirmVM vm = new ConfirmVM
            {
                ScheduleID = id,
                ConfirmAction = false,
                InterviewID = schedule.InterviewID
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);


        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CompleteAssessment(ConfirmVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                var model = (from m in db.ScoreSheets
                             where m.ScheduleID == vm.ScheduleID && m.Status != "Submitted"
                             select m.InterviewerID).ToList();
                if (model.Count() > 0)  //there are existing uncompleted assessments
                {
                    string lst = "";
                    for (int i = 0; i < model.Count(); i++)
                    {
                        int interviewerID = model[i];
                        Interviewer iv = db.Interviewers.Find(interviewerID);
                        if (iv != null)
                        {
                            lst = iv.Email + ";" + lst;
                        }
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There are existing unsubmitted assessments for interviewers: " + lst;
                    return View(vm);
                }

                InterviewSchedule schedule = db.InterviewSchedules.FirstOrDefault(it => it.ScheduleID == vm.ScheduleID);
                if (schedule != null)
                {
                    schedule.Status = "Assessed";
                    db.Entry(schedule).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }

                return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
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

        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvSchedulePartial(int? id)
        {
            if (id == null)
            {
                if (Session["InterviewID"] != null)
                {
                    id = (int)Session["InterviewID"];
                }
                else
                {
                    id = 0;
                }
            }
            
            var model = from m in db.InterviewSchedules
                        where m.InterviewID ==  id
                        select m;
            ViewBag.InterviewID = id;
            return PartialView("_gvSchedulePartial", model.ToList());
        }

        /// <summary>
        /// Deleting a scheduled application means changing its status back to Shortlisted
        /// </summary>
        /// <param name="ScheduleID"></param>
        /// <returns></returns>
        
        [HttpPost, ValidateInput(false)]
        public ActionResult gvSchedulePartialDelete(System.Int32 ScheduleID)
        {
            var model = db.InterviewSchedules;
            var interviewID = 0;
            var appnID = 0;
            if (ScheduleID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.ScheduleID == ScheduleID);
                    if (item != null)
                    {
                        interviewID = item.InterviewID;
                        //find the interview task
                        Interview interview = db.Interviews.Find(interviewID);
                        if (interview != null)
                        {

                            //check the task order. if it is 0 then the applications must be moved back to Shortlisted
                            if (interview.TaskOrder == 0)
                            {
                                //check if there is an application specified otherwise use candidate 
                                if (item.AppnID != null)
                                {
                                    appnID = (int)item.AppnID;

                                    //update the status of the application from Shortlisted to Interviewing
                                    Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == appnID);
                                    if (ap != null)
                                    {
                                        ap.Status = "Received";
                                        ap.StageStatus = "Shortlisted";
                                    }

                                    db.Entry(ap).State = EntityState.Modified;
                                }
                                else if (item.CandidateID != 0)
                                {
                                    List<int> vacList = ORSDataProvider.GetPlanVacList(interviewID);
                                    //set the applications of the candidate
                                    var model2 = (from m in db.vAppnShortlistings
                                                 from v in vacList
                                                 where m.CandidateID == item.CandidateID && m.VacID == v
                                                 select m.AppnID).ToList();
                                    for (int i = 0; i < model2.Count(); i++)
                                    {
                                        var apnID = model2[i];
                                        Appn ap = db.Appns.Find(apnID);
                                        if (ap != null)
                                        {
                                            ap.Status = "Received";
                                            ap.StageStatus = "Shortlisted";
                                            db.Entry(ap).State = EntityState.Modified;
                                        }
                                    }
                                }
                            }
                        }
                        

                        model.Remove(item);

                        //update the application
                    }
                    
                    db.SaveChanges();


                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            var model1 = from m in db.InterviewSchedules
                         where m.InterviewID == interviewID
                         select m;
            ViewBag.InterviewID = interviewID;

            return PartialView("_gvSchedulePartial", model1.ToList());
        }
        #endregion Single Schedules

        #region Scheduler

        /// <summary>
        /// Schedules applicants selected and passed in SelectedCandidateID for a particular interview plan
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("InterviewSchedule_Scheduler")]
        public async Task<ActionResult> Scheduler(int id)
        {

            //GenerateQualfnSampleData();

            //AppnSearchVM vm = (AppnSearchVM)Session["SelectCriteria"];
            Interview interview = await db.Interviews.FindAsync(id);
            if (interview == null)
            {
                return HttpNotFound();
            }


            if (interview.VacID == null)
            {
                Session["VacID"] = 0;
            }
            else
            {
                Session["VacID"] = interview.VacID;
            }
            AppnSearchVM vm = new AppnSearchVM
            {
                InterviewID = id,
                VacID = interview.VacID,
                PlanID = interview.PlanID,
                VacRef = ORSDataProvider.GetVacancyRef((int)interview.VacID)
                
            };


            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (TempData["Cleared"] != null)
            {
                if ((bool)TempData["Cleared"])
                {
                    ViewBag.ProcessResult = (bool)TempData["ProcessResult"];
                    ViewBag.ErrorMessage = (string)TempData["ErrorMessage"];
                }
                else
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "";
                }
            }
            else
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
            }

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> Scheduler(AppnSearchVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {
                if (!Convert.ToBoolean(vm.SubmitPage))
                {
                    if (vm.VacRef != null)
                    {
                        vm.VacID = ORSDataProvider.GetVacancyID(vm.VacRef);
                    }
                    return View(vm);
                }

                var appns = db.vAppnShortlistings;

                List<int> listCandidateID = new List<int>();
                List<int> listScheduledCandidateID = new List<int>();
                List<int> listAppnID = new List<int>();
                List<int> listCommon = new List<int>();
                /*
                                var appnExperience = db.vAllAppnEmplmtDetails
                                    .GroupBy(it => it.AppnID)
                                    .Select(it => new { TotalExperience = it.Sum(b => b.Experience), keyAppnID = it.Key })
                                    .OrderBy(it => it.keyAppnID)
                                    .ToList();
                */               //list of see

                //unique list of candidates who have open applications
                listCandidateID = (List<int>) ORSDataProvider.GetApplicantIDList("Received");
                listScheduledCandidateID = (List<int>)ORSDataProvider.GetScheduledApplicantIDList("Received",vm.InterviewID);
                //search in applications first

                Session["NewSchedules"] = vm.NewSchedules;

                if (vm.SelectedAction == "Search") //if the action is to simply search without updating
                {
                    if (vm.NewSchedules)
                    {

                        //search by gender
                        if (vm.VacID != null)
                        {
                            listCommon = await (from m in appns
                                          where m.VacID == vm.VacID && m.StageStatus == "Shortlisted" && m.Status == "Received"
                                          && (bool)m.FSelected
                                          select (int)m.CandidateID).ToListAsync();

                        }
                        else
                        {
                            listCommon = await (from m in appns
                                          where m.StageStatus == "Shortlisted" && m.Status == "Received"
                                          && (bool)m.FSelected
                                          select (int)m.CandidateID).ToListAsync();
                        }



                        //search by gender

                        //Get unique candidates
                        listCommon = listCommon.Intersect(listCandidateID).ToList();

                        //remove scheduled ones
                        listCommon = listCommon.Except(listScheduledCandidateID).ToList();

                    }
                    else
                    {
                        listCandidateID = (List<int>)ORSDataProvider.GetApplicantIDList("Interviewing");
                        //search by gender
                        if (vm.VacID != null)
                        {
                            listCommon = await (from m in appns
                                          where m.VacID == vm.VacID && m.Status == "Interviewing"
                                          && (bool)m.FSelected
                                          select (int)m.CandidateID).ToListAsync();

                        }
                        else
                        {
                            listCommon = await (from m in appns
                                          where m.Status == "Interviewing"
                                          && (bool)m.FSelected
                                          select (int)m.CandidateID).ToListAsync();
                        }



                        //search by gender

                        //Get unique candidates
                        listCommon = listCommon.Intersect(listCandidateID).ToList();

                    }

                    //keep vac id
                    Session["VacID"] = vm.VacID;
                    //store the schedulelist
                    Session["Applicantlist"] = listCommon;
                }

                if (vm.SelectedAction == "Modify") //if the action is to modify
                {
                    if (vm.SelectedCandidateID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There were no selected applicants";
                        return View(vm);
                    }

                    if (vm.InterviewDate == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The interview date is required";
                        return View(vm);
                    }

                    if (vm.Duration == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The duration must be greater than zero";
                        return View(vm);
                    }

                    if (vm.StartTime != null)
                    {
                        if (vm.InterviewDate == null)
                        {
                            vm.InterviewDate = DateTime.Now;
                        }
                        //corect the start time to be from the same date as Interview Date
                        DateTime date = (DateTime)vm.InterviewDate;
                        DateTime time = (DateTime)vm.StartTime;
                        var hm = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                        vm.StartTime = hm;
                        vm.EndTime = hm.AddMinutes(vm.Duration);
                    }
                    else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The start time is required";
                        return View(vm);
                    }

                    InterviewScheduleVM ivm = new InterviewScheduleVM();
                    ivm.InterviewDate = (DateTime)vm.InterviewDate;
                    ivm.StartTime = (DateTime)vm.StartTime;
                    ivm.Duration = vm.Duration;
                    ivm.Venue = vm.Venue;
                    ivm.EndTime = (DateTime)vm.EndTime;
                    ivm.SelectedCandidateID = vm.SelectedCandidateID;

                    //s
                    await ModifyScheduleByCandidateID(ivm);
                    return RedirectToAction("ViewSchedule", new { id = vm.InterviewID});

                }


                if (vm.SelectedAction == "Schedule")
                {
                    if (vm.SelectedCandidateID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There were no selected applicants";
                        return View(vm);
                    }

                    //redirect to action collect scheduling info
                    //pass the selected application list in TempData
                    
                    Session["SelectedCandidates"] = vm.SelectedCandidateID;
                    return RedirectToAction("Schedule", new { id = vm.InterviewID});
                }

                if (vm.SelectedAction == "Clear Search")
                {
                    vm.VacID = null;
                    vm.NewSchedules = true;
                    vm.SelectedCandidateID = null;
                    vm.InterviewDate = null;
                    vm.StartTime = null;
                    vm.Duration = 0;
                    vm.Venue = null;
                    Session["Applicantlist"] = new List<int>();
                    Session["VacID"] = null;
                    return View(vm);
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            //set page selection mode

            return View(vm);
        }


        public ActionResult ClearSearch()
        {
            Session["Shortlist"] = new List<int>();
            TempData["Cleared"] = true;
            TempData["ErrorMessage"] = "Search criteria have been cleared";
            TempData["ProcessResult"] = true;
            return RedirectToAction("Index");

        }


        /// <summary>
        /// Creates schedules for interviews of slot type Multiple i.e. an interview that allows more than one interviewee in the same slot
        /// the method is passed the list of candidates in Session variable SelectedCandidateID
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("InterviewSchedule_Schedule")]
        public async Task<ActionResult> Schedule(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Schedule" });
            }

            var interview = await db.Interviews.FindAsync(id);
            if (interview == null)
            {
              
                return HttpNotFound();
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            InterviewScheduleVM vm = new InterviewScheduleVM
            {
                InterviewID = (int)id,
                SlotType = interview.SlotType,
                VacID = interview.VacID

            };

            if (TempData["ListType"] != null)
            {
                vm.ListType = (string)TempData["ListType"]; 
            }
            

            ViewBag.InterviewID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> Schedule(InterviewScheduleVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.InterviewID = vm.InterviewID;

            if (ModelState.IsValid)
            {
                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID is required. Make necessary corrections to continue";
                    return View(vm);
                }


                if (vm.SlotType == null || vm.InterviewDate == null || vm.StartTime == null || vm.Duration == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The slot type, interview date and startime are required. Duration must not be zero";
                    return View(vm);
                }

                //get the interview
                var interview = await db.Interviews.FindAsync(vm.InterviewID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview ID was not found. Operation aborted";
                    return View(vm);
                }

                //if the slot type is Single, check to ensure there is no other candidate scheduled in the same slot
                if (vm.SlotType == "Single")
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Single slot interviews cannot be scheduled in bulk";
                    return View(vm);
                }


                //correct the value of Start Time to avoid out of range errors
                if (vm.StartTime != null)
                {
                    if (vm.InterviewDate == null)
                    {
                        vm.InterviewDate = DateTime.Now;
                    }
                    //corect the start time to be from the same date as Interview Date
                    DateTime date = (DateTime)vm.InterviewDate;
                    DateTime time = (DateTime)vm.StartTime;
                    var hm = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    vm.StartTime = hm;
                    vm.EndTime = hm.AddMinutes(vm.Duration);
                }

                if (vm.ListType == "Application IDs")
                {
                    vm.ApplicantList = (List<int>)Session["ApplicantList"];
                    await ScheduleByApplicantID(vm);
                    Session["ApplicantList"] = null;
                    
                }
                else
                {
                    vm.SelectedCandidateID = (string)Session["SelectedCandidates"];
                    await ScheduleByCandidateID(vm);
                    Session["SelectedCandidates"] = null;

                }

                //if no selected applications then bailout
                if (String.IsNullOrEmpty(vm.SelectedCandidateID) && vm.ApplicantList.Count() == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No selected applicants found! Operation aborted";
                    return View(vm);
                }

                
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidates scheduled", "Bulk Schedule", (string)Session["CurrentUser"]);

                //success
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "Applications successfuly scheduled.";

                return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            return View(vm);
        }


        public async Task ModifyScheduleByCandidateID(InterviewScheduleVM vm)
        {
            var interview = await db.Interviews.FindAsync(vm.InterviewID);
            List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedCandidateID, ',');

            for (int i = 0; i < slist.Count; i++)
            {
                
                //take a candidate
                var candidateID = slist[i];
                if (candidateID == 0) continue;

                //search for the schedule
                var interviewSchedule = await (from m in db.InterviewSchedules
                           where m.CandidateID == candidateID && m.InterviewID == vm.InterviewID && m.Status == "New"
                           select m).FirstOrDefaultAsync();

                if (interviewSchedule != null)
                {

                    interviewSchedule.InterviewDate = vm.InterviewDate;
                    interviewSchedule.StartTime = vm.StartTime;
                    interviewSchedule.Duration = vm.Duration;
                    interviewSchedule.Venue = vm.Venue;
                    interviewSchedule.LastUpdateDate = DateTime.Now;
                    interviewSchedule.LastUpdatedBy = (string)Session["CurrentUser"];
                    interviewSchedule.EndTime = vm.EndTime;

                    db.Entry(interviewSchedule).State = EntityState.Modified;
                    await db.SaveChangesAsync();

                }
                else
                {
                    continue;
                }

            }
        }


        public async Task ScheduleByCandidateID(InterviewScheduleVM vm)
        {
            var interview = await db.Interviews.FindAsync(vm.InterviewID);
            List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedCandidateID, ',');

            for (int i = 0; i < slist.Count; i++)
            {
                InterviewSchedule interviewSchedule = new InterviewSchedule();
                //take a candidate
                var candidateID = slist[i];
                int appnID = 0;
                if (candidateID == 0) continue;

                //if there is a vacancy, then application must be specified
                if (interview.VacID != null || interview.VacID > 0)
                {
                    //the application must be for the specified vacancy
                    if (!ORSDataProvider.IsVacancyCandidate((int)interview.VacID, candidateID))
                    {
                        continue;
                    }
                    else
                    {
                        appnID = (int)ORSDataProvider.GetVacancyApplication((int)interview.VacID, candidateID);
                    }

                }


                //check if candidate is already scheduled
                if (!ORSDataProvider.IsScheduled(vm.InterviewID, candidateID))
                {
                    //create a schedule for the candidate
                    interviewSchedule.CandidateID = candidateID;
                    if (appnID > 0)
                    {
                        interviewSchedule.AppnID = appnID;
                    }

                    interviewSchedule.InterviewID = vm.InterviewID;
                    interviewSchedule.InterviewDate = vm.InterviewDate;
                    interviewSchedule.StartTime = vm.StartTime;
                    interviewSchedule.Duration = vm.Duration;
                    interviewSchedule.Venue = vm.Venue;
                    interviewSchedule.CreateDate = DateTime.Now;
                    interviewSchedule.CreatedBy = (string)Session["CurrentUser"];
                    interviewSchedule.Status = "New";
                    interviewSchedule.EndTime = vm.EndTime;

                    db.InterviewSchedules.Add(interviewSchedule);
                    try
                    {
                        await db.SaveChangesAsync(); //save all changes
                    }
                    catch
                    {
                        db.InterviewSchedules.Remove(interviewSchedule);
                        continue;
                    }


                    if (appnID > 0)
                    {
                        //update the status of the application from Shortlisted to Interviewing
                        Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == appnID);
                        if (ap != null)
                        {
                            ap.Status = "Interviewing";
                            //ap.StageStatus = ORSDataProvider.GetInterviewType(vm.InterviewID) + ": Scheduled";
                            ap.StageStatus = interview.Type;
                            db.Entry(ap).State = EntityState.Modified;
                        }
                    }
                    else
                    {
                        List<int> vacList = ORSDataProvider.GetPlanVacList(vm.InterviewID);
                        //set the applications of the candidate
                        var model = await (from m in db.vAppnShortlistings
                                     from v in vacList
                                     where m.CandidateID == candidateID && m.VacID == v
                                     select m.AppnID).ToListAsync();
                        for (int j = 0; j < model.Count(); j++)
                        {
                            var apnID = model[j];
                            Appn ap = db.Appns.Find(apnID);
                            if (ap != null)
                            {
                                ap.Status = "Interviewing";
                                ap.StageStatus = interview.Type;
                                db.Entry(ap).State = EntityState.Modified;
                            }
                        }
                    }

                    //update the interview plan status 
                    //if all eligible candidates or applications have been 
                    interview.InterviewStatus = "Scheduled";
                    db.Entry(interview).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }
            }
        }

        public async Task ScheduleByApplicantID(InterviewScheduleVM vm)
        {
            var interview = await db.Interviews.FindAsync(vm.InterviewID);
            if (interview == null)
            {
                return;
            }
            List<int> applicantList = vm.ApplicantList;
            for (int i = 0; i < applicantList.Count(); i++)
            {
                Appn ap = db.Appns.Find(applicantList[i]);
                if (ap != null)
                {
                    int candidateID = ap.CandidateID;
                    if (!ORSDataProvider.IsScheduled(vm.InterviewID, candidateID))
                    {
                        InterviewSchedule interviewSchedule = new InterviewSchedule();
                        interviewSchedule.CandidateID = candidateID;
                        interviewSchedule.AppnID = ap.AppnID;

                        interviewSchedule.InterviewID = vm.InterviewID;
                        interviewSchedule.InterviewDate = vm.InterviewDate;
                        interviewSchedule.StartTime = vm.StartTime;
                        interviewSchedule.Duration = vm.Duration;
                        interviewSchedule.Venue = vm.Venue;
                        interviewSchedule.CreateDate = DateTime.Now;
                        interviewSchedule.CreatedBy = (string)Session["CurrentUser"];
                        interviewSchedule.Status = "New";
                        interviewSchedule.EndTime = vm.EndTime;

                        db.InterviewSchedules.Add(interviewSchedule);

                        try
                        {
                            await db.SaveChangesAsync();
                        }
                        catch
                        {
                            db.InterviewSchedules.Remove(interviewSchedule);
                            continue;
                        }

                        //update application
                        ap.Status = "Interviewing";
                        ap.StageStatus = interview.Type;
                        db.Entry(ap).State = EntityState.Modified;
                        db.SaveChanges();

                    }
                }
            }
            //update the interview plan status 
            //if all eligible candidates or applications have been 
            interview.InterviewStatus = "Scheduled";
            db.Entry(interview).State = EntityState.Modified;
            await db.SaveChangesAsync();
        }


        public async Task ModifyScheduleByApplicantID(InterviewScheduleVM vm)
        {
            var interview = await db.Interviews.FindAsync(vm.InterviewID);
            if (interview == null)
            {
                return;
            }
            List<int> applicantList = vm.ApplicantList;
            for (int i = 0; i < applicantList.Count(); i++)
            {
                Appn ap = db.Appns.Find(applicantList[i]);
                if (ap != null)
                {
                    int candidateID = ap.CandidateID;

                    //search for the schedule
                    var interviewSchedule = await (from m in db.InterviewSchedules
                                             where m.AppnID == ap.AppnID && m.InterviewID == vm.InterviewID && m.Status == "New"
                                             select m).FirstOrDefaultAsync();

                    if (interviewSchedule != null)
                    {

                        interviewSchedule.InterviewDate = vm.InterviewDate;
                        interviewSchedule.StartTime = vm.StartTime;
                        interviewSchedule.Duration = vm.Duration;
                        interviewSchedule.Venue = vm.Venue;
                        interviewSchedule.LastUpdateDate = DateTime.Now;
                        interviewSchedule.LastUpdatedBy = (string)Session["CurrentUser"];
                        interviewSchedule.EndTime = vm.EndTime;

                        db.Entry(interviewSchedule).State = EntityState.Modified;
                        await db.SaveChangesAsync();

                    }
                    else
                    {
                        continue;
                    }

                }
            }

        }


        /// <summary>
        /// Initiates all interview schedules in an interview plan
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        //GET: InterviewSchedule/InitiateAll/1
        [CustomAuthorize("InterviewSchedule_InitiateAll")]
        public ActionResult InitiateAll(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Initiate" });
            }
            int userID = (int)Session["CurrentUserID"];
            //check if allowed to initiate
            if (!ORSDataProvider.IsInterviewAdmin((int)id, userID))
            {
                //return an error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You do not have sufficient privileges to initiate this interview",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Scheduler",
                    ControllerName2 = "InterviewSchedule",
                    ObjectRouteValues2 = new { id = (int)id },
                    Prompt = "The operation is aborted",
                    Title = "Insufficient Privileges Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            ConfirmVM vm = new ConfirmVM
            {
                InterviewID = (int)id,
                MessagePrompt = "Initiating a scheuled interview enables interviewers to start scoring.  This action will initiate all schedules for the selected interview! Are you sure you want to continue?",
                ConfirmAction = false
            };
            ViewBag.Message = vm.MessagePrompt;
            ViewBag.InterviewID = id;
            ViewBag.PlanID = ORSDataProvider.GetPlanID((int)id);
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }


        //HTTP POST: InterviewSchedule/InitiateAll/1

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> InitiateAll(ConfirmVM vm)
        {
            ViewBag.InterviewID = vm.InterviewID;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.Message = vm.MessagePrompt;

            if (ModelState.IsValid)
            {
                if (ORSDataProvider.GetInterviewerCount(vm.InterviewID) == 0)
                {
                    string msg = "There are no interviewers assigned to this interview!  You cannot initiate this schedule";
                    TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Interview Initiation Error", "The operation is aborted", true, "Schedules", "ViewSchedule", "InterviewSchedule", new { id = vm.InterviewID });
                    return RedirectToAction("ShowError", "Error", new { });
                }

                if (vm.ConfirmAction)  //if confirmed
                {
                    var model = await (from m in db.InterviewSchedules
                                where m.InterviewID == vm.InterviewID
                                select m).ToListAsync();

                    for (int i=0; i<model.Count; i++)
                    {
                        InterviewSchedule schedule = model[i];
                        if (schedule.Status != "Initiated" && schedule.Status != "Complete")
                        {
                            schedule.Status = "Initiated";

                            db.Entry(schedule).State = EntityState.Modified;
                            //create the score sheets
                            var bResult = CreateScoreSheet(vm.InterviewID, schedule.ScheduleID);
                        }

                    }

                    try
                    {
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Schedules for " + vm.InterviewID + " initiated", "Schedule", (string)Session["CurrentUser"]);

                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = e.Message;
                        return View(vm);
                    }

                    return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });
                }
                else
                {
                    int planID = ORSDataProvider.GetPlanID(vm.InterviewID);
                    return RedirectToAction("ViewInterviews", "Interview", new { id = planID });
                }

            }
            else
            {

                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }


            return View(vm);
        }

        /// <summary>
        /// Initiates a particular schedule
        /// </summary>
        /// <param name="id">ScheduleID</param>
        /// <returns></returns>
        [CustomAuthorize("InterviewSchedule_Initiate")]
        public async Task<ActionResult> Initiate(int id)
        {
            InterviewSchedule schedule = await db.InterviewSchedules.FirstOrDefaultAsync(it => it.ScheduleID == id);

            if (schedule == null)
            {
                return HttpNotFound();
            }

            //check if allowed to initiate
            if (!ORSDataProvider.IsInterviewAdmin(schedule.InterviewID, (int)Session["CurrentUserID"]))
            {
                //return an error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You do not have sufficient privileges to initiate this interview",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Scheduler",
                    ControllerName2 = "InterviewSchedule",
                    ObjectRouteValues2 = new { id = schedule.InterviewID },
                    Prompt = "The operation is aborted",
                    Title = "Insufficient Privileges Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }



            ConfirmVM vm = new ConfirmVM
            {
                InterviewID = schedule.InterviewID,
                ScheduleID = schedule.ScheduleID,
                MessagePrompt = "",
                ConfirmAction = false
            };
            ViewBag.MessagePrompt = "This action will give interviewers access to the selected schedule. Interviewers may start scoring.  Do you want to continue?";
            ViewBag.InterviewID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }


        //HTTP POST: InterviewSchedule/InitiateAll/1

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> Initiate(ConfirmVM vm)
        {
            ViewBag.InterviewID = vm.InterviewID;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                //check if allowed to initiate
                if (!ORSDataProvider.IsInterviewAdmin(vm.InterviewID, (int)Session["CurrentUserID"]))
                {
                    //return an error
                    ErrorVM e = new ErrorVM
                    {

                        ErrorMessage = "You do not have sufficient privileges to initiate this interview",
                        LinkText1 = "Home",
                        ActionName1 = "Index",
                        ControllerName1 = "Home",
                        ObjectRouteValues1 = new { },
                        LinkText2 = "Back",
                        ActionName2 = "Scheduler",
                        ControllerName2 = "InterviewSchedule",
                        ObjectRouteValues2 = new { id = vm.InterviewID },
                        Prompt = "The operation is aborted",
                        Title = "Insufficient Privileges Error",
                        ErrorID = 1

                    };
                    TempData["ErrorObject"] = e;
                    return RedirectToAction("ShowError", "Error", new { });
                }

                if (ORSDataProvider.GetInterviewerCount(vm.InterviewID) == 0)
                {
                    string msg = "There are no interviewers assigned to this interview!  You cannot initiate this schedule";
                    TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Interview Initiation Error", "The operation is aborted", true,"Schedules","ViewSchedule","InterviewSchedule",new { id = vm.InterviewID });
                    return RedirectToAction("ShowError", "Error", new { });
                }

                if (vm.ConfirmAction)  //if confirmed
                {


                    var model = await (from m in db.InterviewSchedules
                                 where m.InterviewID == vm.InterviewID  && m.ScheduleID == vm.ScheduleID
                                 select m).ToListAsync();

                    for (int i = 0; i < model.Count; i++)
                    {
                        InterviewSchedule schedule = model[i];
                        if (schedule.Status != "Initiated"  && schedule.Status != "Complete")
                        {
                            schedule.Status = "Initiated";

                            db.Entry(schedule).State = EntityState.Modified;
                            //create the score sheets
                            var bResult = await CreateScoreSheet(vm.InterviewID, schedule.ScheduleID);

                            //send notification to interviewers
                            await SendInterviewerNotifications (vm.InterviewID, schedule.ScheduleID);
                        }
        
                    }

                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = e.Message;
                        return View(vm);
                    }
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Schedule " + vm.ScheduleID + " initiated", "Schedule", (string)Session["CurrentUser"]);

                    return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });
                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The action was not confirmed! Operation aborted";
                    return View(vm);
                }

            }
            else
            {

                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }


            return View(vm);
        }

        private async Task SendInterviewerNotifications(int interviewID, int scheduleID)
        {
            using (BORDBEntities db = new BORDBEntities())
            {
                var interviewers = await (from m in db.InterviewSchedules
                                   from n in db.Interviewers
                                   from s in db.Suppliers
                                   where m.InterviewID == interviewID && m.ScheduleID == scheduleID && n.InterviewID == m.InterviewID && n.SupplierID == s.SupplierID
                                   select new
                                   {
                                       s.ContactEmail,
                                       s.SupplierName,
                                       s.ContactName,
                                       s.Username,
                                       m.InterviewDate,
                                       m.StartTime,
                                       m.CandidateID,
                                       n.SupplierID
                                   }).ToListAsync();
                for (int i = 0; i < interviewers.Count(); i++)
                {

                    string message = $"You have been nominated as an interviewer on {interviewers[i].InterviewDate} starting at {interviewers[i].StartTime} for candidate {interviewers[i].CandidateID}";
                    Notification n = new Notification
                    {
                        Message = message,
                        MessageType = "Notice",
                        NotificationDate = DateTime.Now,
                        ReadStatus = false,
                        Subject = "Interview Notice",
                        Username = interviewers[i].Username,
                        UserID = interviewers[i].SupplierID,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        Status = "Active"
                        

                    };

                    db.Notifications.Add(n);
                    


                }
                await db.SaveChangesAsync();

            }
        }


        [ValidateInput(false)]
        public ActionResult gvAppnPartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {
            //GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page
            //Get all selected keys from e.CustomArgs on GridView callback
            /*
            if (Request.Params["selectedIDs"] != null)
            {
                string _selectedIDs = Request.Params["selectedIDs"];
                Session["SelectedList"] = _selectedIDs;
            }
            */
            //Session["SelectedList"] = selectedAllIDs;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;

            var model = from m in db.vAppnShortlistings
                        select m;

            //check if there are any filtered items
            if (Session["ScheduleList"] != null)
            {
                List<int> listCommon = (List<int>)Session["ScheduleList"];

                if (listCommon.Count() > 0)
                {
                    model = from m in db.vAppnShortlistings
                            from n in listCommon.ToList()
                            where m.AppnID == n
                            select m;
                }
                else
                {
                    model = from m in db.vAppnShortlistings
                            where m.AppnID == 0
                            select m;
                }

            }

            return PartialView("_gvAppnPartial", model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvApplicantPartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {
            //GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page
            //Get all selected keys from e.CustomArgs on GridView callback
            /*
            if (Request.Params["selectedIDs"] != null)
            {
                string _selectedIDs = Request.Params["selectedIDs"];
                Session["SelectedList"] = _selectedIDs;
            }
            */
            
            //Session["SelectedList"] = selectedAllIDs;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;
            bool newSchedules = true;
            var shortAppns = from m in db.vAppnShortlistings
                             where m.Status == "Received" && m.StageStatus == "Shortlisted" && (bool)m.FSelected
                             group m by m.CandidateID into candGrp
                             select new
                             {
                                 CandidateID = candGrp.Key
                             };

            if (Session["NewSchedules"] != null)
            {
                newSchedules = (bool)Session["NewSchedules"];
            }
             if (!newSchedules)
            {

                shortAppns = from m in db.vAppnShortlistings
                             where m.Status == "Interviewing" && (bool)m.FSelected
                             group m by m.CandidateID into candGrp
                             select new
                             {
                                 CandidateID = candGrp.Key
                             };
            }
            

            var model = from m in db.Candidates
                        from n in shortAppns
                        where m.CandidateID == n.CandidateID
                        select m;


            //check if there are any filtered items. if so then that is what is displayed
            List<int> listCommon = (List<int>)Session["ApplicantList"];
            if (listCommon.Count() > 0)
            {
                model = from m in db.Candidates
                        from n in listCommon
                        where m.CandidateID == n
                        select m;
            }
            else
            {
                int vacID = 0;
                if (Session["VacID"] != null) {
                    vacID = (int)Session["VacID"];
                };
                /*
                if (vacID > 0)
                {
                    */
                    model = from m in db.Candidates
                            from n in shortAppns
                            from x in db.vAppnShortlistings
                            where m.CandidateID == n.CandidateID && m.CandidateID == x.CandidateID && x.VacID == vacID
                            select m;
                    /*
                }
                else
                {
                    model = from m in db.Candidates
                            where m.CandidateID == 0
                            select m;
                }
                */
            }

            return PartialView("_gvApplicantPartial", model.ToList());
        }

        #endregion Scheduler

        #region Invitations

        /// <summary>
        /// Creates notifications for all scheduled applicants for a selected interview plan
        /// Also formats a PDF invitation letter for the same
        /// </summary>
        /// <param name="id">Interview ID</param>
        /// <returns>View</returns>
        [CustomAuthorize("InterviewSchedule_Invitations")]
        public ActionResult Invitations(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Invitations" });
            }

            InvitationVM vm = new InvitationVM
            {
                InterviewID = (int)id,
                SendMail = true,
                SendNotification = true
            };

            ViewBag.InterviewID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> Invitations(InvitationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                //send notifications
                if (vm.SendNotification)
                {
                    
                    var model = from m in db.InterviewSchedules
                                from n in db.Appns
                                from v in db.Vacs
                                where m.InterviewID == vm.InterviewID  && n.AppnID == m.AppnID  && n.VacID == v.VacID
                                select new {
                                n.AppnID,
                                n.UserID,
                                n.UserName,
                                n.VacID,
                                v.VacRef,
                                v.Description,
                                m.InterviewDate,
                                m.StartTime,
                                m.Venue,
                                m.Duration,
                                m.InterviewID
                                
                                };

                    //for each scheduleed item
                    
                    for (int i=0; i < model.ToList().Count; i++)
                    {
                        Notification notification = new Notification();
                        notification.UserID = model.ToList()[i].UserID;
                        notification.Username = model.ToList()[i].UserName;
                        notification.Subject = "Interview Invitation";
                        notification.ReadStatus = false;
                        notification.Message = vm.Comment;
                        notification.MessageType = "First Interview";
                        notification.LinkID = model.ToList()[i].InterviewID;
                        notification.ReadStatus = false;

                        db.Notifications.Add(notification);
                        await db.SaveChangesAsync();
                    }

                    return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });
                }

                //send mail
                if (vm.SendMail)
                {

                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        /// <summary>
        /// Used to invite a single scheduled applicant
        /// </summary>
        /// <param name="id">Schedule ID</param>
        /// <returns></returns>
        
        [CustomAuthorize("InterviewSchedule_Invite")]
        public async Task<ActionResult> Invite(int id)
        {
            InterviewSchedule sched = await db.InterviewSchedules.FirstOrDefaultAsync(it => it.ScheduleID == id);
            if (sched == null)
            {
                return HttpNotFound();
            }

            InvitationVM vm = new InvitationVM
            {
                InterviewID = (int)sched.InterviewID,
                SendMail = true,
                SendNotification = true,
                ScheduleID = id
            };

            ViewBag.InterviewID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> Invite(InvitationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                //send notifications
                if (vm.SendNotification)
                {

                    var schedules = (from m in db.InterviewSchedules
                                from n in db.Appns
                                from v in db.Vacs
                                where m.ScheduleID == vm.ScheduleID && m.InterviewID == vm.InterviewID && n.AppnID == m.AppnID && n.VacID == v.VacID
                                select new
                                {
                                    n.AppnID,
                                    n.UserID,
                                    n.UserName,
                                    n.VacID,
                                    v.VacRef,
                                    v.Description,
                                    m.InterviewDate,
                                    m.StartTime,
                                    m.Venue,
                                    m.Duration,
                                    m.InterviewID

                                }).ToList();

                    //for each scheduleed item

                    for (int i = 0; i < schedules.Count; i++)
                    {
                        Notification notification = new Notification();
                        notification.UserID = schedules[i].UserID;
                        notification.Username = schedules[i].UserName;
                        notification.Subject = "Interview Invitation";
                        notification.ReadStatus = false;
                        notification.Message = vm.Comment;
                        notification.MessageType = "First Interview";
                        notification.LinkID = schedules[i].InterviewID;
                        notification.ReadStatus = false;
                        notification.CreateDate = DateTime.Now;
                        notification.CreatedBy = (string)Session["CurrentUser"];

                        db.Notifications.Add(notification);
                        
                    }
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch(Exception ex)
                    {
                        Log.Error(ex, "Failed to save notifications for scheduled interviews");
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Failed to save notifications for scheduled interviews";
                        return View(vm);
                    }
                    

                    return RedirectToAction("ViewSchedule", new { id = vm.InterviewID });
                }

                //send mail
                if (vm.SendMail)
                {
                    if (!(bool)SecurityDataProvider.EmailOn())
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Configuration setting for email says it is turned off. Please configure email and change setting on!";
                        return View(vm);
                    }

                    var schedules = (from m in db.InterviewSchedules
                                     from n in db.Appns
                                     from v in db.Vacs
                                     where m.ScheduleID == vm.ScheduleID && m.InterviewID == vm.InterviewID && n.AppnID == m.AppnID && n.VacID == v.VacID
                                     select new
                                     {
                                         n.AppnID,
                                         n.UserID,
                                         n.UserName,
                                         n.Email,
                                         n.VacID,
                                         v.VacRef,
                                         v.Description,
                                         m.InterviewDate,
                                         m.StartTime,
                                         m.Venue,
                                         m.Duration,
                                         m.InterviewID

                                     }).ToList();

                    //for each scheduleed item

                    for (int i = 0; i < schedules.Count; i++)
                    {
                        NotificationVM notification = new NotificationVM();
                        notification.UserID = schedules[i].UserID;
                        notification.Username = schedules[i].UserName;
                        notification.Subject = "Interview Invitation";
                        notification.ReadStatus = false;
                        notification.Message = vm.Comment;
                        notification.MessageType = "First Interview";
                        notification.LinkID = schedules[i].InterviewID;
                        notification.ReadStatus = false;

                        var result = await SendNotificationsAsync(notification);
                        if (result == false)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = $"The email notification for {schedules[i].UserName} could not be sent. Operation aborted!";
                            return View(vm);
                        }

                    }

                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        #endregion Invitations


        #region Assessment


        //GET: /InterviewSchedule/CreateAssessmentSheet/1
        /// <summary>
        /// Create assessment sheets for the scheduled ID
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("InterviewSchedule_CreateAssessmentSheet")]
        public ActionResult CreateAssessmentSheet(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Assessment Sheet" });
            }
            SSVM vm = new SSVM
            {
                InterviewID = (int)id
            };
            ViewBag.InterviewID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> CreateAssessmentSheet(SSVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Interview plan not selected. Operation aborted";
                    return View(vm);
                }

                if (!vm.Confirm)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Operation not confirmed";
                    return View(vm);
                }

                var bResult = true;

                if (vm.InterviewerID == null)
                {
                    if (vm.ScheduleID == null)
                    {
                        bResult = CreateScoreSheet(vm.InterviewID);
                    }
                    else
                    {
                        bResult = await CreateScoreSheet(vm.InterviewID, (int)vm.ScheduleID);

                    }
                }
                else
                {
                    if (vm.ScheduleID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Selecting the interviewer requires selecting a schedule";
                        return View(vm);
                    }
                    else
                    {
                        bResult = await CreateScoreSheet(vm.InterviewID, (int)vm.ScheduleID, (int)vm.InterviewerID);
                    }
                }

                if (!bResult)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The sheets failed to be created. Operation aborted";
                    return View(vm);
                }

                int planID = ORSDataProvider.GetPlanID(vm.InterviewID);
                return RedirectToAction("ViewInterviews","Interview", new { id = planID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";

            }

            return View(vm);

        }



        #endregion Assessment


        #region Aggregates

        /// <summary>
        /// Perform aggregating of scores for the scheduled interview and show the results
        /// </summary>
        /// <param name="id">SchedureID</param>
        /// <returns></returns>
        /// HTTPGET: /InterviewSchedule/CreateAgrregate/1
        [CustomAuthorize("InterviewSchedule_CreateAggregate")]
        public async Task<ActionResult> CreateAggregate(int id)
        {
            //first get all the score sheets and use LINQ to perform the aggregation
            decimal? previousScore = 0;
            decimal? contribution = 0;

            ScoreSheet ss = db.ScoreSheets.Find(id);
            if (ss == null)
            {
                return HttpNotFound();
            }

            InterviewSchedule interviewSched = await db.InterviewSchedules.FirstOrDefaultAsync(it => it.ScheduleID == id);

            if (interviewSched == null)
            {
                return HttpNotFound();
            }

            //check if interview requires a previous interview score
            if (ORSDataProvider.InterviewRequiresPreviousScore(interviewSched.InterviewID))
            {
                int prevInterviewID = ORSDataProvider.GetPreviousScoreInterview(interviewSched.InterviewID);
                contribution = ORSDataProvider.GetPreviousScoreContribution(prevInterviewID);
                if (contribution == null)
                    contribution = 0;
                //check if there is an application
                if (interviewSched.AppnID != null)
                {
                    //search for the score of the previous interview
                    //first get the schedule
                    int? scheduleID = ORSDataProvider.GetSchedule(prevInterviewID, (int)interviewSched.AppnID);

                    //then get the average score
                    if (scheduleID != null)
                    {
                        previousScore = ORSDataProvider.GetScheduleAggregateScore((int)scheduleID);
                    }
                }
            }




            var model = await (from m in db.ScoreSheets
                         where m.ScheduleID == id
                         orderby m.TotalScore
                         group m by m.ScheduleID into scheduleGroup
                         select new
                         {
                             ScheduleID = scheduleGroup.Key,
                             AverageScore = scheduleGroup.Average(p => p.TotalScore),
                             MinScore = scheduleGroup.Min(p => p.TotalScore),
                             MaxScore = scheduleGroup.Max(p => p.TotalScore),
                             SDScore = CalculateStdDev(id)

                         }).ToListAsync();

            AggregateScoreVM vm = new AggregateScoreVM
            {
                ScheduleID = model[0].ScheduleID,
                InterviewID = ORSDataProvider.GetScheduledInterviewID(id),
                AverageScore = model[0].AverageScore,
                MinScore = model[0].MinScore,
                MaxScore = model[0].MaxScore,
                SDScore = (decimal)model[0].SDScore,
                PrevInterviewScore = previousScore,
                Contribution = contribution,
                FinalAverageScore = contribution * previousScore / 100 + model[0].AverageScore * (100 - contribution) / 100

            };

            //check if aggregate already exists
            AggregateScore ag = await db.AggregateScores.FirstOrDefaultAsync(it => it.ScheduleID == id);

            if (ag != null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "An aggregate already exists for the selected schedule. Saving the values will replace existing values";
            }
            else
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "";
            }


            return View(vm);
        }


        //HTTPPOST: /InterviewSchedule/CreateAggregate/1
        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> CreateAggregate(AggregateScoreVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                AggregateScore aggregateScore = new AggregateScore
                {
                    ScheduleID = vm.ScheduleID,
                    AverageScore = vm.AverageScore,
                    MinScore = vm.MinScore,
                    MaxScore = vm.MaxScore,
                    SDScore = vm.SDScore,
                    ApprovalStatus = "New",
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.AggregateScores.Add(aggregateScore);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ErrorMessage = e.Message;
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                return RedirectToAction("ViewSchedules", new { id = vm.InterviewID });
            }
            else
            {
                ViewBag.ErrorMessage = "There validation errors. Operation aborted";
                ViewBag.ProcessResult = false;
            }

            return View(vm);
        }


        /// <summary>
        /// View aggregate score sheet for the selected interview plan
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("InterviewSchedule_Aggregates")]
        public async Task<ActionResult> Aggregates(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Aggregates" });
            }

            Session["InterviewID"] = (int)id;
            var model = await (from m in db.AggregateScores
                        from n in db.InterviewSchedules
                        from x in db.Candidates
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == (int)id & n.CandidateID == x.CandidateID
                        select new ScoresListVM
                        {
                            ScheduleID = m.ScheduleID,
                            MinScore = m.MinScore,
                            MaxScore = m.MaxScore,
                            AverageScore = m.AverageScore,
                            SDScore = m.SDScore,
                            InterviewDate = (DateTime)n.InterviewDate,
                            Ranking = m.Ranking,
                            Assessment = m.Assessment,
                            Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                        }).ToListAsync();
            ViewBag.InterviewID = (int)id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(model);
        }


        [ValidateInput(false)]
        public ActionResult gvScorePartial(int? id)
        {

            if (id == null)
            {
                if (Session["InterviewID"] != null)
                {
                    id = (int)Session["InterviewID"];
                }
                else
                {
                    Session["InterviewID"] = 0;
                    id = 0;
                }
            }

            var model = from m in db.AggregateScores
                        from n in db.InterviewSchedules
                        from x in db.Candidates
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == id & n.CandidateID == x.CandidateID
                        select new
                        {
                            m.ScheduleID,
                            m.MinScore,
                            m.MaxScore,
                            m.AverageScore,
                            m.SDScore,
                            n.InterviewDate,
                            m.Ranking,
                            m.Assessment,
                            Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                        };


            return PartialView("_gvScorePartial", model.ToList());

        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScorePartialDelete(System.Int32 Id)
        {
            var model = db.AggregateScores;
            var scheduleID = 0;
            var interviewID = 0;

            if (Id >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.Id == Id);
                    if (item != null)
                    {
                        scheduleID = item.ScheduleID;
                        model.Remove(item);
                    }

                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            interviewID = ORSDataProvider.GetScheduledInterviewID(scheduleID);

            ViewBag.InterviewID = interviewID;
            var model1 = from m in db.AggregateScores
                         from n in db.InterviewSchedules
                         from x in db.Candidates
                         where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID & n.CandidateID == x.CandidateID
                         select new
                         {
                             m.ScheduleID,
                             m.MinScore,
                             m.MaxScore,
                             m.AverageScore,
                             m.SDScore,
                             n.InterviewDate,
                             m.Ranking,
                             m.Assessment,
                             Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                         };

            return PartialView("_gvScorePartial", model1.ToList());
        }



        #endregion Aggregates




        #region Helpers

        /// <summary>
        /// for sending out notifications by email
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>

        private async Task<bool> SendNotificationsAsync(NotificationVM vm)
        {
            try
            {
                if ((bool)SecurityDataProvider.EmailOn())
                {
                    string email = vm.Email;
                    var user = UserManager.FindByEmailAsync(email);
                    string messageBody = String.Format("TYPE:NOTIFYMSG1:{0}HREF:<a href=#></a>MSG2:{1}URL:{2}", vm.MessageType, vm.Message, vm.Url);
                    //"TYPE:RESETMSG1:Please reset your password by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Reset Password Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl
                    await UserManager.SendEmailAsync((user.Id).ToString(), vm.Subject, messageBody);

                }
                return true;
            }
            catch(Exception ex)
            {
                Log.Error(ex, "Failed to send email notifications");
                return false;
            }
            
            //return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// creates score sheets for a scheduled interview for all assigned interviewers
        /// </summary>
        /// <param name="interviewID">interview plan</param>
        /// <param name="scheduleID">schedule</param>
        public async Task<bool> CreateScoreSheet(int interviewID , int scheduleID)
        {
            var errorMessage = "";
            
            //based on the score template, create a score sheet for this schedule
            //Get the score templates and sections
            var scoreTemplate = await (from n in db.Interviews
                                 from m in db.ScoreTemplates
                                 from p in db.ScoreSections
                                 where n.ScoreTemplateID == m.TemplateID && m.TemplateID == p.TemplateID && n.InterviewID == interviewID
                                 orderby p.SectionNumber, p.SectionID
                                 select p).ToListAsync();



            var scoreSubSections = await (from n in db.Interviews
                                    from m in db.ScoreTemplates
                                    from p in db.ScoreSections
                                    from s in db.ScoreSubSections
                                    where n.ScoreTemplateID == m.TemplateID && m.TemplateID == p.TemplateID && n.InterviewID == interviewID && p.SectionID == s.SectionID
                                    orderby p.SectionNumber, p.SectionID, s.SubSectionNumber, s.SubSectionID
                                    select new { p.SectionNumber, p.SectionID, s.SubSectionNumber, s.SubSectionID, s.Description, s.SubSectionScore }).ToListAsync();


            var subsections = await (from n in db.Interviews
                               from m in db.ScoreTemplates
                               from r in db.ScoreSections
                               from s in db.ScoreSubSections
                               where n.ScoreTemplateID == m.TemplateID && m.TemplateID == r.TemplateID && n.InterviewID == interviewID && r.SectionID == s.SectionID
                               orderby r.SectionNumber, r.SectionID
                               group new { r, s } by new { r.SectionNumber, r.SectionID } into grp
                               select new
                               {

                                   grp.Key.SectionNumber,
                                   grp.Key.SectionID,
                                   SubsectionCount = grp.Count()
                               }).ToListAsync();



            //if no templates, bail out
            if (scoreTemplate.Count == 0)     
                return false;
            

            var interviewers = await (from m in db.Interviewers
                                      from n in db.Suppliers
                                where m.InterviewID == interviewID && m.SupplierID == n.SupplierID
                                select new { 
                                m.InterviewerID,
                                n.UserID,
                                n.Username,
                                n.SupplierName,
                                n.ContactEmail
                                }).ToListAsync();

            for (int i = 0; i < interviewers.Count; i++)
            {

                //create a score sheet

                ScoreSheet ss = new ScoreSheet();
                var sections = scoreTemplate.Count();

                ss.ScheduleID = scheduleID;
                ss.InterviewerID = interviewers[i].InterviewerID;


                ss.ShowSectionA = sections >= 1 ? true : false;
                ss.ShowSectionB = sections >= 2 ? true : false;
                ss.ShowSectionC = sections >= 3 ? true : false;
                ss.ShowSectionD = sections >= 4 ? true : false;
                ss.ShowSectionE = sections >= 5 ? true : false;
                ss.ShowSectionF = sections >= 6 ? true : false;
                ss.ShowSectionG = sections >= 7 ? true : false;

                ss.SectionADesc = sections >= 1 ? scoreTemplate[0].Description : "";
                ss.SectionBDesc = sections >= 2 ? scoreTemplate[1].Description : "";
                ss.SectionCDesc = sections >= 3 ? scoreTemplate[2].Description : "";
                ss.SectionDDesc = sections >= 4 ? scoreTemplate[3].Description : "";
                ss.SectionEDesc = sections >= 5 ? scoreTemplate[4].Description : "";
                ss.SectionFDesc = sections >= 6 ? scoreTemplate[5].Description : "";
                ss.SectionGDesc = sections >= 7 ? scoreTemplate[6].Description : "";

                ss.SectionAMax = sections >= 1 ? scoreTemplate[0].SectionScore : 0;
                ss.SectionBMax = sections >= 2 ? scoreTemplate[1].SectionScore : 0;
                ss.SectionCMax = sections >= 3 ? scoreTemplate[2].SectionScore : 0;
                ss.SectionDMax = sections >= 4 ? scoreTemplate[3].SectionScore : 0;
                ss.SectionEMax = sections >= 5 ? scoreTemplate[4].SectionScore : 0;
                ss.SectionFMax = sections >= 6 ? scoreTemplate[5].SectionScore : 0;
                ss.SectionGMax = sections >= 7 ? scoreTemplate[6].SectionScore : 0;


                ss.TotalMaxScore = ss.SectionAMax + ss.SectionBMax + ss.SectionCMax + ss.SectionDMax + ss.SectionEMax + ss.SectionFMax + ss.SectionGMax;
                ss.Status = "None";

                int x = 0;
                int y = x;
                if (ss.ShowSectionA)
                {
                    
                    //feel subsections
                    ss.ShowSectionA1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionA2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionA3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionA4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionA5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionA1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionA2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionA3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionA4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionA5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionA1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionA2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionA3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionA4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionA5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }
                y = x + 1;
                x = y;
                if (ss.ShowSectionB)
                {
                    //feel subsections
                    ss.ShowSectionB1 = subsections[1].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionB2 = subsections[1].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionB3 = subsections[1].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionB4 = subsections[1].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionB5 = subsections[1].SubsectionCount >= 5 ? true : false;

                    ss.SectionB1Desc = subsections[1].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionB2Desc = subsections[1].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionB3Desc = subsections[1].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionB4Desc = subsections[1].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionB5Desc = subsections[1].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionB1Max = subsections[1].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionB2Max = subsections[1].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionB3Max = subsections[1].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionB4Max = subsections[1].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionB5Max = subsections[1].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }

                y = x + 1;
                x = y;
                if (ss.ShowSectionC)
                {
                    //feel subsections
                    ss.ShowSectionC1 = subsections[2].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionC2 = subsections[2].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionC3 = subsections[2].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionC4 = subsections[2].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionC5 = subsections[2].SubsectionCount >= 5 ? true : false;

                    ss.SectionC1Desc = subsections[2].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionC2Desc = subsections[2].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionC3Desc = subsections[2].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionC4Desc = subsections[2].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionC5Desc = subsections[2].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionC1Max = subsections[2].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionC2Max = subsections[2].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionC3Max = subsections[2].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionC4Max = subsections[2].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionC5Max = subsections[2].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }


                y = x + 1;
                x = y;
                if (ss.ShowSectionD)
                {
                    //feel subsections
                    ss.ShowSectionD1 = subsections[3].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionD2 = subsections[3].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionD3 = subsections[3].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionD4 = subsections[3].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionD5 = subsections[3].SubsectionCount >= 5 ? true : false;

                    ss.SectionD1Desc = subsections[3].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionD2Desc = subsections[3].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionD3Desc = subsections[3].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionD4Desc = subsections[3].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionD5Desc = subsections[3].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionD1Max = subsections[3].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionD2Max = subsections[3].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionD3Max = subsections[3].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionD4Max = subsections[3].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionD5Max = subsections[3].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }

                y = x + 1;
                x = y;
                if (ss.ShowSectionE)
                {
                    //feel subsections
                    ss.ShowSectionE1 = subsections[4].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionE2 = subsections[4].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionE3 = subsections[4].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionE4 = subsections[4].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionE5 = subsections[4].SubsectionCount >= 5 ? true : false;

                    ss.SectionE1Desc = subsections[4].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionE2Desc = subsections[4].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionE3Desc = subsections[4].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionE4Desc = subsections[4].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionE5Desc = subsections[4].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionE1Max = subsections[4].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionE2Max = subsections[4].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionE3Max = subsections[4].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionE4Max = subsections[4].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionE5Max = subsections[4].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }
                y = x + 1;
                x = y;
                if (ss.ShowSectionF)
                {
                    //feel subsections
                    ss.ShowSectionF1 = subsections[5].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionF2 = subsections[5].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionF3 = subsections[5].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionF4 = subsections[5].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionF5 = subsections[5].SubsectionCount >= 5 ? true : false;

                    ss.SectionF1Desc = subsections[5].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionF2Desc = subsections[5].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionF3Desc = subsections[5].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionF4Desc = subsections[5].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionF5Desc = subsections[5].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionF1Max = subsections[5].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionF2Max = subsections[5].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionF3Max = subsections[5].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionF4Max = subsections[5].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionF5Max = subsections[5].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }
                y = x + 1;
                x = y;
                if (ss.ShowSectionG)
                {
                    //feel subsections
                    ss.ShowSectionG1 = subsections[6].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionG2 = subsections[6].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionG3 = subsections[6].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionG4 = subsections[6].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionG5 = subsections[6].SubsectionCount >= 5 ? true : false;

                    ss.SectionG1Desc = subsections[6].SubsectionCount >= 1 ? scoreSubSections[x].Description : "";
                    ss.SectionG2Desc = subsections[6].SubsectionCount >= 2 ? scoreSubSections[++x].Description : "";
                    ss.SectionG3Desc = subsections[6].SubsectionCount >= 3 ? scoreSubSections[++x].Description : "";
                    ss.SectionG4Desc = subsections[6].SubsectionCount >= 4 ? scoreSubSections[++x].Description : "";
                    ss.SectionG5Desc = subsections[6].SubsectionCount >= 5 ? scoreSubSections[++x].Description : "";
                    x = y;
                    ss.SectionG1Max = subsections[6].SubsectionCount >= 1 ? scoreSubSections[x].SubSectionScore : 0;
                    ss.SectionG2Max = subsections[6].SubsectionCount >= 2 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionG3Max = subsections[6].SubsectionCount >= 3 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionG4Max = subsections[6].SubsectionCount >= 4 ? scoreSubSections[++x].SubSectionScore : 0;
                    ss.SectionG5Max = subsections[6].SubsectionCount >= 5 ? scoreSubSections[++x].SubSectionScore : 0;
                }


                ss.CreateDate = DateTime.Now;
                ss.CreatedBy = (string)Session["CurrentUser"];
                
                db.ScoreSheets.Add(ss);

                //notify interviewer
                //create notification
                Notification notfn = new Notification
                {
                    //Username = ORSDataProvider.GetInterviewerUsername(interviewers[i].InterviewerID),
                    Username = interviewers[i].Username,
                    MessageType = "Interview",
                    Message = "One of your schedules has been initiated by the interview administrator! Please log in and complete the assessment",
                    Subject = "Schedule Initiation",
                    CreateDate = DateTime.Now,
                    NotificationDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Active"
                };
                db.Notifications.Add(notfn);

            }

            //try to save
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception e)
            {
                errorMessage = e.Message;
                Log.Error(e, $"Failed to create scoresheets for {interviewers.Count()} selected interviewers! Check logs for details");
                return false;
            }

            return true;


        }


        public async Task<bool> CreateScoreSheet(int interviewID, int scheduleID, int interviewerID)
        {
            var errorMessage = "";

            //based on the score template, create a score sheet for this schedule
            //Get the score templates and sections
            var scoreTemplate = await (from n in db.Interviews
                                 from m in db.ScoreTemplates
                                 from p in db.ScoreSections
                                 where n.ScoreTemplateID == m.TemplateID && m.TemplateID == p.TemplateID && n.InterviewID == interviewID
                                 orderby p.SectionNumber, p.SectionID
                                 select p).ToListAsync();


            var scoreSubSections = await (from n in db.Interviews
                                    from m in db.ScoreTemplates
                                    from p in db.ScoreSections
                                    from s in db.ScoreSubSections
                                    where n.ScoreTemplateID == m.TemplateID && m.TemplateID == p.TemplateID && n.InterviewID == interviewID && p.SectionID == s.SectionID
                                    orderby p.SectionNumber, p.SectionID, s.SubSectionNumber, s.SubSectionID
                                    select new { p.SectionNumber, p.SectionID, s.SubSectionNumber, s.SubSectionID, s.Description, s.SubSectionScore }).ToListAsync();


            var subsections = await (from n in db.Interviews
                               from m in db.ScoreTemplates
                               from r in db.ScoreSections
                               from s in db.ScoreSubSections
                               where n.ScoreTemplateID == m.TemplateID && m.TemplateID == r.TemplateID && n.InterviewID == interviewID && r.SectionID == s.SectionID
                               orderby r.SectionNumber, r.SectionID
                               group new { r, s } by new { r.SectionNumber, r.SectionID } into grp
                               select new
                               {

                                   grp.Key.SectionNumber,
                                   grp.Key.SectionID,
                                   SubsectionCount = grp.Count()
                               }).ToListAsync();



            //if no templates, bail out
            if (scoreTemplate.Count == 0)
                return false;


            var interviewers = await (from m in db.Interviewers
                                      from n in db.Suppliers
                                where m.InterviewID == interviewID && m.InterviewerID == interviewerID && m.SupplierID == n.SupplierID
                                select new
                                {
                                    m.InterviewerID,
                                    n.Username,
                                    n.UserID,
                                    n.SupplierName,
                                    n.ContactEmail
                                }).ToListAsync();

            for (int i = 0; i < interviewers.Count; i++)
            {

                //create a score sheet

                ScoreSheet ss = new ScoreSheet();
                var sections = scoreTemplate.Count();

                ss.ScheduleID = scheduleID;
                ss.InterviewerID = interviewers[i].InterviewerID;


                ss.ShowSectionA = sections >= 1 ? true : false;
                ss.ShowSectionB = sections >= 2 ? true : false;
                ss.ShowSectionC = sections >= 3 ? true : false;
                ss.ShowSectionD = sections >= 4 ? true : false;
                ss.ShowSectionE = sections >= 5 ? true : false;
                ss.ShowSectionF = sections >= 6 ? true : false;
                ss.ShowSectionG = sections >= 7 ? true : false;

                ss.SectionADesc = sections >= 1 ? scoreTemplate[0].Description : "";
                ss.SectionBDesc = sections >= 2 ? scoreTemplate[1].Description : "";
                ss.SectionCDesc = sections >= 3 ? scoreTemplate[2].Description : "";
                ss.SectionDDesc = sections >= 4 ? scoreTemplate[3].Description : "";
                ss.SectionEDesc = sections >= 5 ? scoreTemplate[4].Description : "";
                ss.SectionFDesc = sections >= 6 ? scoreTemplate[5].Description : "";
                ss.SectionGDesc = sections >= 7 ? scoreTemplate[6].Description : "";

                ss.SectionAMax = sections >= 1 ? scoreTemplate[0].SectionScore : 0;
                ss.SectionBMax = sections >= 2 ? scoreTemplate[1].SectionScore : 0;
                ss.SectionCMax = sections >= 3 ? scoreTemplate[2].SectionScore : 0;
                ss.SectionDMax = sections >= 4 ? scoreTemplate[3].SectionScore : 0;
                ss.SectionEMax = sections >= 5 ? scoreTemplate[4].SectionScore : 0;
                ss.SectionFMax = sections >= 6 ? scoreTemplate[5].SectionScore : 0;
                ss.SectionGMax = sections >= 7 ? scoreTemplate[6].SectionScore : 0;
                ss.TotalMaxScore = ss.SectionAMax + ss.SectionBMax + ss.SectionCMax + ss.SectionDMax + ss.SectionEMax + ss.SectionFMax + ss.SectionGMax;


                int x = 0;
                if (ss.ShowSectionA)
                {
                    //feel subsections
                    ss.ShowSectionA1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionA2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionA3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionA4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionA5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionA1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionA2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionA3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionA4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionA5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionA1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionA2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionA3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionA4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionA5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }
                x = 5;
                if (ss.ShowSectionB)
                {
                    //feel subsections
                    ss.ShowSectionB1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionB2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionB3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionB4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionB5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionB1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionB2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionB3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionB4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionB5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionB1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionB2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionB3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionB4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionB5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }

                x = 10;
                if (ss.ShowSectionC)
                {
                    //feel subsections
                    ss.ShowSectionC1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionC2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionC3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionC4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionC5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionC1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionC2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionC3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionC4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionC5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionC1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionC2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionC3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionC4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionC5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }


                x = 15;
                if (ss.ShowSectionD)
                {
                    //feel subsections
                    ss.ShowSectionD1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionD2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionD3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionD4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionD5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionD1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionD2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionD3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionD4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionD5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionD1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionD2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionD3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionD4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionD5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }

                x = 20;
                if (ss.ShowSectionE)
                {
                    //feel subsections
                    ss.ShowSectionE1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionE2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionE3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionE4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionE5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionE1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionE2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionE3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionE4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionE5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionE1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionE2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionE3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionE4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionE5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }

                x = 25;
                if (ss.ShowSectionF)
                {
                    //feel subsections
                    ss.ShowSectionF1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionF2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionF3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionF4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionF5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionF1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionF2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionF3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionF4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionF5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionF1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionF2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionF3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionF4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionF5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }

                x = 30;
                if (ss.ShowSectionG)
                {
                    //feel subsections
                    ss.ShowSectionG1 = subsections[0].SubsectionCount >= 1 ? true : false;
                    ss.ShowSectionG2 = subsections[0].SubsectionCount >= 2 ? true : false;
                    ss.ShowSectionG3 = subsections[0].SubsectionCount >= 3 ? true : false;
                    ss.ShowSectionG4 = subsections[0].SubsectionCount >= 4 ? true : false;
                    ss.ShowSectionG5 = subsections[0].SubsectionCount >= 5 ? true : false;

                    ss.SectionG1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                    ss.SectionG2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                    ss.SectionG3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                    ss.SectionG4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                    ss.SectionG5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                    ss.SectionG1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                    ss.SectionG2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                    ss.SectionG3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                    ss.SectionG4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                    ss.SectionG5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                }

                ss.CreateDate = DateTime.Now;
                ss.CreatedBy = (string)Session["CurrentUser"];

                db.ScoreSheets.Add(ss);

                //notify interviewer
                //create notification
                Notification notfn = new Notification
                {
                    //Username = ORSDataProvider.GetInterviewerUsername(interviewers[i].InterviewerID),
                    Username = interviewers[i].Username,
                    MessageType = "Interview",
                    Message = "One of your schedules has been initiated by the interview administrator! Please log in and complete the assessment",
                    Subject = "Schedule Initiation",
                    CreateDate = DateTime.Now,
                    NotificationDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Active"
                };
                db.Notifications.Add(notfn);

                //try to save
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    errorMessage = e.Message;
                    Log.Error(e, $"Failed to create scoresheet for interviewer {interviewers[i].Username}");
                    return false;
                }


            }

            return true;


        }

        #region Generator


        public void GenerateQualfnSampleData()
        {
            string[] ps = new string[10] { "Buhugu PS", "North Road PS", "Greenhill Academy", "Nakasero PS",
                "Buganda Road PS", "Namugongo Boys PS", "Mother Manjeri PS", "Budadiri Boys PS", "Our Lady of Fatima PS",
            "Victoria PS"};
            string[] ss = new string[12] { "Mbale SSS", "Masaba SSS", "Nabumali HS", "Bukedi College", "Teso College Aloet",
            "Kyambogo College", "Gayaza Girls", "Seeta High School", "Uganda Matyrs SSS","Nalya SSS","St Peters College Tororo","Kisubi College"};
            string[] univ = new string[8] { "MUK", "Kyambogo University", "KIU",
                "Ndejje University", "Bugema University", "MUST", "Nkozi University", "IUIU" };
            string[] ac = new string[4] { "PS", "SS", "HS", "TS" };
            string[] courses = new string[4] { "PLE", "UCE", "UACE", "Degree" };
            string[] degres = new string[18] { "Computer Science", "Software Engineering", "Information Science", "Commerce", "Statistics", "Science in Educ", "Arts in Education", "Education", "Science in Psychology", "Medicine", "Civil Engineering", "Electrical Engineering", "Electronics and Telecommunication", "Agriculture", "Veterinary Medicine", "Science", "Arts", "Science in Zoology" };
            string[] certs = new string[3] { "Div 1", "Div 2", "Div 3" };
            string[] degs = new string[4] { "First Class", "Upper Second", "Lower Second", "Pass" };

            Qualfn q = new Qualfn();

            Random rand = new Random();

            for (int i = 1003; i < 1016; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    q.CandidateID = i;



                    if (j == 0) //PS
                    {
                        q.AcademicLevel = ac[j];
                        q.Course = courses[j];
                        q.GPA = rand.Next(4, 36);
                        q.Award = q.GPA < 12 ? "Div 1" : (q.GPA < 25 ? "Div 2" : "Div 3");
                        q.AwardInstn = "UNEB";
                        q.Instn = ps[rand.Next(0, 9)];

                    }
                    if (j == 1) //SS
                    {
                        q.AcademicLevel = ac[j];
                        q.Course = courses[j];
                        q.GPA = rand.Next(8, 53);
                        q.Award = q.GPA < 24 ? "Div 1" : (q.GPA < 39 ? "Div 2" : "Div 3");
                        q.AwardInstn = "UNEB";
                        q.Instn = ss[rand.Next(0, 11)];
                    }
                    if (j == 2) //HS
                    {
                        q.AcademicLevel = ac[j];
                        q.Course = courses[j];
                        q.GPA = rand.Next(0, 20);
                        q.Award = q.GPA > 15 ? "Div 1" : (q.GPA > 8 ? "Div 2" : "Div 3");
                        q.AwardInstn = "UNEB";
                        q.Instn = ss[rand.Next(0, 11)];
                    }

                    if (j == 3) //TS
                    {
                        q.AcademicLevel = ac[j];
                        q.Course = degres[rand.Next(0, 17)];
                        q.GPA = rand.Next(1, 5);
                        q.Award = q.GPA > 4 ? degs[0] : (q.GPA > 3 ? degs[1] : (q.GPA > 2 ? degs[2] : degs[3]));
                        q.AwardInstn = univ[rand.Next(0, 7)];
                        q.Instn = q.AwardInstn;
                    }

                    db.Qualfns.Add(q);

                    try
                    {
                        db.SaveChanges();
                    }
                    catch (Exception e)
                    {
                        var msg = e.Message;
                    }

                }

            }

            return;

        }

        public DateTime CreateDate(DateTime bd, string level, string type)
        {
            Random rand = new Random();

            DateTime hm;
            ///DateTime bd = new DateTime(2000, 3, 10);
            int sYear = 0;
            int eYear = 0;
            int sMonth = 0;
            int eMonth = 0;

            //string level = "Primary";



            switch (level)
            {
                case "PS":
                    sYear = bd.Year + 6;
                    eYear = bd.Year + 12;
                    sMonth = 2;
                    eMonth = 11;
                    break;
                case "SS":
                    sYear = bd.Year + 13;
                    eYear = bd.Year + 16;
                    sMonth = 2;
                    eMonth = 11;

                    break;
                case "HS":
                    sYear = bd.Year + 17;
                    eYear = bd.Year + 18;
                    sMonth = 2;
                    eMonth = 11;
                    break;
                case "TS":
                    sYear = bd.Year + 19;
                    eYear = bd.Year + 22;
                    sMonth = 9;
                    eMonth = 5;

                    break;
            }

            if (type == "Start")
            {
                hm = new DateTime(sYear, sMonth, rand.Next(1,30), 0, 0, 0);
            }
            else
            {
                hm = new DateTime(eYear, eMonth, rand.Next(1, 30), 0, 0, 0);
            }

            return hm;
        }

        public void FillEAwardDates ()
        {
            var model = (from m in db.Candidates
                         where m.CandidateID >=1000
                         select m
                         ).ToList();

            for (int i = 0; i < model.Count; i++)
            {
                int candidateID = model[i].CandidateID;
                DateTime bd = (DateTime)model[i].BirthDate;
                
                var model1 = (from m in db.Qualfns
                             where m.CandidateID == candidateID
                             select m).ToList();
                for (int j = 0; j < model1.Count(); j++)
                {
                    if (model1[j].AwardDate == null)
                    {
                        model1[j].AwardDate = CreateDate(bd, model1[j].AcademicLevel, "End");
                        model1[j].CreateDate = DateTime.Now;
                        model1[j].CreatedBy = (string)Session["CurrentUser"];

                        db.Entry(model1[j]).State = EntityState.Modified;

                        //create corresponding institution
                        Instn instn = new Instn
                        {
                            CandidateID = candidateID,
                            InstnType = model1[j].AcademicLevel == "PS" ? "Primary" : (model1[j].AcademicLevel == "SS" ? "Secondary" : (model1[j].AcademicLevel == "HS" ? "High School" : "Tertiary")),
                            Category = model1[j].AcademicLevel == "TS" ? "University" : "School",
                            InstnName = model1[j].Instn,
                            StartDate = CreateDate(bd, model1[j].AcademicLevel, "Start"),
                            EndDate = CreateDate(bd, model1[j].AcademicLevel, "End"),
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.Instns.Add(instn);

                        db.SaveChanges();
                    }
                }


            }


            return;
        }

        public void GenerateExperienceSampleData()
        {
            Random rand = new Random();
            string[] emps = new string[12]{ "Umeme Uganda Ltd","UNRA", "NWSC","Eskom Uganda Ltd", "MTN","Stanbic Bank", "DFCU Bank", "Roofings Ltd","MIFUMI","ADRA","WFP","Makerere University"};

            var model = (from m in db.Candidates
                         where m.CandidateID >= 1000
                         select m
             ).ToList();

            for (int i = 0; i < model.Count; i++)
            {
                int candidateID = model[i].CandidateID;
                DateTime bd = (DateTime)model[i].BirthDate;

                Emplmt e = new Emplmt
                {
                    CandidateID = candidateID,
                    Employer = emps[rand.Next(0, 11)],
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.Emplmts.Add(e);
                db.SaveChanges();

                var emplmtID = e.EmplmtID;

                EmplmtDetail ed = new EmplmtDetail
                {
                    EmplmtID = emplmtID,
                    EmplmtStartDate = new DateTime(bd.Year + rand.Next(23, 25), rand.Next(1, 12), rand.Next(1, 27)),
                    Job = "Test Job",
                    Position = "Test Position",
                    Responsibilities = "Test responsibilities",
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.EmplmtDetails.Add(ed);
                db.SaveChanges();
            }

                return;
        }
        #endregion Generator

        
        public bool CreateScoreSheet(int interviewID)
        {
            var errorMessage = "";

            //based on the score template, create a score sheet for this schedule
            //Get the score templates and sections
            var scoreTemplate = (from n in db.Interviews
                                 from m in db.ScoreTemplates
                                 from p in db.ScoreSections
                                 where n.ScoreTemplateID == m.TemplateID && m.TemplateID == p.TemplateID && n.InterviewID == interviewID
                                 orderby p.SectionNumber, p.SectionID
                                 select p).ToList();

            var scoreSubSections = (from n in db.Interviews
                                 from m in db.ScoreTemplates
                                 from p in db.ScoreSections
                                 from s in db.ScoreSubSections
                                 where n.ScoreTemplateID == m.TemplateID && m.TemplateID == p.TemplateID && n.InterviewID == interviewID && p.SectionID == s.SectionID
                                 orderby p.SectionNumber, p.SectionID, s.SubSectionNumber, s.SubSectionID
                                 select new { p.SectionNumber, p.SectionID, s.SubSectionNumber, s.SubSectionID, s.Description, s.SubSectionScore }).ToList();


            var subsections = (from n in db.Interviews
                               from m in db.ScoreTemplates
                               from r in db.ScoreSections
                               from s in db.ScoreSubSections
                               where n.ScoreTemplateID == m.TemplateID && m.TemplateID == r.TemplateID && n.InterviewID == interviewID && r.SectionID == s.SectionID
                               orderby r.SectionNumber, r.SectionID
                               group new { r, s } by new { r.SectionNumber, r.SectionID } into grp
                               select new
                               {

                                   grp.Key.SectionNumber,
                                   grp.Key.SectionID,
                                   SubsectionCount = grp.Count()
                               }).ToList();

            //if no templates, bail out
            if (scoreTemplate.Count == 0)
                return false;

            var schedules = (from m in db.InterviewSchedules
                            where m.InterviewID == interviewID
                            select m).ToList();

            var interviewers = (from m in db.Interviewers
                                where m.InterviewID == interviewID
                                select m).ToList();
            for (int j = 0; j < schedules.Count; j++)
            {
                var scheduleID = schedules[j].ScheduleID;
                for (int i = 0; i < interviewers.Count; i++)
                {

                    //create a score sheet

                    
                    var interviewerID = interviewers[i].InterviewerID;

                    if (!ORSDataProvider.IsScoreSheetExists(scheduleID, interviewerID))
                    {
                        ScoreSheet ss = new ScoreSheet();
                        var sections = scoreTemplate.Count();
                        ss.ScheduleID = scheduleID;
                        ss.InterviewerID = interviewers[i].InterviewerID;


                        ss.ShowSectionA = sections >= 1 ? true : false;
                        ss.ShowSectionB = sections >= 2 ? true : false;
                        ss.ShowSectionC = sections >= 3 ? true : false;
                        ss.ShowSectionD = sections >= 4 ? true : false;
                        ss.ShowSectionE = sections >= 5 ? true : false;
                        ss.ShowSectionF = sections >= 6 ? true : false;
                        ss.ShowSectionG = sections >= 7 ? true : false;

                        ss.SectionADesc = sections >= 1 ? scoreTemplate[0].Description : "";
                        ss.SectionBDesc = sections >= 2 ? scoreTemplate[1].Description : "";
                        ss.SectionCDesc = sections >= 3 ? scoreTemplate[2].Description : "";
                        ss.SectionDDesc = sections >= 4 ? scoreTemplate[3].Description : "";
                        ss.SectionEDesc = sections >= 5 ? scoreTemplate[4].Description : "";
                        ss.SectionFDesc = sections >= 6 ? scoreTemplate[5].Description : "";
                        ss.SectionGDesc = sections >= 7 ? scoreTemplate[6].Description : "";

                        ss.SectionAMax = sections >= 1 ? scoreTemplate[0].SectionScore : 0;
                        ss.SectionBMax = sections >= 2 ? scoreTemplate[1].SectionScore : 0;
                        ss.SectionCMax = sections >= 3 ? scoreTemplate[2].SectionScore : 0;
                        ss.SectionDMax = sections >= 4 ? scoreTemplate[3].SectionScore : 0;
                        ss.SectionEMax = sections >= 5 ? scoreTemplate[4].SectionScore : 0;
                        ss.SectionFMax = sections >= 6 ? scoreTemplate[5].SectionScore : 0;
                        ss.SectionGMax = sections >= 7 ? scoreTemplate[6].SectionScore : 0;

                        ss.TotalMaxScore = ss.SectionAMax + ss.SectionBMax + ss.SectionCMax + ss.SectionDMax + ss.SectionEMax + ss.SectionFMax + ss.SectionGMax;

                        int x = 0;
                        if (ss.ShowSectionA)
                        {
                            //feel subsections
                            ss.ShowSectionA1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionA2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionA3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionA4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionA5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionA1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x+0].Description : "";
                            ss.SectionA2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x+1].Description : "";
                            ss.SectionA3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x+2].Description : "";
                            ss.SectionA4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x+3].Description : "";
                            ss.SectionA5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x+4].Description : "";

                            ss.SectionA1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x+0].SubSectionScore : 0;
                            ss.SectionA2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x+1].SubSectionScore : 0;
                            ss.SectionA3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x+2].SubSectionScore : 0;
                            ss.SectionA4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x+3].SubSectionScore : 0;
                            ss.SectionA5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x+4].SubSectionScore : 0;
                        }
                        x = 5;
                        if (ss.ShowSectionB)
                        {
                            //feel subsections
                            ss.ShowSectionB1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionB2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionB3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionB4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionB5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionB1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x+0].Description : "";
                            ss.SectionB2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x+1].Description : "";
                            ss.SectionB3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x+2].Description : "";
                            ss.SectionB4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x+3].Description : "";
                            ss.SectionB5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x+4].Description : "";

                            ss.SectionB1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x+0].SubSectionScore : 0;
                            ss.SectionB2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x+1].SubSectionScore : 0;
                            ss.SectionB3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x+2].SubSectionScore : 0;
                            ss.SectionB4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x+3].SubSectionScore : 0;
                            ss.SectionB5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x+4].SubSectionScore : 0;
                        }

                        x = 10;
                        if (ss.ShowSectionC)
                        {
                            //feel subsections
                            ss.ShowSectionC1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionC2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionC3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionC4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionC5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionC1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                            ss.SectionC2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                            ss.SectionC3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                            ss.SectionC4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                            ss.SectionC5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                            ss.SectionC1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                            ss.SectionC2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                            ss.SectionC3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                            ss.SectionC4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                            ss.SectionC5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                        }


                        x = 15;
                        if (ss.ShowSectionD)
                        {
                            //feel subsections
                            ss.ShowSectionD1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionD2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionD3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionD4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionD5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionD1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                            ss.SectionD2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                            ss.SectionD3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                            ss.SectionD4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                            ss.SectionD5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                            ss.SectionD1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                            ss.SectionD2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                            ss.SectionD3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                            ss.SectionD4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                            ss.SectionD5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                        }

                        x = 20;
                        if (ss.ShowSectionE)
                        {
                            //feel subsections
                            ss.ShowSectionE1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionE2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionE3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionE4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionE5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionE1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                            ss.SectionE2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                            ss.SectionE3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                            ss.SectionE4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                            ss.SectionE5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                            ss.SectionE1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                            ss.SectionE2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                            ss.SectionE3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                            ss.SectionE4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                            ss.SectionE5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                        }

                        x = 25;
                        if (ss.ShowSectionF)
                        {
                            //feel subsections
                            ss.ShowSectionF1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionF2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionF3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionF4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionF5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionF1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                            ss.SectionF2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                            ss.SectionF3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                            ss.SectionF4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                            ss.SectionF5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                            ss.SectionF1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                            ss.SectionF2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                            ss.SectionF3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                            ss.SectionF4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                            ss.SectionF5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                        }

                        x = 30;
                        if (ss.ShowSectionG)
                        {
                            //feel subsections
                            ss.ShowSectionG1 = subsections[0].SubsectionCount >= 1 ? true : false;
                            ss.ShowSectionG2 = subsections[0].SubsectionCount >= 2 ? true : false;
                            ss.ShowSectionG3 = subsections[0].SubsectionCount >= 3 ? true : false;
                            ss.ShowSectionG4 = subsections[0].SubsectionCount >= 4 ? true : false;
                            ss.ShowSectionG5 = subsections[0].SubsectionCount >= 5 ? true : false;

                            ss.SectionG1Desc = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].Description : "";
                            ss.SectionG2Desc = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].Description : "";
                            ss.SectionG3Desc = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].Description : "";
                            ss.SectionG4Desc = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].Description : "";
                            ss.SectionG5Desc = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].Description : "";

                            ss.SectionG1Max = subsections[0].SubsectionCount >= 1 ? scoreSubSections[x + 0].SubSectionScore : 0;
                            ss.SectionG2Max = subsections[0].SubsectionCount >= 2 ? scoreSubSections[x + 1].SubSectionScore : 0;
                            ss.SectionG3Max = subsections[0].SubsectionCount >= 3 ? scoreSubSections[x + 2].SubSectionScore : 0;
                            ss.SectionG4Max = subsections[0].SubsectionCount >= 4 ? scoreSubSections[x + 3].SubSectionScore : 0;
                            ss.SectionG5Max = subsections[0].SubsectionCount >= 5 ? scoreSubSections[x + 4].SubSectionScore : 0;
                        }



                        ss.CreateDate = DateTime.Now;
                        ss.CreatedBy = (string)Session["CurrentUser"];

                        db.ScoreSheets.Add(ss);
                        try
                        {
                            db.SaveChanges();
                        }
                        catch (Exception e)
                        {
                            errorMessage = e.Message;
                        }
                    }

                    

                }

            }
            return true;
        }

        public double CalculateStdDev(IEnumerable<double> values)
        {
            double ret = 0;
            if (values.Count() > 0)
            {
                //compute the average
                double avg = values.Average();
                //perform sum of (value-avg) squared
                double sum = values.Sum(d => Math.Pow(d - avg, 2));

                //put it all together
                ret = Math.Sqrt((sum) / values.Count() - 1);
            }
            return ret;
        }

        public double CalculateStdDev(int scheduleID)
        {
            double ret = 0;

            var model = from m in db.ScoreSheets
                        where m.ScheduleID == scheduleID
                        select (double)m.TotalScore;

            IEnumerable<double> values = model.ToList();
            if (values.Count() > 0)
            {
                //compute the average
                double avg = values.Average();
                //perform sum of (value-avg) squared
                double sum = values.Sum(d => Math.Pow(d - avg, 2));

                //put it all together
                ret = Math.Sqrt((sum) / values.Count() - 1);
            }
            return ret;
        }

        #endregion Helpers

    }
}

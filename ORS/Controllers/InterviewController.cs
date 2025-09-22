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
using System.Threading.Tasks;

namespace ORS.Controllers
{
    public class InterviewController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        #region Reports
        [CustomAuthorize("Interview_AggregatesReport")]
        public ActionResult AggregatesReport()
        {
            return View();
        }

        #endregion Reports

        #region Plan
        [CustomAuthorize("Interview_InterviewPlans")]
        public ActionResult InterviewPlans()
        {
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            return View();
        }


        /// <summary>
        /// Completes an interview and changes status to completed
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Interview_CompletePlan")]
        public ActionResult CompletePlan()
        {

            PlanSummaryVM vm = new PlanSummaryVM
            {
                ConfirmAction = false,
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CompletePlan(PlanSummaryVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                //check for incomplete tasks
                if (!ORSDataProvider.AllTasksCompleted(vm.PlanID))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Some tasks in the plan have not been completed. Plan cannot be completed";
                    return View(vm);
                }

                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please confirm action to continue";
                    return View(vm);
                }

                InterviewPlan interview = await db.InterviewPlans.FindAsync(vm.PlanID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "System could not update the selected interview plan. Plan not found";
                    return View(vm);
                }

                interview.PlanStatus = "Closed";

                db.Entry(interview).State = EntityState.Modified;
                await db.SaveChangesAsync();

                

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }


            return View(vm);
        }

        [CustomAuthorize("Interview_SelectInterviewPlan")]
        public ActionResult SelectInterviewPlan(string id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";


            SelectInterviewPlanVM vm = new SelectInterviewPlanVM 
            {
            SelectedAction = id
            };

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SelectInterviewPlan(SelectInterviewPlanVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.PlanID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The plan is not valid. Select one of the listed plans";
                    return View(vm);
                }

                

                switch (vm.SelectedAction)
                {
                    case "List":
                        return RedirectToAction("ViewInterviews", new { id = vm.PlanID });
                    case "Create":
                        return RedirectToAction("Create", new { id = vm.PlanID });
                    
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }

        [CustomAuthorize("Interview_CreatePlan")]
        public async Task<ActionResult> CreatePlan(int? id)
        {
            PlanVM vm = new PlanVM();
            if (id != null)
            {
                InterviewPlan plan = await db.InterviewPlans.FindAsync(id);

                vm.PlanID = plan.PlanID;
                vm.PlanName = plan.PlanName;
                vm.AutoSchedule = plan.AutoSchedule;
                vm.PlanStatus = plan.PlanStatus;
                vm.VacList = plan.VacList;

            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreatePlan(PlanVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                if (vm.PlanID == null)
                {
                    InterviewPlan plan = new InterviewPlan
                    {
                        PlanName = vm.PlanName,
                        AutoSchedule = vm.AutoSchedule,
                        PlanStatus = vm.PlanStatus,
                        VacList = vm.VacList
                    };

                    db.InterviewPlans.Add(plan);
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "New plan added", "Interview Plan", (string)Session["CurrentUser"]);

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Plan created successfully!";
                }
                else
                {

                    InterviewPlan plan = await db .InterviewPlans.FindAsync(vm.PlanID);


                    plan.PlanName = vm.PlanName;
                    plan.AutoSchedule = vm.AutoSchedule;
                    plan.PlanStatus = vm.PlanStatus;
                    plan.VacList = vm.VacList;

                    db.Entry(plan).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Plan modified", "Interview Plan", (string)Session["CurrentUser"]);

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Plan modified successfully!";
                }

                vm = new PlanVM();

                //return RedirectToAction("Plans");

                

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        public async Task<ActionResult> AddPlan(int? id)
        {
            PlanVM vm = new PlanVM();
            if (id != null)
            {
                InterviewPlan plan = await db.InterviewPlans.FindAsync(id);

                vm.PlanID = plan.PlanID;
                vm.PlanName = plan.PlanName;
                vm.AutoSchedule = plan.AutoSchedule;
                vm.PlanStatus = plan.PlanStatus;
                vm.VacList = plan.VacList;

            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> AddPlan(PlanVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                if (vm.PlanID == null)
                {
                    InterviewPlan plan = new InterviewPlan
                    {
                        PlanName = vm.PlanName,
                        AutoSchedule = vm.AutoSchedule,
                        PlanStatus = vm.PlanStatus,
                        VacList = vm.VacList
                    };

                    db.InterviewPlans.Add(plan);
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "New plan added", "Interview Plan", (string)Session["CurrentUser"]);

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Plan created successfully!";
                }
                else
                {

                    InterviewPlan plan = db.InterviewPlans.Find(vm.PlanID);


                    plan.PlanName = vm.PlanName;
                    plan.AutoSchedule = vm.AutoSchedule;
                    plan.PlanStatus = vm.PlanStatus;
                    plan.VacList = vm.VacList;

                    db.Entry(plan).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Plan modified", "Interview Plan", (string)Session["CurrentUser"]);

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Plan modified successfully!";
                }

                vm = new PlanVM();

                return RedirectToAction("InterviewPlans");



            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvPlanPartial()
        {
            var model = db.InterviewPlans;
            return PartialView("_gvPlanPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvPlanPartialAddNew(ORS.Models.InterviewPlan item)
        {
            var model = db.InterviewPlans;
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
            return PartialView("_gvPlanPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvPlanPartialUpdate(ORS.Models.InterviewPlan item)
        {
            var model = db.InterviewPlans;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.PlanID == item.PlanID);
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
            return PartialView("_gvPlanPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvPlanPartialDelete(System.Int32 PlanID)
        {
            var model = db.InterviewPlans;
            if (PlanID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.PlanID == PlanID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvPlanPartial", model.ToList());
        }


        #endregion Plan


        #region Complete Interview
        /// <summary>
        /// Completes an interview and changes its status to Completed
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Interview_Complete")]
        public async Task<ActionResult> Complete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Complete" });
            }

            Interview interview = await db.Interviews.FindAsync(id);
            if (interview == null)
            {
                return HttpNotFound();
            }


            //raise an error if already completed
            if (interview.InterviewStatus == "Completed")
            {
                string msg = "The interview has already been completed";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Interview Completion Error", "The operation is aborted", true, "Interviews", "ViewInterviews", "Interview", new { id = interview.PlanID });
                return RedirectToAction("ShowError", "Error", new { });

            }

            int totalScheduled = ORSDataProvider.GetTotalScheduled((int)id);
            int totalAssessed = ORSDataProvider.GetTotalAssessed((int)id);
            int totalApproved = ORSDataProvider.GetTotalApproved((int)id);
            int totalCanceled = ORSDataProvider.GetTotalCanceled((int)id);

            int nextInterviews = ORSDataProvider.CountOfNextInterviews((int)id);
            CompleteInterviewVM vm = new CompleteInterviewVM
            {
                InterviewID = (int)id,
                PlanID = interview.PlanID,
                NextInterviewID = 0,
                ConfirmAction = false,
                SelectedAction = (bool)interview.AutoProgress && nextInterviews > 0 ? "Complete and Schedule Next" : "Complete",
                TotalAssessed = totalAssessed,
                TotalCanceled = totalCanceled,
                TotalFailed = ORSDataProvider.GetTotalFailed((int)id),
                TotalPassed = ORSDataProvider.GetTotalPassed((int)id),
                TotalScheduled = totalScheduled,
                TotalPending = totalScheduled - totalAssessed - totalCanceled,
                TotalApproved = totalApproved
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> Complete(CompleteInterviewVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }


                if (!vm.ConfirmAction)
                {
                    return RedirectToAction("ViewInterviews", new { id = vm.PlanID });
                }

                if (vm.InterviewID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No interview was selected.";
                    return View(vm);
                }

                if (vm.SelectedAction == "Complete")
                {
                    //first complate the interview
                    Interview interview = db.Interviews.Find(vm.InterviewID);

                    if (interview != null)
                    {
                        interview.InterviewStatus = "Completed";
                        db.Entry(interview).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Complete interview", "Interview", (string)Session["CurrentUser"]);

                        if ((bool)interview.AutoProgress)
                        {
                            //if the interview passed candidates are to be progressed to the next 
                            //To do
                            //List<int> lst = ORSDataProvider.GetPassedList(vm.InterviewID);

                            //get the next interview
                            //nextInterviewID = ORSDataProvider.GetNextInterview(interviewID);

                            //get the properties of the interview eg: start time for schedules, duration and interval
                            //for each candidate in the passed list, create a schedule starting at the designated time

                            //create a candidate list
                            Session["SelectedCandidateID"] = ORSDataProvider.GetCompletedInterviewCandidates(vm.InterviewID);

                            return RedirectToAction("CreateSingle", "InterviewSchedule", new { id = vm.NextInterviewID });

                        }

                        return RedirectToAction("ViewInterviews", new { id = vm.PlanID });

                    }
                    else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The selected interview task was not found";
                        return View(vm);
                    }
                }

                if (vm.SelectedAction == "Complete and Schedule Next")
                {
                    

                    if (vm.NextInterviewID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No next interview was found for the selected action";
                        return View(vm);
                    }


                    //first complate the interview
                    Interview interview = db.Interviews.Find(vm.InterviewID);

                     if (interview != null)
                    {
                        interview.InterviewStatus = "Completed";
                        db.Entry(interview).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Completed an interview", "Interview", (string)Session["CurrentUser"]);

                        //create a candidate list
                        Session["SelectedCandidateID"] = ORSDataProvider.GetCompletedInterviewCandidates(vm.InterviewID);

                        return RedirectToAction("CreateSingle", "InterviewSchedule", new { id = vm.NextInterviewID });
                    }
                     else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The selected interview task was not found";
                        return View(vm);
                    }
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);

        }


        #endregion Complete Interview



        #region Deletions


        // GET: Interview/Delete/5
        [CustomAuthorize("Interview_Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Interview interview = await db.Interviews.FindAsync(id);
            if (interview == null)
            {
                return HttpNotFound();
            }
            
            return View(interview);
        }

        // POST: Interview/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            int planID = 0;
            Interview interview = await db.Interviews.FindAsync(id);
            if (interview != null)
            {
                planID = interview.PlanID;
                db.Interviews.Remove(interview);
                await db.SaveChangesAsync();
            }
            
            return RedirectToAction("ViewInterviews", new { id = planID });
        }

        #endregion Deletions


        #region Interview
        /// <summary>
        /// Completes an interview and changes status to completed
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Interview_CompleteTask")]
        public ActionResult CompleteTask(int id)
        {

            Interview interview = db.Interviews.Find(id);
            if (interview == null)
            {
                return HttpNotFound();
            }

            //raise an error if already completed
            if (interview.InterviewStatus == "Completed")
            {
                string msg = "The interview has already been completed";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Interview Completion Error", "The operation is aborted", true, "Interviews", "ViewInterviews", "Interview", new { id = interview.PlanID });
                return RedirectToAction("ShowError", "Error", new { });

            }

            int totalScheduled = ORSDataProvider.GetTotalScheduled(id);
            int totalAssessed = ORSDataProvider.GetTotalAssessed(id);
            int totalCanceled = ORSDataProvider.GetTotalCanceled(id);


            InterviewSummaryVM vm = new InterviewSummaryVM
            {
                InterviewID = id,
                PlanID = ORSDataProvider.GetPlanID(id),
                ConfirmAction = false,
                TotalAssessed = totalAssessed,
                TotalCanceled = totalCanceled,
                TotalFailed = ORSDataProvider.GetTotalFailed(id),
                TotalPassed = ORSDataProvider.GetTotalPassed(id),
                TotalScheduled = totalScheduled,
                TotalPending = totalScheduled - totalAssessed - totalCanceled
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CompleteTask(InterviewSummaryVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please confirm action to continue";
                    return View(vm);
                }

                Interview interview = db.Interviews.Find(vm.InterviewID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "System could not update the selected interview. Interview not found";
                    return View(vm);
                }

                interview.InterviewStatus = "Completed";

                db.Entry(interview).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Completed task", "Interview", (string)Session["CurrentUser"]);

                //check if all tasks in the plan are complete then close the plan


                if ((bool)interview.AutoProgress)
                {
                    //if the interview passed candidates are to be progressed to the next 
                    //To do
                    //List<int> lst = ORSDataProvider.GetPassedList(vm.InterviewID);

                    //get the next interview
                    //nextInterviewID = ORSDataProvider.GetNextInterview(interviewID);

                    //get the properties of the interview eg: start time for schedules, duration and interval
                    //for each candidate in the passed list, create a schedule starting at the designated time

                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }


            return View(vm);
        }

        //[CustomAuthorize("Interview_SelectPlan")]
        public ActionResult SelectPlan(string id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.SelectedAction = id;

            SelectPlanVM vm = new SelectPlanVM
            {
                SelectedAction = id,
                SubmitForm = true
            };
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
                if (vm.SelectedAction == null)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Please select an action to continue!";
                    return View(vm);
                }

                if (vm.InterviewID == 0 || vm.InterviewID == null)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Please select an interview to continue!";
                    return View(vm);
                }

                switch (vm.SelectedAction)
                {
                    case "Edit":
                        return RedirectToAction("Edit", new { id = vm.InterviewID });
                    case "Aggregates":
                        return RedirectToAction("CreateAggregate", new { id = vm.InterviewID });
                    case "Scores":
                        return RedirectToAction("ViewScores", new { id = vm.InterviewID });
                    case "Ranking":
                        return RedirectToAction("ApplicationRanking", new { id = vm.InterviewID });
                    case "Create Ranking":
                        return RedirectToAction("CreateApplicationRanking", new { id = vm.InterviewID });
                    case "Complete":
                        return RedirectToAction("Complete", new { id = vm.InterviewID });
                    case "Offer":
                        return RedirectToAction("Create","Offer", new { id = vm.InterviewID });
                }

                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Unknow action. Operation aborted!";

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }


        // GET: Interview
        /// <summary>
        /// Shows list of interviews in a plan
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Interview_Index")]
        public ActionResult Index(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectInterviewPlan", new { id = "List"});
            }

            ViewBag.PlanID = id;

            return View();


        }

        // GET: Interview
        /// <summary>
        /// Shows list of interviews in a plan
        /// </summary>
        /// <param name="id">PlanID</param>
        /// <returns></returns>
        [CustomAuthorize("Interview_ViewInterviews")]
        public ActionResult  ViewInterviews(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectInterviewPlan", new { id = "List"});
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            ViewBag.PlanID = id;

            SelectInterviewVM vm = new SelectInterviewVM
            {
                PlanID = (int)id
            };

            return View(vm);


        }

        // GET: Interview/Create

        /// <summary>
        /// Creates an interview in an interview plan
        /// </summary>
        /// <param name="id">PlanID</param>
        /// <returns></returns>
        [CustomAuthorize("Interview_Create")]
        public async Task<ActionResult> Create(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectInterviewPlan", new { id = "Create" });
            }

            InterviewPlan plan = await db.InterviewPlans.FindAsync(id);

            if (plan == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            InterviewVM vm;
            vm = new InterviewVM
            {
                PlanID = plan.PlanID,
                PlanName = plan.PlanName,
                Duration = 20,
                Interval = 5,
                AutoProgress = false,
                ShowPreviousInterviews = ORSDataProvider.PreviousInterviewExists((int)id),
                AggregationMethod = "Average",
                PreviousInterviewID = 0
            };


            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Interview/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(InterviewVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            
            if (ModelState.IsValid)
            {
                //check for administrator
                if (vm.Administrator == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Each task must have an administrator!";
                    return View(vm);
                }

                if (vm.Description == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please provide a description of the task!";
                    return View(vm);
                }

                if (vm.ScoreTemplateID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The scoring template is required!";
                    return View(vm);
                }

                if (vm.MinimumScore == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The minimum score is required!";
                    return View(vm);
                }

                if (vm.TotalSectionScore == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The total score for all sections in the score template is required!";
                    return View(vm);
                }

                if (vm.AssessmentType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The assessment is required!";
                    return View(vm);
                }

                if (vm.MaxSuccessfulPerPosition == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please specify the maximum number of successful applications per position!";
                    return View(vm);
                }
                Interview interview = new Interview
                {
                    PlanID = vm.PlanID,
                    VacID = vm.VacID ,
                    Description = vm.Description,
                    Type = vm.Type,
                    SlotType = vm.SlotType,
                    MinimumScore = vm.MinimumScore,
                    InvitationDate = vm.InvitationDate,
                    ScoreTemplateID = vm.ScoreTemplateID,
                    PlanName = vm.PlanName,
                    TaskOrder = vm.TaskOrder,

                    InterviewStatus = "New",
                    Enabled = true,
                    Duration = vm.Duration,
                    Interval = vm.Interval,
                    AutoProgress = vm.AutoProgress,
                    AssessmentType = vm.AssessmentType,

                    PrevInterviewID = vm.PrevInterviewID,
                    PrevInterviewScoreRate = vm.PrevInterviewScoreRate,
                    Administrator = vm.Administrator,

                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    AggregationMethod = vm.AggregationMethod,
                    PreviousInterviewID = vm.PreviousInterviewID,
                    PredecessorID = vm.PreviousInterviewID,
                    TotalSectionScore = vm.TotalSectionScore,
                    MaxSuccessfulPerPosition = vm.MaxSuccessfulPerPosition
                };

                db.Interviews.Add(interview);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Interview task added", "Interview", (string)Session["CurrentUser"]);

                return RedirectToAction("ViewInterviews", new { id = vm.PlanID});
            }

            ViewBag.ProcessResult = false;
            ViewBag.ErrorMessage = "There were validation errors. Operation was aborted";
            return View(vm);
        }

        // GET: InterviewSchedule/Edit/5
        [CustomAuthorize("Interview_Edit")]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Edit" });
            }
            Interview interview = await db.Interviews.FindAsync (id);
            if (interview == null)
            {
                return HttpNotFound();
            }

            InterviewVM vm = new InterviewVM
            {
                InterviewID = interview.InterviewID,
                VacID = interview.VacID,
                Description = interview.Description,
                Type = interview.Type,
                SlotType = interview.SlotType,
                InvitationDate = interview.InvitationDate,
                MinimumScore = interview.MinimumScore,
                ScoreTemplateID = interview.ScoreTemplateID,
                PlanName = ORSDataProvider.GetPlanName(interview.PlanID),
                TaskOrder = (int)interview.TaskOrder,
                InterviewStatus = interview.InterviewStatus,
                Enabled = (bool)interview.Enabled,
                PlanID = interview.PlanID,
                Duration = interview.Duration,
                Interval = interview.Interval,
                AutoProgress = interview.AutoProgress,
                AssessmentType = interview.AssessmentType,
                TotalSectionScore = interview.TotalSectionScore,
                PrevInterviewID = interview.PrevInterviewID,
                PrevInterviewScoreRate = interview.PrevInterviewScoreRate,
                ShowPreviousInterviews = ORSDataProvider.PreviousInterviewExists(interview.PlanID) && ORSDataProvider.IsExternallyAdvertised(interview.VacID),
                MaxSuccessfulPerPosition = interview.MaxSuccessfulPerPosition,
                Administrator = interview.Administrator,
                AggregationMethod = interview.AggregationMethod,
                PreviousInterviewID = interview.PreviousInterviewID

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Interview/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(InterviewVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                //search for the interview plan
                Interview interview = db.Interviews.Find(vm.InterviewID);
                if (interview == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The interview plan could not be found.  Operation was aborted";
                    return View(vm);
                }
                
                //only plans with status 'New' can be modified
                
                if (vm.InterviewStatus != "New" || !(bool)vm.Enabled)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The plan cannot be modified.  Operation was aborted";
                    return View(vm);
                }
                

                if (vm.VacID != null)
                interview.VacID = (int)vm.VacID;
                interview.Description = vm.Description;
                interview.Type = vm.Type;
                interview.SlotType = vm.SlotType;
                interview.ScoreTemplateID = vm.ScoreTemplateID;
                interview.MinimumScore = vm.MinimumScore;
                interview.InvitationDate = vm.InvitationDate;
                interview.LastUpdateDate = DateTime.Now;
                interview.LastUpdatedBy = (string)Session["CurrentUser"];
                interview.InterviewStatus = vm.InterviewStatus;
                interview.Enabled = vm.Enabled;
                interview.PlanName = ORSDataProvider.GetPlanName(vm.PlanID);
                interview.PlanID = vm.PlanID;
                interview.TaskOrder = vm.TaskOrder;
                interview.Duration = vm.Duration;
                interview.Interval = vm.Interval;
                interview.AutoProgress = vm.AutoProgress;
                interview.AssessmentType = vm.AssessmentType;
                interview.TotalSectionScore = vm.TotalSectionScore;
                interview.PrevInterviewID = vm.PrevInterviewID;
                interview.PrevInterviewScoreRate = vm.PrevInterviewScoreRate;
                interview.MaxSuccessfulPerPosition = vm.MaxSuccessfulPerPosition;
                interview.Administrator = vm.Administrator;
                interview.AggregationMethod = vm.AggregationMethod;
                interview.PreviousInterviewID = vm.PreviousInterviewID;

                db.Entry(interview).State = EntityState.Modified;
                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Task modified", "Interview", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }

                
                return RedirectToAction("ViewInterviews", new { id = vm.PlanID});
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors.  Operation was aborted";
            }

            
            return View(vm);
        }





        [ValidateInput(false)]
        public ActionResult gvInterviewPartial(int? id)
        {
            var model = from m in db.Interviews
                        where m.PlanID == 0
                        select m;
            if (id != null)
            {
                model = from m in db.Interviews
                        where m.PlanID == id 
                        orderby m.TaskOrder ascending
                        select m;
            }
            
            return PartialView("_gvInterviewPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvInterviewPartialDelete(System.Int32 InterviewID)
        {
            var model = db.Interviews;
            int planID = 0;

            if (InterviewID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.InterviewID == InterviewID);
                    if (item != null)
                    {
                        planID = item.PlanID;
                        model.Remove(item);
                    }
                        
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Interviews
                    where m.PlanID == planID
                    select m;

            return PartialView("_gvInterviewPartial", model1.ToList());
        }

        #endregion Interview


        #region Score Template
        [CustomAuthorize("Interview_ViewScoreTemplates")]
        public async Task<ActionResult> ViewScoreTemplates()
        {

            var model = from m in db.ScoreTemplates
                        select new ScoreTemplateVM
                        {
                            TemplateID = m.TemplateID,
                            MaximumScore = (int)m.MaximumScore,
                            TargetInterviewType = m.TargetInterviewType,
                            TemplateName = m.TemplateName
                        };

            return View(model.ToListAsync());
        }

        //HTTP GET
        //Interview/CreateScoreTemplate
        [CustomAuthorize("Interview_CreateScoreTemplate")]
        public ActionResult CreateScoreTemplate()
        {
            ScoreTemplateVM vm = new ScoreTemplateVM();

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        //HTTP POST
        //Interview/CreateScoreTemplate
        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> CreateScoreTemplate(ScoreTemplateVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                ScoreTemplate scoretemplate = new ScoreTemplate
                {
                    MaximumScore = vm.MaximumScore,
                    TargetInterviewType = vm.TargetInterviewType,
                    TemplateName = vm.TemplateName
                };

                db.ScoreTemplates.Add(scoretemplate);
                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Score template added", "Score Template", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }

                return RedirectToAction("ViewScoreTemplates");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);

        }


        //HTTP GET
        //Interview/EditScoreTemplate/1
        [CustomAuthorize("Interview_EditScoreTemplate")]
        public ActionResult EditScoreTemplate(int id)
        {
            ScoreTemplate scoretemplate = db.ScoreTemplates.Find(id);

            if (scoretemplate == null)
            {
                return HttpNotFound();
            }

            ScoreTemplateVM vm = new ScoreTemplateVM
            {
                TemplateID = scoretemplate.TemplateID,
                TemplateName = scoretemplate.TemplateName,
                TargetInterviewType = scoretemplate.TargetInterviewType,
                MaximumScore = (int)scoretemplate.MaximumScore

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        //HTTP POST
        //Interview/EditScoreTemplate/1
        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> EditScoreTemplate(ScoreTemplateVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                ScoreTemplate scoretemplate = db.ScoreTemplates.Find(vm.TemplateID);

                if (scoretemplate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Template not found";
                    return View(vm);
                }



                scoretemplate.MaximumScore = vm.MaximumScore;
                scoretemplate.TargetInterviewType = vm.TargetInterviewType;
                scoretemplate.TemplateName = vm.TemplateName;


                db.Entry(scoretemplate).State = EntityState.Modified;
                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Score template modified", "Score Template", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    return View(vm);
                }

                return RedirectToAction("ViewScoreTemplates");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);

        }

        [ValidateInput(false)]
        public ActionResult gvScoreTemplatePartial()
        {
            var model = db.ScoreTemplates;
            return PartialView("_gvScoreTemplatePartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScoreTemplatePartialUpdate(ORS.Models.ScoreTemplate item)
        {
            var model = db.ScoreTemplates;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.TemplateID == item.TemplateID);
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
            return PartialView("_gvScoreTemplatePartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScoreTemplatePartialDelete(System.Int32 TemplateID)
        {
            var model = db.ScoreTemplates;
            if (TemplateID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.TemplateID == TemplateID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvScoreTemplatePartial", model.ToList());
        }

        #endregion Score Template

        #region Score Section
        [CustomAuthorize("Interview_ScoreSections")]
        public async Task<ActionResult> ScoreSections(int id)
        {
            var model = await (from m in db.ScoreSections
                        where m.TemplateID == id
                        select new ScoreSectionVM
                        {
                            SectionID = m.SectionID,
                            Description = m.Description,
                            SectionNumber = m.SectionNumber,
                            SectionScore = (int)m.SectionScore,
                            TemplateID = m.TemplateID
                        }).ToListAsync();

            Session["TemplateID"] = id;
            ViewBag.TemplateID = id;
            return View(model);

        }

        //HTTP GET
        //Interview/CreateSection
        [CustomAuthorize("Interview_CreateSection")]
        public ActionResult CreateSection(int id)
        {
            ScoreSectionVM vm = new ScoreSectionVM
            {
                TemplateID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.TemplateID = id;

            return View(vm);
        }


        //HTTP POST
        //Interview/CreateSection
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreateSection(ScoreSectionVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.TemplateID = vm.TemplateID;

            if (ModelState.IsValid)
            {
                if (vm.TemplateID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The template for this section could not be found. Operation aborted";
                    return View(vm);
                }

                //check to be sure the section scores do not exceed the template score
                if (ORSDataProvider.GetTemplateMaxScore(vm.TemplateID) < ORSDataProvider.GetSectionsScore(vm.TemplateID) + vm.SectionScore)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The total score for the sections exceeds the template score. Operation aborted";
                    return View(vm);
                }

                ScoreSection scoresection = new ScoreSection
                {
                    TemplateID = vm.TemplateID,
                    SectionNumber = vm.SectionNumber,
                    Description = vm.Description,
                    SectionScore = vm.SectionScore,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.ScoreSections.Add(scoresection);

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Score section added", "Score Section", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                    
                    return View(vm);
                }

                return RedirectToAction("ScoreSections", new { id = vm.TemplateID});
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            return View(vm);
        }


        //HTTP GET
        //Interview/EditSection/1
        [CustomAuthorize("Interview_EditSection")]
        public async Task<ActionResult> EditSection(int id)
        {
            ScoreSection scoresection = await db.ScoreSections.FirstOrDefaultAsync(it => it.SectionID == id);

            if (scoresection == null)
            {
                return HttpNotFound();
            }


            ScoreSectionVM vm = new ScoreSectionVM
            {
                SectionID = id,
                TemplateID = scoresection.TemplateID,
                Description = scoresection.Description,
                SectionNumber = scoresection.SectionNumber,
                SectionScore = (int)scoresection.SectionScore
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.TemplateID = scoresection.TemplateID;

            return View(vm);
        }


        //HTTP POST
        //Interview/EditSection/1
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> EditSection(ScoreSectionVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.TemplateID = vm.TemplateID;

            if (ModelState.IsValid)
            {
                if (vm.TemplateID == 0  || vm.SectionScore == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The template for this section could not be found. Operation aborted";
                    return View(vm);
                }

                ScoreSection scoresection = await db.ScoreSections.FirstOrDefaultAsync(it => it.SectionID == vm.SectionID);


                scoresection.TemplateID = vm.TemplateID;
                scoresection.SectionNumber = vm.SectionNumber;
                scoresection.Description = vm.Description;
                scoresection.SectionScore = vm.SectionScore;
                scoresection.LastUpdateDate = DateTime.Now;
                scoresection.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(scoresection).State = EntityState.Modified;

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Score section modified", "Score Section", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;

                    return View(vm);
                }

                return RedirectToAction("ScoreSections", new { id = vm.TemplateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            return View(vm);
        }



        [ValidateInput(false)]
        public ActionResult gvScoreSectionPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }
            var model = from m in db.ScoreSections
                        where m.TemplateID == id
                        select m;
            return PartialView("_gvScoreSectionPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScoreSectionPartialUpdate(ORS.Models.ScoreSection item)
        {
            var model = db.ScoreSections;
            var templateID = 0;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.SectionID == item.SectionID);
                    if (modelItem != null)
                    {
                        templateID = modelItem.TemplateID;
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

            var model1 = from m in db.ScoreSections
                         where m.TemplateID == templateID
                         select m;
            return PartialView("_gvScoreSectionPartial", model1.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScoreSectionPartialDelete(System.Int32 SectionID)
        {
            var model = db.ScoreSections;
            var templateID = 0;
            if (SectionID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.SectionID == SectionID);
                    if (item != null)
                    {
                        templateID = item.TemplateID;
                        model.Remove(item);
                    }
                        
                    db.SaveChanges();

                    var model1 = from m in db.ScoreSections
                                 where m.TemplateID == templateID
                                 select m;
                    return PartialView("_gvScoreSectionPartial", model1.ToList());
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            return PartialView("_gvScoreSectionPartial", model.ToList());
        }

        #region SubSection
        [CustomAuthorize("Interview_ScoreSubSections")]
        public async Task<ActionResult> ScoreSubSections(int id)
        {
            var model = await (from m in db.ScoreSubSections
                         from n in db.ScoreSections
                        where m.SectionID == id && m.SectionID == n.SectionID
                        select new ScoreSubSectionVM
                        {
                            SubSectionID = m.SubSectionID,
                            Description = m.Description,
                            SubSectionNumber = m.SubSectionNumber,
                            SubSectionScore = (int)m.SubSectionScore,
                            SectionID = m.SectionID,
                            TemplateID = n.TemplateID
                            
                        }).ToListAsync();

            Session["SectionID"] = id;
            ViewBag.SectionID = id;
            ViewBag.TemplateID = model[0].TemplateID;
            return View(model);

        }

        //HTTP GET
        //Interview/CreateSection
        [CustomAuthorize("Interview_CreateSubSection")]
        public ActionResult CreateSubSection(int id)
        {
            ScoreSubSectionVM vm = new ScoreSubSectionVM
            {
                SectionID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.SectionID = id;

            return View(vm);
        }


        //HTTP POST
        //Interview/CreateSection
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreateSubSection(ScoreSubSectionVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.TemplateID = vm.SectionID;

            if (ModelState.IsValid)
            {
                if (vm.SectionID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The template for this sub section could not be found. Operation aborted";
                    return View(vm);
                }

                //check to be sure the section scores do not exceed the template score
                if (ORSDataProvider.GetSectionMaxScore(vm.SectionID) < ORSDataProvider.GetSubSectionsScore(vm.SectionID) + vm.SubSectionScore)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The total score for the sub sections exceeds the section score. Operation aborted";
                    return View(vm);
                }

                ScoreSubSection scoresubsection = new ScoreSubSection
                {
                    SectionID = vm.SectionID,
                    SubSectionNumber = vm.SubSectionNumber,
                    Description = vm.Description,
                    SubSectionScore = vm.SubSectionScore,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.ScoreSubSections.Add(scoresubsection);

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Score sub section added", "Score Sub Section", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;

                    return View(vm);
                }

                return RedirectToAction("ScoreSubSections", new { id = vm.SectionID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            return View(vm);
        }


        //HTTP GET
        //Interview/EditSection/1
        [CustomAuthorize("Interview_EditSubSection")]
        public async Task<ActionResult> EditSubSection(int id)
        {
            ScoreSubSection scoresubsection = await db.ScoreSubSections.FirstOrDefaultAsync(it => it.SubSectionID == id);

            if (scoresubsection == null)
            {
                return HttpNotFound();
            }


            ScoreSubSectionVM vm = new ScoreSubSectionVM
            {
                SubSectionID = id,
                SectionID = scoresubsection.SectionID,
                Description = scoresubsection.Description,
                SubSectionNumber = scoresubsection.SubSectionNumber,
                SubSectionScore = (int)scoresubsection.SubSectionScore
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.SectionID = scoresubsection.SectionID;

            return View(vm);
        }


        //HTTP POST
        //Interview/EditSection/1
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> EditSubSection(ScoreSubSectionVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.TemplateID = vm.SectionID;

            if (ModelState.IsValid)
            {
                if (vm.SectionID == 0 || vm.SubSectionScore == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The template for this sub section could not be found. Operation aborted";
                    return View(vm);
                }

                ScoreSubSection scoresubsection = await db.ScoreSubSections.FirstOrDefaultAsync(it => it.SubSectionID == vm.SubSectionID);


                scoresubsection.SectionID = vm.SectionID;
                scoresubsection.SubSectionNumber = vm.SubSectionNumber;
                scoresubsection.Description = vm.Description;
                scoresubsection.SubSectionScore = vm.SubSectionScore;
                scoresubsection.LastUpdateDate = DateTime.Now;
                scoresubsection.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(scoresubsection).State = EntityState.Modified;

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Score sub section modified", "Score Sub Section", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;

                    return View(vm);
                }

                return RedirectToAction("ScoreSubSections", new { id = vm.SectionID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }
            return View(vm);
        }



        [ValidateInput(false)]
        public ActionResult gvScoreSubSectionPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }
            var model = from m in db.ScoreSubSections
                        where m.SectionID == id
                        select m;
            return PartialView("_gvScoreSubSectionPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScoreSubSectionPartialUpdate(ORS.Models.ScoreSubSection item)
        {
            var model = db.ScoreSubSections;
            var sectionID = 0;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.SubSectionID == item.SubSectionID);
                    if (modelItem != null)
                    {
                        sectionID = modelItem.SectionID;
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

            var model1 = from m in db.ScoreSubSections
                         where m.SectionID == sectionID
                         select m;
            return PartialView("_gvScoreSubSectionPartial", model1.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvScoreSubSectionPartialDelete(System.Int32 SubSectionID)
        {
            var model = db.ScoreSubSections;
            var sectionID = 0;
            if (SubSectionID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.SubSectionID == SubSectionID);
                    if (item != null)
                    {
                        sectionID = item.SectionID;
                        model.Remove(item);
                    }

                    db.SaveChanges();

                    var model1 = from m in db.ScoreSubSections
                                 where m.SectionID == sectionID
                                 select m;
                    return PartialView("_gvScoreSubSectionPartial", model1.ToList());
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            return PartialView("_gvScoreSubSectionPartial", model.ToList());
        }

        #endregion SubSection


        #endregion Score Section

        #region Aggregates

        /// <summary>
        /// Perform aggregating of scores for the scheduled interview and show the results
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        /// HTTPGET: /InterviewSchedule/CreateAgrregate/1
        [CustomAuthorize("Interview_CreateAggregate")]
        public ActionResult CreateAggregate(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Aggregates" });
            }
            Interview interview = db.Interviews.Find(id);
            if (interview == null)
            {
                HttpNotFound();
            }
            InteviewAggregateVM vm = new InteviewAggregateVM
            {
                InterviewID = (int)id,
                SelectedAction = "View"
            };

            //first get all the score sheets and use LINQ to perform the aggregation
            /*
            ScoreSheet ss = db.ScoreSheets.Find(id);
            if (ss == null)
            {
                return HttpNotFound();
            }



            var model = (from m in db.ScoreSheets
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

                         }).ToList();

            AggregateScoreVM vm = new AggregateScoreVM
            {
                ScheduleID = model[0].ScheduleID,
                InterviewID = ORSDataProvider.GetScheduledInterviewID(id),
                AverageScore = model[0].AverageScore,
                MinScore = model[0].MinScore,
                MaxScore = model[0].MaxScore,
                SDScore = (decimal)model[0].SDScore
            };

            //check if aggregate already exists
            AggregateScore ag = db.AggregateScores.FirstOrDefault(it => it.ScheduleID == id);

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
            */


            Session["InterviewID"] = (int)id;
            ViewBag.InterviewID = (int)id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        //HTTPPOST: /InterviewSchedule/CreateAggregate/1
        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult CreateAggregate(InteviewAggregateVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.InterviewID = vm.InterviewID;
            //var errMsg = "";
            //var failureCount = 0;

            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    return View(vm);
                }

                switch (vm.SelectedAction)
                {
                    case "View":
                        return RedirectToAction("ViewScores", new { id = vm.InterviewID });
                        
                    case "Create":
                        {


                            decimal passMark = ORSDataProvider.GetInterviewPassMark(vm.InterviewID);
                            string assessmentType = ORSDataProvider.GetInterviewAssessmentType(vm.InterviewID);
                            //int selection = ORSDataProvider.GetInterviewSelection(vm.InterviewID);
                            //bool requirePreviousScoe = ORSDataProvider.InterviewRequiresPreviousScore(vm.InterviewID);
                            int maxAppnPerPosition = ORSDataProvider.GetInterviewMaxApplications(vm.InterviewID);
                            //int positions = ORSDataProvider.GetVacancyPositions(vm.InterviewID);
                            //int maxAppns = maxAppnPerPosition * positions;

                            int positions = 0;
                            int maxAppns = 0;
                            //int prevInterviewID = ORSDataProvider.GetPreviousScoreInterview(vm.InterviewID);
                            //decimal? contribution = ORSDataProvider.GetPreviousScoreContribution(prevInterviewID) != null ? ORSDataProvider.GetPreviousScoreContribution(prevInterviewID) : 0;

                            //get the interview vacancy because assessment is by vacancy applied for
                            Interview interview = db.Interviews.Find(vm.InterviewID);


                            //prepare a list of vacancies to iterate through
                            List<int> vacList = new List<int>();
                            int? vacancyID = interview.VacID;

                            if (vacancyID == null) //if null then get from plan
                            {
                                vacList = ORSDataProvider.GetPlanVacList(interview.InterviewID);
                            }
                            else
                            {
                                vacList.Add((int)vacancyID);
                            }

                            //the rest of the assessment is by vacancy
                            for (int i = 0; i < vacList.Count(); i++)
                            {
                                int vacID = vacList[i];
                                positions = ORSDataProvider.GetVacAvailableSlots(vacID);
                                maxAppns = maxAppnPerPosition * positions;

                                AddAggregates(vm.InterviewID, vacID);

                                if (interview.AssessmentType == "PASS OR FAIL")
                                {
                                    PerformAssessmentByPassFail(vm.InterviewID, passMark, maxAppns, vacID);
                                }
                                else if (interview.AssessmentType == "RANKING")
                                {
                                    //if the assess is by ranking, then assign positions
                                    PerformAssessmentByRanking(vm.InterviewID, maxAppns, vacID);
                                }
                                else if (interview.AssessmentType == "BOTH")
                                {
                                    //if the assess is by ranking, then assign positions
                                    PerformAssessmentByBoth(vm.InterviewID, maxAppns, vacID, passMark);
                                }


                            }


                            //log the event
                            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Aggregate scores added", "Aggregate Score", (string)Session["CurrentUser"]);


                        }

                        break;
                    case "Update":
                        {
                            
                            decimal passMark;
                            string assessmentType;
                            
                            passMark = ORSDataProvider.GetInterviewPassMark(vm.InterviewID);
                            assessmentType = ORSDataProvider.GetInterviewAssessmentType(vm.InterviewID);
                            int maxAppnPerPosition = ORSDataProvider.GetInterviewMaxApplications(vm.InterviewID);
                            int positions = 0;
                            int maxAppns = 0;
                            //get the interview vacancy because assessment is by vacancy applied for
                            Interview interview = db.Interviews.Find(vm.InterviewID);
                            

                            //prepare a list of vacancies to iterate through
                            List<int> vacList = new List<int>();
                            int? vacancyID = interview.VacID;

                            if (vacancyID == null) //if null then get from plan
                            {
                                vacList = ORSDataProvider.GetPlanVacList(interview.InterviewID);
                            }
                            else
                            {
                                vacList.Add((int)vacancyID);
                            }

                            //the rest of the assessment is by vacancy
                            for (int i = 0; i < vacList.Count(); i++)
                            {
                                int vacID = vacList[i];

                                positions = ORSDataProvider.GetVacAvailableSlots(vacID);
                                maxAppns = maxAppnPerPosition * positions;

                                UpdateAggregates(vm.InterviewID, vacID);

                                ResetAssessments(vm.InterviewID, vacID);
                                //do another assessment
                                //do the assessment 
                                if (interview.AssessmentType == "PASS OR FAIL")
                                {
                                    PerformAssessmentByPassFail(vm.InterviewID, passMark,  maxAppns, vacID);
                                }
                                else if (interview.AssessmentType == "RANKING")
                                {
                                    //if the assess is by ranking, then assign positions
                                    PerformAssessmentByRanking(vm.InterviewID, maxAppns, vacID);
                                }
                                else if (interview.AssessmentType == "BOTH")
                                {
                                    //if the assess is by ranking, then assign positions
                                    PerformAssessmentByBoth(vm.InterviewID,  maxAppns, vacID, passMark);
                                }

                            }

                            
                        }

                        break;
                    case "Approve":
                        if (vm.VacID == 0)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The vacancy is required!";
                            return View(vm);
                        }
                        //get the plan 
                        //List<int> vcList = ORSDataProvider.GetPlanVacList(vm.InterviewID);
                        List<int> appnList = new List<int>();

                        var model = (from m in db.AggregateScores
                                     from n in db.InterviewSchedules
                                     where m.VacancyID == vm.VacID && m.Selected && n.InterviewID == vm.InterviewID && m.ScheduleID == n.ScheduleID
                                     select m.AppnID).ToList();

                        //bailout if no applicants
                        if (model.Count() == 0)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "No applications found!";
                            return View(vm);
                        }

                        for (int i = 0; i < model.Count(); i++)
                        {
                            var appnID = model[i];
                            appnList.Add(appnID);

                        }

                        //create the workflow
                        //CreateWorkflow(vm.VacID, vm.InterviewID, appnList);

                        Session["VacID"] = vm.VacID;
                        Session["InterviewID"] = vm.InterviewID;
                        Session["WorkflowList"] = appnList;
                        return RedirectToAction("BulkCreateWF","Util", new { wfType = "Applications", wfProcess = "Interview Stage Approval"});


                    case "Notify":
                        {
                            if (vm.VacID == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The vacancy is required!";
                                return View(vm);
                            }
                            //var bResult = RankResults(vm.InterviewID);
                            //send notifications to all approved aggregates
                            appnList = new List<int>();

                            model = (from m in db.AggregateScores
                                     from n in db.InterviewSchedules
                                     where m.Selected && m.ApprovalStatus == "Approved" && m.ScheduleID == n.ScheduleID && n.InterviewID == vm.InterviewID && m.VacancyID == vm.VacID
                                     select m.AppnID).ToList();

                            //bailout if no applicants
                            if (model.Count() == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "There are no applicants to notify!";
                                return View(vm);
                            }

                            for (int i = 0; i < model.Count(); i++)
                            {
                                var appnID = model[i];
                                appnList.Add(appnID);

                            }

                            //create the workflow
                            //CreateWorkflow(vm.VacID, vm.InterviewID, appnList);

                            Session["InterviewID"] = vm.InterviewID;
                            Session["VacID"] = vm.VacID;
                            Session["Applicantlist"] = appnList;
                            return RedirectToAction("BulkCreate", "Notification", new { source = "Applicants" });

                        }
                    case "Notify Unsuccessful":
                        {
                            if (vm.VacID == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The vacancy is required!";
                                return View(vm);
                            }
                            //var bResult = RankResults(vm.InterviewID);
                            //send notifications to all approved aggregates
                            appnList = new List<int>();

                            model = (from m in db.AggregateScores
                                     from n in db.InterviewSchedules
                                     where !m.Selected && m.ApprovalStatus != "Approved" && m.ScheduleID == n.ScheduleID && n.InterviewID == vm.InterviewID && m.VacancyID == vm.VacID
                                     select m.AppnID).ToList();

                            //bailout if no applicants
                            if (model.Count() == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "There are no applicants to notify!";
                                return View(vm);
                            }

                            for (int i = 0; i < model.Count(); i++)
                            {
                                var appnID = model[i];
                                appnList.Add(appnID);

                            }

                            //create the workflow
                            //CreateWorkflow(vm.VacID, vm.InterviewID, appnList);

                            Session["InterviewID"] = vm.InterviewID;
                            Session["VacID"] = vm.VacID;
                            Session["Applicantlist"] = appnList;
                            return RedirectToAction("BulkCreate", "Notification", new { source = "Applicants" });

                        }

                    case "Schedule":
                        //create the list of applications and call the scheduler
                        {
                            if (vm.VacID == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The vacancy is required!";
                                return View(vm);
                            }

                            //get next interview
                            var nxt = (from m in db.Interviews
                                      where m.PreviousInterviewID == vm.InterviewID && m.VacID == vm.VacID
                                      select m).FirstOrDefault();
                            if (nxt == null)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "There is no next interview for this plan!";
                                return View(vm);
                            }
                            int nextInterviewID = nxt.InterviewID;
                            //var bResult = RankResults(vm.InterviewID);
                            //send notifications to all approved aggregates
                            appnList = new List<int>();

                            model = (from m in db.AggregateScores
                                     from n in db.InterviewSchedules
                                     where m.Selected && m.ApprovalStatus == "Approved" && m.ScheduleID == n.ScheduleID && n.InterviewID == vm.InterviewID && m.VacancyID == vm.VacID
                                     select m.AppnID).ToList();

                            //bailout if no applicants
                            if (model.Count() == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "There are no applicants to schedule!";
                                return View(vm);
                            }

                            for (int i = 0; i < model.Count(); i++)
                            {
                                var appnID = model[i];
                                appnList.Add(appnID);

                            }

                            TempData["ListType"] = "Application IDs";
                            Session["Applicantlist"] = appnList;                    
                            return RedirectToAction("Schedule", "InterviewSchedule", new { id = nextInterviewID });
                        }
                    case "Offer":
                        //creat the list applications and call bulk create offer

                        break;


                }

                return RedirectToAction("ViewScores", new { id = vm.InterviewID });
            }
            else
            {
                ViewBag.ErrorMessage = "There validation errors. Operation aborted";
                ViewBag.ProcessResult = false;
            }

            return View(vm);
        }

        #region Aggregate Helpers
        private void CreateWorkflow(int vacID, int interviewID, List<int> listCommon)
        {
            if (listCommon.Count() == 0)
            {
                return;
            }
            var vacList = (from m in db.InterviewPlans
                           from n in db.Interviews
                           where m.PlanID == n.PlanID && n.InterviewID == interviewID
                           select m.VacList).FirstOrDefault();

            Workflow wf = new Workflow
            {
                WFType = "Applications",
                WFApprover = "",
                WFCurrentOwner = (SecurityDataProvider.GetUserID((string)Session["CurrentUser"])).ToString(),
                WFPreparer = (SecurityDataProvider.GetUserID((string)Session["CurrentUser"])).ToString(),
                WFStatus = "Incomplete",
                Approved = false,
                Verified1 = false,
                Verified2 = false,
                Verified3 = false,
                WFProcess = "Interview Stage Approval",
                CreateDate = DateTime.Now,
                CreatedBy = (string)Session["CurrentUser"],
                InterviewID = interviewID,
                Vacancies = vacList,
                VacID = vacID

            };

            db.Workflows.Add(wf);
            try
            {
               db.SaveChanges();
            }
            catch
            {

            }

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
                catch
                {

                }

            }
        }
        private void AddAggregates(int interviewID, int vacID)
        {
            //check and make sure all schedules have been initiated
            var amodel = (from m in db.InterviewSchedules
                          where m.InterviewID == interviewID && m.Status != "Initiated"
                          select m).FirstOrDefault();
            if (amodel != null)
            {
                return;
            }

            //check to ensure all interviewers have submitted scores

            var imodel = (from m in db.ScoreSheets
                          from n in db.InterviewSchedules
                          from p in db.Appns
                          where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && n.AppnID == p.AppnID && p.VacID == vacID && m.Status != "Submitted"
                          select m).FirstOrDefault();
            if (imodel != null)
            {
                return;
            }

            decimal passMark = ORSDataProvider.GetInterviewPassMark(interviewID);
            string assessmentType = ORSDataProvider.GetInterviewAssessmentType(interviewID);
            int selection = ORSDataProvider.GetInterviewSelection(interviewID);
            bool requirePreviousScoe = ORSDataProvider.InterviewRequiresPreviousScore(interviewID);
            int maxAppnPerPosition = ORSDataProvider.GetInterviewMaxApplications(interviewID);
            if (maxAppnPerPosition == 0)
            {
                if (passMark > 0)
                {
                    maxAppnPerPosition = ORSDataProvider.CountOfInterviewApplicants(interviewID);
                }
                else
                {
                    return;
                }
            }
            int positions = ORSDataProvider.GetVacancyPositions(interviewID);
            int maxAppns = maxAppnPerPosition * positions;
            int prevInterviewID = ORSDataProvider.GetPreviousScoreInterview(interviewID);
            decimal? contribution = ORSDataProvider.GetPreviousScoreContribution(prevInterviewID) != null ? ORSDataProvider.GetPreviousScoreContribution(prevInterviewID) : 0;
            decimal? previousScore;

            var model = (from m in db.InterviewSchedules
                         where m.InterviewID == interviewID
                         select m).ToList();
            //for each schedule create a row of scores
            for (int i = 0; i < model.Count(); i++)
            {
                //check if this candidate has applied for the specified vacancy

                //id = ScheduleID
                var id = model[i].ScheduleID;
                previousScore = 0;
                int appnID = ORSDataProvider.GetAppnID(model[i].CandidateID, vacID);
                if (appnID == 0) continue;
                
                //if a previous interview score is required
                if (requirePreviousScoe)
                {
                    if (model[i].AppnID != null)
                    {
                        //search for the score of the previous interview
                        //first get the schedule
                        int? prevScheduleID = ORSDataProvider.GetSchedule(prevInterviewID, (int)model[i].AppnID);

                        //then get the average score
                        if (prevScheduleID != null)
                        {
                            previousScore = ORSDataProvider.GetScheduleAggregateScore((int)prevScheduleID);
                        }
                    }
                }

                //check if there any score sheets
                ScoreSheet ss = db.ScoreSheets.FirstOrDefault(it => it.ScheduleID == id);
                if (ss == null)
                {
                    break;
                }

                //check if aggregate already exists. if it exists then we don't remove it first
                AggregateScore ag = db.AggregateScores.FirstOrDefault(it => it.ScheduleID == id);

                if (ag != null)
                {
                    db.AggregateScores.Remove(ag);
                    try
                    {
                       db.SaveChanges();
                    }
                    catch
                    {
                        break;
                    }
                }

                var scoresheets = (from m in db.ScoreSheets
                                   where m.ScheduleID == id
                                   orderby m.TotalScore
                                   group m by m.ScheduleID into scheduleGroup
                                   select new
                                   {
                                       ScheduleID = scheduleGroup.Key,
                                       AverageScore = scheduleGroup.Average(p => p.TotalScore),
                                       AverageMaxScore = scheduleGroup.Average(p => p.TotalMaxScore),
                                       MinScore = scheduleGroup.Min(p => p.TotalScore),
                                       MaxScore = scheduleGroup.Max(p => p.TotalScore),
                                       SDScore = 0 //CalculateStdDev(id)

                                   }).ToList();


                decimal? finalAverageScore = contribution * previousScore / 100 + (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].AverageScore * (100 - contribution) / 100;

                AggregateScore ag1 = new AggregateScore
                {
                    ScheduleID = scoresheets[0].ScheduleID,
                    AverageScore = (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].AverageScore,
                    MinScore = (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].MinScore,
                    MaxScore = (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].MaxScore,
                    SDScore = (decimal)scoresheets[0].SDScore,
                    PrevInterviewScore = previousScore,
                    Contribution = contribution,
                    FinalAverageScore = finalAverageScore,
                    CandidateID = model[i].CandidateID,
                    VacancyID = vacID,
                    AppnID = appnID
                    //Assessment = passMark > 0 ? (scoresheets[0].AverageScore >= passMark ? "Pass" : "Fail") : ""
                    //Assessment = passMark > 0 ? (finalAverageScore >= passMark ? "Pass" : "Fail") : ""
                };


                db.AggregateScores.Add(ag1);
                try
                {
                   db.SaveChanges();
                }
                catch 
                {
                    //errMsg += e.Message + " ";
                    //failureCount++;
                    continue;
                }


            }

        }

        private void UpdateAggregates(int interviewID, int vacID)
        {
            
            int selection = ORSDataProvider.GetInterviewSelection(interviewID);
            bool requirePreviousScoe = ORSDataProvider.InterviewRequiresPreviousScore(interviewID);
            int maxAppnPerPosition = ORSDataProvider.GetInterviewMaxApplications(interviewID);
            if (maxAppnPerPosition == 0)  
            {
                
                    maxAppnPerPosition = ORSDataProvider.CountOfInterviewApplicants(interviewID);
            }
            int positions = ORSDataProvider.GetVacancyPositions(interviewID);
            //maxAppns = maxAppnPerPosition * positions;
            int prevInterviewID = ORSDataProvider.GetPreviousScoreInterview(interviewID);
            decimal? contribution = ORSDataProvider.GetPreviousScoreContribution(prevInterviewID) != null ? ORSDataProvider.GetPreviousScoreContribution(prevInterviewID) : 0;
            decimal? previousScore;

            var model = (from m in db.InterviewSchedules
                         where m.InterviewID == interviewID
                         select m).ToList();

            for (int i = 0; i < model.Count(); i++)
            {
                var id = model[i].ScheduleID;

                //check if there any score sheets
                ScoreSheet ss = db.ScoreSheets.FirstOrDefault(it => it.ScheduleID == id);
                if (ss == null)
                {
                    break;
                }

                previousScore = 0;

                //if a previous interview score is required
                if (requirePreviousScoe)
                {
                    if (model[i].AppnID != null)
                    {
                        //search for the score of the previous interview
                        //first get the schedule
                        int? prevScheduleID = ORSDataProvider.GetSchedule(prevInterviewID, (int)model[i].AppnID);

                        //then get the average score
                        if (prevScheduleID != null)
                        {
                            previousScore = ORSDataProvider.GetScheduleAggregateScore((int)prevScheduleID);
                        }
                    }
                }


                //check if aggregate already exists
                AggregateScore ag = db.AggregateScores.FirstOrDefault(it => it.ScheduleID == id);

                if (ag == null)  //if it does not exist then no need to proceed. this is an update
                {
                    break;
                }


                var scoresheets = (from m in db.ScoreSheets
                                   where m.ScheduleID == id
                                   orderby m.TotalScore
                                   group m by m.ScheduleID into scheduleGroup
                                   select new
                                   {
                                       ScheduleID = scheduleGroup.Key,
                                       AverageScore = scheduleGroup.Average(p => p.TotalScore),
                                       AverageMaxScore = scheduleGroup.Average(p => p.TotalMaxScore),
                                       MinScore = scheduleGroup.Min(p => p.TotalScore),
                                       MaxScore = scheduleGroup.Max(p => p.TotalScore),
                                       SDScore = 0 //CalculateStdDev(id)

                                   }).ToList();

                //save changes
                ag.AverageScore = (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].AverageScore;
                ag.MinScore = (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].MinScore;
                ag.MaxScore = (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].MaxScore;
                ag.SDScore = (decimal)scoresheets[0].SDScore;
                ag.PrevInterviewScore = previousScore;
                ag.Contribution = contribution;
                ag.FinalAverageScore = contribution * previousScore / 100 + (100 / scoresheets[0].AverageMaxScore) * scoresheets[0].AverageScore * (100 - contribution) / 100;

                db.Entry(ag).State = EntityState.Modified;
                try
                {
                   db.SaveChanges();

                }
                catch 
                {
                    //errMsg += e.Message + " ";
                    //failureCount++;
                    continue;
                }


            }
        }

        private void PerformAssessmentByRanking(int interviewID, int maxAppns, int vacID)
        {
            var model1 = (from m in db.AggregateScores
                          from n in db.InterviewSchedules
                          where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && m.VacancyID == vacID
                          orderby m.FinalAverageScore descending
                          select m).ToList();

            int rank = 0;
            int mark = 0;
            if (model1.Count() > 0 && maxAppns > 0)
            {
                //set the starting mark
                mark = Convert.ToInt32(model1[0].FinalAverageScore * 100);
            }
            else
            {
                return; //if there are rows
            }

            bool repeat = false;
            //bool selected = false;
            int countRepeats = 0;
            for (int i = 0; i < model1.Count(); i++)
            {
                if (i == 0)  //get the first value
                {
                    mark = Convert.ToInt32(model1[0].FinalAverageScore * 100);

                    if (maxAppns > 0)
                    {
                        rank++;
                        model1[0].Ranking = rank;
                        model1[0].RankSelected = true;
                        model1[0].Selected = true;
                        maxAppns = maxAppns - 1;
                        db.Entry(model1[0]).State = EntityState.Modified;
                    }
                    else
                    {
                        break;
                    }

                }
                else
                {
                    if (mark > Convert.ToInt32(model1[i].FinalAverageScore * 100))  //if next value is strictly less than previous value increment rank
                    {
                        mark = Convert.ToInt32(model1[i].FinalAverageScore * 100);
                        if (maxAppns > 0)
                        {
                            rank++;
                            model1[i].Ranking = rank;
                            model1[i].RankSelected = true;
                            model1[i].Selected = true;
                            maxAppns = maxAppns - 1;
                            db.Entry(model1[i]).State = EntityState.Modified;
                        }
                        else
                        {
                            break;
                        }


                    }
                    else if (mark == Convert.ToInt32(model1[i].FinalAverageScore * 100))
                    {
                        repeat = true;
                        int k = i;  //start from i
                        countRepeats = 1;
                        //how many positions still left. repeating positions must be less than the remaining ones
                        //if repeating positions exceed the remaining positions then all are not selected. 
                        //otherwise the repeating positions are all selected
                        int remPositions = maxAppns;
                        while (repeat && k < model1.Count())
                        {
                            if (mark == Convert.ToInt32(model1[k].FinalAverageScore * 100))
                            {
                                k++;
                                countRepeats++;
                            }
                            else
                            {
                                repeat = false;
                            }
                        }
                        int repeatRank = rank;  //fix the ranking for the repeated values
                        if (countRepeats <= remPositions) //then select all repeats
                        {
                            for (int j = i; j < i + countRepeats; j++)
                            {
                                rank++;  //increment ranking to keep track
                                model1[j].Ranking = repeatRank;  //assign repeat rank
                                model1[j].RankSelected = true;
                                model1[j].Selected = true;
                                maxAppns = maxAppns - 1; //still decrement available positions
                                db.Entry(model1[j]).State = EntityState.Modified;
                            }

                            i = i + countRepeats;
                        }
                        else
                        {
                            //reject all repeats and all remaining applications and stop
                            for (int j = i - 1; j < model1.Count(); j++)
                            {
                                model1[j].RankSelected = false;
                                model1[j].Selected = false;
                                db.Entry(model1[j]).State = EntityState.Modified;
                            }
                            break;
                        }


                    }
                }


            }

            try
            {

               db.SaveChanges();
            }
            catch 
            {
                return;
            }
            
            return;

        }


        private void PerformAssessmentByBoth(int interviewID, int maxAppns, int vacID, decimal passMark)
        {
            var model1 = (from m in db.AggregateScores
                                   from n in db.InterviewSchedules
                                   where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && m.VacancyID == vacID
                                   orderby m.FinalAverageScore descending
                                   select m).ToList();


            //first assess by ranking and then by pass mark


            int rank = 0;
            int mark = 0;
            if (model1.Count() > 0)
            {
                //set the starting mark
                mark = Convert.ToInt32(model1[0].FinalAverageScore * 100);
            }

            bool repeat = false;
            //bool selected = false;
            int countRepeats = 0;
            for (int i = 0; i < model1.Count(); i++)
            {
                if (i == 0)  //get the first value
                {
                    mark = Convert.ToInt32(model1[0].FinalAverageScore * 100);

                    if (maxAppns > 0)
                    {
                        rank++;
                        model1[0].Ranking = rank;
                        model1[0].RankSelected = true;
                        maxAppns = maxAppns - 1;
                        db.Entry(model1[0]).State = EntityState.Modified;
                    }
                    else
                    {
                        break;
                    }

                }
                else
                {
                    if (mark > Convert.ToInt32(model1[i].FinalAverageScore * 100))  //if next value is strictly less than previous value increment rank
                    {
                        mark = Convert.ToInt32(model1[i].FinalAverageScore * 100);
                        if (maxAppns > 0)
                        {
                            rank++;
                            model1[i].Ranking = rank;
                            model1[i].RankSelected = true;
                            maxAppns = maxAppns - 1;
                            db.Entry(model1[i]).State = EntityState.Modified;
                        }
                        else
                        {
                            break;
                        }


                    }
                    else if (mark == Convert.ToInt32(model1[i].FinalAverageScore * 100))
                    {
                        repeat = true;
                        //maxAppns = maxAppns; //if a repeat is found then raise positions
                        int k = i;  //start from i
                        countRepeats = 1;
                        //how many positions still left. repeating positions must be less than the remaining ones
                        //if repeating positions exceed the remaining positions then all are not selected. 
                        //otherwise the repeating positions are all selected
                        int remPositions = maxAppns + 1;
                        while (repeat && k < model1.Count())
                        {
                            if (mark == Convert.ToInt32(model1[k].FinalAverageScore * 100))
                            {
                                k++;
                                countRepeats++;
                            }
                            else
                            {
                                repeat = false;
                            }
                        }
                        int repeatRank = rank;  //fix the ranking for the repeated values
                        if (countRepeats <= remPositions) //then select all repeats
                        {
                            for (int j = i; j < i-1 + countRepeats; j++)
                            {
                                rank++;  //increment ranking to keep track
                                model1[j].Ranking = repeatRank;  //assign repeat rank
                                model1[j].RankSelected = true;
                                maxAppns = maxAppns - 1; //still decrement available positions
                                db.Entry(model1[j]).State = EntityState.Modified;
                            }

                            i = i-2 + countRepeats; //set the position of counter
                        }
                        else
                        {
                            //reject all repeats and all remaining applications and stop
                            for (int j = i - 1; j < model1.Count(); j++)
                            {
                                model1[j].RankSelected = false;
                                model1[j].Ranking = null;
                                db.Entry(model1[j]).State = EntityState.Modified;
                            }
                            break;
                        }


                    }
                }

            }

            try
            {

               db.SaveChanges();
            }
            catch 
            {
                return;
            }
            //after ranking then there is final assessment

            var model = (from m in db.AggregateScores
                          from n in db.InterviewSchedules
                          where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && m.VacancyID == vacID
                          orderby m.FinalAverageScore descending
                          select m).ToList();

            for (int i = 0; i < model.Count(); i++)
            {
                if (model[i].FinalAverageScore >= passMark && model[i].RankSelected)
                {
                    model[i].Assessment = "Pass";
                    model[i].Selected = true;
                }
                else
                {
                    model[i].Assessment = "Fail";
                    model[i].Selected = false;
                }
                db.Entry(model[i]).State = EntityState.Modified;
            }

            try
            {

               db.SaveChanges();
            }
            catch
            {
                return;
            }

            return;
        }

        private void ResetAssessments(int interviewID, int vacID)
        {
            var model2 = (from m in db.AggregateScores
                          from n in db.InterviewSchedules
                          where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && m.VacancyID == vacID
                          select m.Id).ToList();
            for (int i = 0; i < model2.Count(); i++)
            {
                int id = model2[i];
                AggregateScore ags = db.AggregateScores.Find(id);
                if (ags != null)
                {
                    ags.Ranking = null;
                    ags.Assessment = null;
                    ags.Selected = false;
                    ags.RankSelected = false;

                    db.Entry(ags).State = EntityState.Modified;
                }
            }

            try
            {
               db.SaveChanges();
            }
            catch
            {
                return;
            }
            return;
        }

        /// <summary>
        /// Assess scores using the pass mark and available positions only
        /// </summary>
        /// <param name="interviewID"></param>
        /// <param name="passMark"></param>
        /// <param name="maxAppns"></param>
        private void PerformAssessmentByPassFail(int interviewID, decimal passMark,  int maxAppns, int vacID)
        {
            var model2 = (from m in db.AggregateScores
                          from n in db.InterviewSchedules
                          where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID && m.VacancyID == vacID
                          orderby m.FinalAverageScore descending
                          select m).ToList();
            
            if (model2.Count() == 0) return;

            for (int i = 0; i < model2.Count(); i++)
            {
                AggregateScore ags = db.AggregateScores.Find(model2[i].Id);
                if (passMark > 0)
                {
                    if (model2[i].FinalAverageScore >= passMark)  //if final average score is greater than pass mark
                    {
                        if (maxAppns > 0)  //make sure not to exceed maximum applications per position. this reduces the available slots
                        {
                            ags.Assessment = "Pass";
                            ags.Selected = true;
                            maxAppns = maxAppns - 1;
                        }
                        else
                        {
                            ags.Assessment = "Fail";
                            ags.Selected = false;
                        }

                    }
                    else
                    {
                        ags.Assessment = "Fail";
                        ags.Selected = false;
                    }
                }
                db.Entry(ags).State = EntityState.Modified;


            }

            //save aggregate
            try
            {

               db.SaveChanges();
            }
            catch
            {
                return;
            }


        }

        #endregion Aggregate Helpers
        
        /// <summary>
        /// View aggregate score sheet for the selected interview plan
        /// </summary>
        /// <param name="id">InterviewID</param>
        /// <returns></returns>
        [CustomAuthorize("Interview_ViewScores")]
        public ActionResult ViewScores(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Scores" });
            }

            Session["InterviewID"] = (int)id;

            var model = from m in db.AggregateScores
                        from n in db.InterviewSchedules
                        from x in db.Candidates
                        orderby m.VacancyID ascending, m.FinalAverageScore descending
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
                            RankSelected = m.RankSelected,
                            Selected = m.Selected,
                            Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                            FinalAverageScore = m.FinalAverageScore,
                            PrevInterviewScore = m.PrevInterviewScore,
                            Contribution = m.Contribution,
                            ApprovalStatus = m.ApprovalStatus,
                            SelectionMethod = m.SelectionMethod
                        };

            ViewBag.InterviewID = (int)id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            //log the event
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Viewed scores for interview " + id, "Scores", (string)Session["CurrentUser"]);

            return View(model.ToList());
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
                        orderby m.VacancyID ascending, m.FinalAverageScore descending
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == id & n.CandidateID == x.CandidateID
                        select new
                        {
                            m.Id,
                            m.ScheduleID,
                            m.MinScore,
                            m.MaxScore,
                            m.AverageScore,
                            m.SDScore,
                            n.InterviewDate,
                            m.Ranking,
                            m.Assessment,
                            m.RankSelected,
                            m.Selected,
                            Name = (x.Surname + " " + (x.FirstName + " " + x.MiddleName).Trim()).Trim(),
                            m.FinalAverageScore,
                            m.PrevInterviewScore,
                            m.Contribution,
                            m.ApprovalStatus,
                            m.SelectionMethod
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

                        if (item.ApprovalStatus != "Approved")
                        {
                            model.Remove(item);
                        }
                        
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
                        orderby m.VacancyID ascending, m.FinalAverageScore descending
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID & n.CandidateID == x.CandidateID
                        select new
                        {
                            m.Id,
                            m.ScheduleID,
                            m.MinScore,
                            m.MaxScore,
                            m.AverageScore,
                            m.SDScore,
                            n.InterviewDate,
                            m.Ranking,
                            m.Assessment,
                            m.RankSelected,
                            m.Selected,
                            Name = (x.Surname + " " + (x.FirstName + " " + x.MiddleName).Trim()).Trim(),
                            m.FinalAverageScore,
                            m.PrevInterviewScore,
                            m.Contribution,
                            m.ApprovalStatus,
                            m.SelectionMethod
                        };
            ViewBag.InterviewID = interviewID;
            return PartialView("_gvScorePartial", model1.ToList());
        }
        [CustomAuthorize("Interview_SelectAggregate")]
        public async Task<ActionResult> SelectAggregate(int id)
        {

            var model = await (from m in db.AggregateScores
                        from n in db.InterviewSchedules
                        from x in db.Candidates
                        where m.ScheduleID == n.ScheduleID && m.Id == (int)id & n.CandidateID == x.CandidateID
                        select new ScoresListVM
                        {
                            Id = id,
                            ScheduleID = m.ScheduleID,
                            MinScore = m.MinScore,
                            MaxScore = m.MaxScore,
                            AverageScore = m.AverageScore,
                            SDScore = m.SDScore,
                            InterviewDate = (DateTime)n.InterviewDate,
                            Ranking = m.Ranking,
                            Assessment = m.Assessment,
                            RankSelected = m.RankSelected,
                            Selected = m.Selected,
                            Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                            FinalAverageScore = m.FinalAverageScore,
                            PrevInterviewScore = m.PrevInterviewScore,
                            Contribution = m.Contribution,
                            ApprovalStatus = m.ApprovalStatus,
                            SelectionMethod = m.SelectionMethod,
                            InterviewID = n.InterviewID
                        }).FirstOrDefaultAsync();

            if (model == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            model.Selected = true;
            
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SelectAggregate(ScoresListVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                AggregateScore ags = db.AggregateScores.Find(vm.Id);
                if (ags == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! The aggregate was not found! See system administrator for help";
                    return View(vm);
                }

                ags.Selected = vm.Selected;
                ags.SelectionMethod = "MANUAL";

                ags.LastUpdateDate = DateTime.Now;
                ags.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(ags).State = EntityState.Modified;
                try
                {
                    await db.SaveChangesAsync();
                    return RedirectToAction("ViewScores", new { id = vm.InterviewID });
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! " + e.Message;
                    return View(vm);
                }
                
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Interview_DeselectAggregate")]
        public async Task<ActionResult> DeselectAggregate(int id)
        {

            var model = await (from m in db.AggregateScores
                         from n in db.InterviewSchedules
                         from x in db.Candidates
                         where m.ScheduleID == n.ScheduleID && m.Id == (int)id & n.CandidateID == x.CandidateID
                         select new ScoresListVM
                         {
                             Id = id,
                             ScheduleID = m.ScheduleID,
                             MinScore = m.MinScore,
                             MaxScore = m.MaxScore,
                             AverageScore = m.AverageScore,
                             SDScore = m.SDScore,
                             InterviewDate = (DateTime)n.InterviewDate,
                             Ranking = m.Ranking,
                             Assessment = m.Assessment,
                             RankSelected = m.RankSelected,
                             Selected = m.Selected,
                             Name = (x.FirstName.Length > 0 ? x.FirstName + " " : "") + (x.MiddleName.Length > 0 ? x.MiddleName + " " : "") + x.Surname,
                             FinalAverageScore = m.FinalAverageScore,
                             PrevInterviewScore = m.PrevInterviewScore,
                             Contribution = m.Contribution,
                             ApprovalStatus = m.ApprovalStatus,
                             SelectionMethod = m.SelectionMethod,
                             InterviewID = n.InterviewID
                         }).FirstOrDefaultAsync();

            if (model == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            model.Selected = false;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeselectAggregate(ScoresListVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                AggregateScore ags = await db.AggregateScores.FindAsync(vm.Id);
                if (ags == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! The aggregate was not found! See system administrator for help";
                    return View(vm);
                }

                ags.Selected = vm.Selected;
                ags.SelectionMethod = "MANUAL";

                ags.LastUpdateDate = DateTime.Now;
                ags.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(ags).State = EntityState.Modified;
                try
                {
                    await db.SaveChangesAsync();
                    return RedirectToAction("ViewScores", new { id = vm.InterviewID });
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! " + e.Message;
                    return View(vm);
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Interview_ApproveAggregate")]
        public async Task<ActionResult> ApproveAggregate(int id)
        {
            List<int> appnList = new List<int>();

            var model = await (from m in db.AggregateScores
                         from n in db.InterviewSchedules
                         from p in db.Interviews
                         where m.Id == id && m.Selected && m.ScheduleID == n.ScheduleID && n.InterviewID == p.InterviewID
                         select new {
                         m.AppnID,
                         n.InterviewID,
                         p.VacID
                         
                         }).ToListAsync();

            //bailout if no applicants
            if (model.Count() == 0)
            {
                string msg = "The selected action is not allowed for the selected aggregate!";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Aggregate Approval Error", "The operation is aborted", false);
                return RedirectToAction("ShowError", "Error", new { });
            }
            var appnID = model[0].AppnID;
            appnList.Add(appnID);

            Session["VacID"] = model[0].VacID;
            Session["InterviewID"] = model[0].InterviewID;
            Session["WorkflowList"] = appnList;
            return RedirectToAction("BulkCreateWF", "Util", new { wfType = "Applications", wfProcess = "Interview Stage Approval" });

        }

        [CustomAuthorize("Interview_NotifyAggregate")]
        public async Task<ActionResult> NotifyAggregate(int id)
        {


            List<int> appnList = new List<int>();

            var model = await (from m in db.AggregateScores
                     from n in db.InterviewSchedules
                     from p in db.Interviews
                     where m.Id==id && m.Selected && m.ApprovalStatus == "Approved" && m.ScheduleID == n.ScheduleID && n.InterviewID == p.InterviewID
                     select new {
                     m.AppnID,
                     n.InterviewID,
                     p.VacID
                     
                     }).ToListAsync();

            //bailout if no applicants
            if (model.Count() == 0)
            {
                string msg = "The selected action is not allowed for the selected aggregate!";
                TempData["ErrorObject"] = ORSDataProvider.CreateMsgObject(msg, "Aggregate Approval Error", "The operation is aborted", false);
                return RedirectToAction("ShowError", "Error", new { });
            }

            var appnID = model[0].AppnID;
            appnList.Add(appnID);


            //create the workflow
            //CreateWorkflow(vm.VacID, vm.InterviewID, appnList);

            Session["InterviewID"] = model[0].InterviewID;
            Session["VacID"] = model[0].VacID;
            Session["Applicantlist"] = appnList;
            return RedirectToAction("BulkCreate", "Notification", new { source = "Applicants" });

        }
        #endregion Aggregates

        #region Ranking Template
        [CustomAuthorize("Interview_ViewRankingTemplates")]
        public ActionResult ViewRankingTemplates()
        {
            var model = from m in db.RankingTemplates
                        select m;

            return View(model.ToList());

        }

        [ValidateInput(false)]
        public ActionResult gvRankingTemplatePartial()
        {
            var model = from m in db.RankingTemplates
                        
                        select m;

            return PartialView("_gvRankingTemplatePartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvRankingTemplatePartialDelete(System.Int32 rankTemplateID)
        {
            var model = db.RankingTemplates;
            
            //int templateID = 0;

            if (rankTemplateID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.RankTemplateID == rankTemplateID);
                    if (item != null)
                    {
                        //templateID = item.RankTemplateID;
                        model.Remove(item);
                    }

                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }


            return PartialView("_gvRankingTemplatePartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvRankingTemplatePartialUpdate(ORS.Models.RankingTemplate item)
        {
            var model = db.RankingTemplates;

            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.RankTemplateID == item.RankTemplateID);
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


            return PartialView("_gvRankingTemplatePartial", model.ToList());
        }
        /// <summary>
        /// Creates a ranking template
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Interview_CreateRankingTemplate")]
        public ActionResult CreateRankingTemplate()
        {

            RankingTemplateVM vm = new RankingTemplateVM
            {
                Enabled = true
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreateRankingTemplate(RankingTemplateVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.RankTemplateName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The template name is required";
                    return View(vm);
                }
                RankingTemplate template = new RankingTemplate
                {
                    RankTemplateName = vm.RankTemplateName,
                    Enabled = vm.Enabled
                };

                db.RankingTemplates.Add(template);
                await db.SaveChangesAsync();
                return RedirectToAction("ViewRankingTemplates");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Interview_ViewRankTemplateDetails")]
        public async Task<ActionResult> ViewRankTemplateDetails(int id)
        {
            var model = await (from m in db.RankingTemplateDetails
                        where m.RankTemplateID == id
                        select new RankingTemplateDetailVM
                        {
                            RankTemplateID = m.RankTemplateID,
                            RankingArea = m.RankingArea,
                            Specification = m.Specification,
                            Weight = m.Weight
                        }).ToListAsync();

            ViewBag.RankTemplateID = id;
            return View(model);

        }

        [ValidateInput(false)]
        public ActionResult gvRankingTemplateDetailPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }
            var model = from m in db.RankingTemplateDetails
                        where m.RankTemplateID == id
                        select m;

            return PartialView("_gvRankingTemplateDetailPartial", model.ToList());
        }


        /// <summary>
        /// Creates a detail for a ranking template
        /// </summary>
        /// <param name="id">RankTemplateID</param>
        /// <returns></returns>
        [CustomAuthorize("Interview_CreateRankingDetail")]
        public ActionResult CreateRankingDetail(int id)
        {
            
            RankingTemplateDetailVM vm = new RankingTemplateDetailVM
            {
                RankTemplateID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> CreateRankingDetail(RankingTemplateDetailVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                RankingTemplateDetail detail = new RankingTemplateDetail
                {
                    RankingArea = vm.RankingArea,
                    Specification = vm.Specification,
                    Weight = vm.Weight,
                    RankTemplateID = vm.RankTemplateID,
                    LowerSpec = vm.LowerSpec,
                    UpperSpec = vm.UpperSpec,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.RankingTemplateDetails.Add(detail);
                await db.SaveChangesAsync();
                return RedirectToAction("ViewRankTemplateDetails", new { id =  vm.RankTemplateID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        /// <summary>
        /// Edits a rank template detail
        /// </summary>
        /// <param name="id">RankTemplateDetailID</param>
        /// <returns></returns>
        [CustomAuthorize("Interview_EditRankingDetail")]
        public async Task<ActionResult> EditRankingDetail(int id)
        {

            RankingTemplateDetail detail = await db.RankingTemplateDetails.FindAsync(id);

            if (detail == null)
            {
                return HttpNotFound();
            }


            RankingTemplateDetailVM vm = new RankingTemplateDetailVM
            {
                RankTemplateDetailID = id,
                RankTemplateID = detail.RankTemplateID,
                RankingArea = detail.RankingArea,
                Specification = detail.Specification,
                Weight = detail.Weight,
                LowerSpec = detail.LowerSpec,
                UpperSpec = detail.UpperSpec
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<ActionResult> EditRankingDetail(RankingTemplateDetailVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                RankingTemplateDetail detail = await db.RankingTemplateDetails.FindAsync(vm.RankTemplateDetailID);

                if (detail == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! The detail could not be found! Someone else could have deleted it";
                    return View();
                }

                detail.RankingArea = vm.RankingArea;
                detail.Specification = vm.Specification;
                detail.Weight = vm.Weight;
                detail.LowerSpec = vm.LowerSpec;
                detail.UpperSpec = vm.UpperSpec;
                //detail.RankTemplateID = vm.RankTemplateID;
                detail.LastUpdateDate = DateTime.Now;
                detail.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(detail).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("ViewRankTemplateDetails", new { id = vm.RankTemplateID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }


        #endregion Ranking Template

        #region Application Ranking
        [CustomAuthorize("Interview_ApplicationRanking")]
        public async Task<ActionResult> ApplicationRanking(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Ranking" });
            }

            var model = await (from m in db.AppnSummaryRankings
                        where m.InterviewID == id
                        select m).ToListAsync();
            ViewBag.InterviewID = id;
            return View(model);
        }


        [ValidateInput(false)]
        public ActionResult gvAppnRankingPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }

            var model = from m in db.AppnSummaryRankings
                        where m.InterviewID == id
                        select m;
            return PartialView("_gvAppnRankingPartial", model.ToList());
        }

        [CustomAuthorize("Interview_CreateApplicationRanking")]
        public async Task<ActionResult> CreateApplicationRanking(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectPlan", new { id = "Create Ranking" });
            }

            RankingVM vm = new RankingVM
            {
                InterviewID = (int)id,
                ConfirmAction = false,
                RankingItemsCreated = false
            };

            var interview = db.Interviews.Find(id);

            if (interview == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Interview not found! Select a valid interview";
                return View(vm);
            }
                            
            //get ranking template
            var rankingTemplateID = interview.RankTemplateID;
            var vacID = interview.VacID;
            var interviewID = interview.InterviewID;

            if (rankingTemplateID == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There is no specified ranking template for the selected interview";
                return View(vm);
            }


            if (vacID == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There is no specified job for the selected interview";
                return View(vm);
            }

            //get the ranking items
            var rankItems = await (from m in db.RankingTemplateDetails
                            where m.RankTemplateID == rankingTemplateID
                            select m).ToListAsync();

            //get the list of applications scheduled for the interview
            var appnList = await (from m in db.InterviewSchedules
                               where m.InterviewID == id
                               select m).ToListAsync();
            //create the list of rankings
            //List<RankingTemplateDetailVM> lstRankItems = new List<RankingTemplateDetailVM>();

            //for each application check
            for (int i = 0; i < appnList.Count(); i++)
            {
                var appnID = appnList[i].AppnID;

                //check qualifications
                var appnQlfn = (from m in db.AppnQualfns
                                from n in rankItems
                               where n.RankingArea == "Qualification" && m.AppnID == appnID && m.Award == n.Specification
                               select n).ToList();

                for (int j = 0; j < appnQlfn.Count(); j++)
                {
                    AppnRanking appnRanking = new AppnRanking
                    {
                        AppnID = (int)appnID,
                        RankArea = appnQlfn[j].RankingArea,
                        InterviewID = interviewID,
                        Specification = appnQlfn[j].Specification,
                        Weight = appnQlfn[j].Weight,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.AppnRankings.Add(appnRanking);
                    await db.SaveChangesAsync();
                }

                //check for courses
                var appnCourse = await (from m in db.AppnInstns
                                  from c in db.AppnMajors
                                from n in rankItems
                                where m.InstnID == c.InstnID && n.RankingArea == "Course" && m.AppnID == appnID && c.Course == n.Specification
                                select n).ToListAsync();

                for (int j = 0; j < appnCourse.Count(); j++)
                {
                    AppnRanking appnRanking = new AppnRanking
                    {
                        AppnID = (int)appnID,
                        RankArea = appnCourse[j].RankingArea,
                        InterviewID = interviewID,
                        Specification = appnCourse[j].Specification,
                        Weight = appnCourse[j].Weight,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.AppnRankings.Add(appnRanking);
                    await db.SaveChangesAsync();
                }

                //check for majors
                var appnMajor = (from m in db.AppnInstns
                                from c in db.AppnMajors
                                from n in rankItems
                                where m.InstnID == c.InstnID && n.RankingArea == "Major" && m.AppnID == appnID && c.Major == n.Specification
                                select n).ToList();

                for (int j = 0; j < appnMajor.Count(); j++)
                {
                    AppnRanking appnRanking = new AppnRanking
                    {
                        AppnID = (int)appnID,
                        RankArea = appnMajor[j].RankingArea,
                        InterviewID = interviewID,
                        Specification = appnMajor[j].Specification,
                        Weight = appnMajor[j].Weight,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.AppnRankings.Add(appnRanking);
                    await db.SaveChangesAsync();
                }

                //check for experience
                var appnExp = (from m in db.vAppnShortlistings
                                from n in rankItems
                                where n.RankingArea == "Experience" && m.AppnID == appnID && m.SumOfExperience >= n.LowerSpec && m.SumOfExperience <= n.UpperSpec
                                select n).ToList();

                for (int j = 0; j < appnExp.Count(); j++)
                {
                    AppnRanking appnRanking = new AppnRanking
                    {
                        AppnID = (int)appnID,
                        RankArea = appnExp[j].RankingArea,
                        InterviewID = interviewID,
                        Specification = appnExp[j].Specification,
                        Weight = appnExp[j].Weight,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.AppnRankings.Add(appnRanking);
                    await db.SaveChangesAsync();
                }

                //check for age

                var appnAge = (from m in db.vAppnShortlistings
                               from n in rankItems
                               where n.RankingArea == "Age" && m.AppnID == appnID && m.Age >= n.LowerSpec && m.SumOfExperience <= n.UpperSpec
                               select n).ToList();

                for (int j = 0; j < appnAge.Count(); j++)
                {
                    AppnRanking appnRanking = new AppnRanking
                    {
                        AppnID = (int)appnID,
                        RankArea = appnAge[j].RankingArea,
                        InterviewID = interviewID,
                        Specification = appnAge[j].Specification,
                        Weight = appnAge[j].Weight,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.AppnRankings.Add(appnRanking);
                    await db.SaveChangesAsync();
                }

            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            vm.RankingItemsCreated = true;
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreateApplicationRanking(RankingVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.RankingItemsCreated)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No ranking items were created. Make sure there are scheduled appliants to rank and there are ranking criteria";
                    return View(vm);
                }

                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please check the Confirm Action box to continue";
                    return View(vm);
                }

                //create summary rankings
                var appnSum = await (from m in db.AppnRankings
                              where m.InterviewID == vm.InterviewID
                              group m by m.AppnID into rankGroup
                              select new 
                              {
                                  AppnID = rankGroup.Key,
                                  TotalWeight = rankGroup.Sum(p => p.Weight)
                              }).ToListAsync();

                appnSum = (from m in appnSum
                           orderby m.TotalWeight descending
                           select m).ToList();
                int position = 0;

                for (int i = 0; i < appnSum.Count(); i++)
                {
                    if (i == 0)
                    {
                        position = 1;
                    }
                    else
                    {
                        if (appnSum[i].TotalWeight > appnSum[i - 1].TotalWeight)
                        {
                            position++;

                        }
                    }

                    AppnSummaryRanking appnSumRank = new AppnSummaryRanking
                    {
                        InterviewID = vm.InterviewID,
                        AppnID = appnSum[i].AppnID,
                        TotalWeight = appnSum[i].TotalWeight,
                        Rank = position,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };

                    db.AppnSummaryRankings.Add(appnSumRank);
                    await db.SaveChangesAsync();

                }

                return RedirectToAction("ApplicationRanking", new { id = vm.InterviewID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);

        }


        #endregion Application Ranking

        #region Helpers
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
        /// <summary>
        /// Ranks results of an interview plan
        /// </summary>
        /// <param name="interviewID"></param>

        public bool RankResults(int interviewID)
        {
            var model = (from m in db.AggregateScores
                        from n in db.InterviewSchedules
                        where m.ScheduleID == n.ScheduleID && n.InterviewID == interviewID
                        orderby m.AverageScore descending
                        select m).ToList();

            int pos = 0;
            decimal oldScore = 0;
            string errorMessage = "";
            bool bResult = true;
            int selection = ORSDataProvider.GetInterviewSelection(interviewID);
            int selected = 1;

            for (int i = 0; i < model.Count(); i++)
            {
                if (pos == 0)
                {
                    pos++;
                    oldScore = (decimal)model[i].AverageScore;
                }
                else
                {
                    if (oldScore > model[i].AverageScore)
                    {
                        pos++;
                        oldScore = (decimal)model[i].AverageScore;

                    }

                }

                model[i].Ranking = pos;

                if (selection > 0)  //if the interview selected number is greater than 0
                {
                    if (selected <= selection)
                    {
                        model[i].Assessment = "Pass";
                    }
                    else
                    {
                        model[i].Assessment = "Fail";
                    }
                    selected++;
                    
                }

                db.Entry(model[i]).State = EntityState.Modified;

                try
                {
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    bResult = false;
                    errorMessage = e.Message;
                }
            }
            return bResult;
        }
        #endregion Helpers


    }
}
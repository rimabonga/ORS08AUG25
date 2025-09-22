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
    public class VacController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        #region Requests
        [CustomAuthorize("Vac_OrgRequests")]
        public async Task<ActionResult> OrgRequests(string org)
        {
            if (org == null)
            {
                string userName = (string)Session["CurrentUser"];
                var model = await (from m in db.wzUsers
                              where m.UserName == userName
                              select m).ToListAsync();
                if (model.Count() == 0)
                {
                    return HttpNotFound();
                }

                org = model[0].Organization;

            }
            

            ViewBag.Organization = org;

            return View();

        }

        [CustomAuthorize("Vac_MyRequests")]
        public ActionResult MyRequests()
        {


            return View();

        }

        /// <summary>
        /// Verifies request and fires notification
        /// </summary>
        /// <param name="id">RequestID</param>
        /// <returns></returns>
        [CustomAuthorize("Vac_VerifyRequest")]
        public async Task<ActionResult> VerifyRequest(int id)
        {
            Request request = await db.Requests.FindAsync(id);
            if (request == null)
            {
                return HttpNotFound();
            }
            if (request.Verified != null)
            {
                if ((bool)request.Verified)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The request is already verified";
                }
            }
            

            VerifyRequestVM vm = new VerifyRequestVM
            {
                RequestID = request.RequestID,
                DepartmentName = ORSDataProvider.GetDepartmentName( request.DepartmentCode),
                RequestorID = (int)request.RequestorID,
                Verified = false,
                PositionCode = request.PositionCode,
                PositionName = request.PositionName,
                VacantPositions = (int)request.VacantPositions
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> VerifyRequest(VerifyRequestVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                var curUser = (string)Session["CurrentUser"];
                Request request = await db.Requests.FindAsync(vm.RequestID);

                if (request == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "oops! The request could not be found. It might have been deleted by another user";
                    return View(vm);
                }
                
                if (request.CreatedBy == curUser)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The verifier cannot be the same as the creator of the request";
                    return View(vm);
                }

                if (request.RequestorID != SecurityDataProvider.GetUserID(curUser))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "You have no permission to verify this request";
                    return View(vm);
                }
                

                request.Verified = vm.Verified;
                request.VerifiedBy = curUser;
                request.VerifyDate = DateTime.Now;
                request.LastUpdateDate = DateTime.Now;
                request.LastUpdatedBy = curUser;

                db.Entry(request).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + request.RequestID + " verified", "Vacancy Request", (string)Session["CurrentUser"]);

                //send a notification to the Recruiters group
                List<RoleMemberVM> lst = (List<RoleMemberVM>)ORSDataProvider.GetRoleMembers("Recruiter");

                for (int i=0; i<lst.Count; i++)
                {
                    RoleMemberVM roleMember = lst[i];

                    Notification notify = new Notification
                    {
                        UserID = roleMember.UserID,
                        Username = roleMember.UserName,
                        Message = "You have a request to process. Check the requests",
                        MessageType = "Request",
                        NotificationDate = DateTime.Now,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        Subject = "Request",
                        ReadStatus = false,
                        Status = "Active"
                    };

                    db.Notifications.Add(notify);
                    await db.SaveChangesAsync();
                }

                return RedirectToAction("ViewRequests");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Vac_ViewRequests")]
        public ActionResult ViewRequests()
        {

            return View();
        }

        [CustomAuthorize("Vac_CreateRequest")]
        public ActionResult CreateRequest()
        {
            string userName = (string)Session["CurrentUser"];
            if (Session["CurrentUser"] == null)
            {
                return HttpNotFound();
            }
            RequestVM vm = new RequestVM
            {
                RequestorName = ORSDataProvider.GetUserName(userName),
                DepartmentCode = ORSDataProvider.GetUserOrganization(userName)
                
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CreateRequest(RequestVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm) //refresh page
                {
                    if (vm.NewDepartment != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Departments",
                            LOVCode = vm.NewDepartment,
                            LOVDescription = vm.NewDepartment,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.DepartmentCode = vm.NewDepartment;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    if (vm.NewJob != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Jobs",
                            LOVCode = vm.NewJob,
                            LOVDescription = vm.NewJob,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.Job = vm.NewJob;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    if (vm.NewPosition != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Positions",
                            LOVCode = vm.NewPosition,
                            LOVDescription = vm.NewPosition,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.PositionName = vm.NewPosition;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    if (vm.NewReportingTo != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Positions",
                            LOVCode = vm.NewReportingTo,
                            LOVDescription = vm.NewReportingTo,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.ReportingTo = vm.NewReportingTo;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    return View(vm);
                }

                if (vm.RequestorName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The requestor is required!";
                    return View(vm);
                }
                //validation
                if (vm.DepartmentCode == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The department is required";
                    return View(vm);
                }

                if (vm.Job == null || vm.PositionName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The job and position are required";
                    return View(vm);
                }



                Request request = new Request
                {
                    DepartmentCode = vm.DepartmentCode,
                    RequestorID = vm.RequestorID,
                    RequestorName = vm.RequestorName,
                    RequestDate = DateTime.Now,
                    DateRequired = vm.DateRequired,
                    PositionCode = vm.PositionCode,
                    PositionName = vm.PositionName,
                    VacantPositions = vm.VacantPositions,
                    Job = vm.Job,
                    Comments = vm.Comments,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    MinAge = vm.MinAge,
                    MaxAge = vm.MaxAge,
                    MinExperience = vm.MinExperience,
                    MinQualfn = vm.MinQualfn,
                    ProfQualfn = vm.ProfQualfn,
                    ReportingTo = vm.ReportingTo,
                    Supervises = vm.Supervises,
                    Responsibilities = vm.Responsibilities,
                    ExpectedOutputs = vm.ExpectedOutputs,
                    EmploymentTerms = vm.EmploymentTerms
                   
                };

                db.Requests.Add(request);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Request for position " + vm.PositionName + " created", "Vacancy Request", (string)Session["CurrentUser"]);

                return RedirectToAction("ViewRequests");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);

        }

        [CustomAuthorize("Vac_EditRequest")]
        public async Task<ActionResult> EditRequest(int id)
        {
            Request request = await db.Requests.FindAsync(id);

            if (request == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "The request could not be found";
                return HttpNotFound();
            }

            RequestVM vm = new RequestVM
            {
                RequestID = request.RequestID,
                DepartmentCode = request.DepartmentCode,
                RequestorID = (int)request.RequestorID,
                RequestorName = request.RequestorName,
                RequestDate = DateTime.Now,
                DateRequired = request.DateRequired,
                PositionCode = request.PositionCode,
                PositionName = request.PositionName,
                VacantPositions = request.VacantPositions,
                Job = request.Job,
                Comments = request.Comments,
                MinAge = request.MinAge,
                MaxAge = request.MaxAge,
                MinExperience = request.MinExperience,
                MinQualfn = request.MinQualfn,
                ProfQualfn = request.ProfQualfn,
                ReportingTo = request.ReportingTo,
                Supervises = request.Supervises,
                Responsibilities = request.Responsibilities,
                ExpectedOutputs = request.ExpectedOutputs,
                EmploymentTerms = request.EmploymentTerms
            };


            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> EditRequest(RequestVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm) //refresh page
                {
                    if (vm.NewDepartment != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Departments",
                            LOVCode = vm.NewDepartment,
                            LOVDescription = vm.NewDepartment,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.DepartmentCode = vm.NewDepartment;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    if (vm.NewJob != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Jobs",
                            LOVCode = vm.NewJob,
                            LOVDescription = vm.NewJob,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.Job = vm.NewJob;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    if (vm.NewPosition != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Positions",
                            LOVCode = vm.NewPosition,
                            LOVDescription = vm.NewPosition,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.PositionName = vm.NewPosition;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    if (vm.NewReportingTo != null)
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Positions",
                            LOVCode = vm.NewReportingTo,
                            LOVDescription = vm.NewReportingTo,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.ReportingTo = vm.NewReportingTo;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    return View(vm);
                }
                //validation
                if (vm.RequestorName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The requestor is required!";
                    return View(vm);
                }
                if (vm.DepartmentCode == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The department is required";
                    return View(vm);
                }

                if (vm.Job == null || vm.PositionName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The job and position are required";
                    return View(vm);
                }

                Request request = await db.Requests.FindAsync(vm.RequestID);

                if (request == null)
                {
                    return HttpNotFound();
                }

                request.DepartmentCode = vm.DepartmentCode;
                request.RequestorID = vm.RequestorID;
                request.RequestorName = vm.RequestorName;
                request.DateRequired = vm.DateRequired;
                request.PositionCode = vm.PositionCode;
                request.PositionName = vm.PositionName;
                request.Job = vm.Job;
                request.VacantPositions = vm.VacantPositions;
                request.Comments = vm.Comments;
                request.LastUpdateDate = DateTime.Now;
                request.LastUpdatedBy = (string)Session["CurrentUser"];
                request.MinAge = vm.MinAge;
                request.MaxAge = vm.MaxAge;
                request.MinExperience = vm.MinExperience;
                request.MinQualfn = vm.MinQualfn;
                request.ProfQualfn = vm.ProfQualfn;
                request.ReportingTo = vm.ReportingTo;
                request.Supervises = vm.Supervises;
                request.Responsibilities = vm.Responsibilities;
                request.ExpectedOutputs = vm.ExpectedOutputs;
                request.EmploymentTerms = vm.EmploymentTerms;

                db.Entry(request).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy request for position " + vm.PositionName + " modified", "Vacancy Request", (string)Session["CurrentUser"]);

                return RedirectToAction("ViewRequests");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
                
            }


            return View(vm);
        }

        [ValidateInput(false)]
        public ActionResult gvRequestPartial()
        {
            var model = db.Requests;
            return PartialView("_gvRequestPartial", model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvOrgRequestPartial(string id)
        {

            var model = from m in db.Requests
                        from n in (from x in db.ListOfValues
                                   where x.LOVType == "Departments"
                                   select x)
                        where m.DepartmentCode == id && m.DepartmentCode == n.LOVCode 
                        select new {
                            m.RequestID,
                            m.RequestorID,
                            m.RequestorName,
                            m.PositionCode,
                            m.PositionName,
                            m.Job,
                            m.VacantPositions,
                            m.RequestDate,
                            m.DateRequired,
                            m.Comments,
                            m.DepartmentCode,
                            DepartmentName = n.LOVDescription
                        };
            return PartialView("_gvOrgRequestPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvMyRequestPartial()
        {
            string userName = (string)Session["CurrentUser"];

            var model = from m in db.Requests
                        from n in (from x in db.ListOfValues
                                   where x.LOVType == "Departments"
                                   select x)
                        where m.CreatedBy == userName && m.DepartmentCode == n.LOVCode
                        select new
                        {
                            m.RequestID,
                            m.RequestorID,
                            m.RequestorName,
                            m.PositionCode,
                            m.PositionName,
                            m.Job,
                            m.VacantPositions,
                            m.RequestDate,
                            m.DateRequired,
                            m.Comments,
                            m.DepartmentCode,
                            DepartmentName = n.LOVDescription
                        };

            return PartialView("_gvMyRequestPartial", model.ToList());
        }



        [HttpPost, ValidateInput(false)]
        public ActionResult gvRequestPartialDelete(System.Int32 requestID)
        {
            var model = db.Requests;
            if (requestID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.RequestID == requestID);
                    if (item != null)
                    {

                        
                        model.Remove(item);
                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvRequestPartial", model.ToList());
        }

        #endregion Requests



        #region Vacancy Listing
        /// <summary>
        /// Changes the target audience of a published vacancy
        /// </summary>
        /// <param name="iv">Vac ID</param>
        /// <returns></returns>
        public async Task<ActionResult> ChangeTarget(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
            {
                return HttpNotFound();
            }


            ChangeTargetVacVM vm = new ChangeTargetVacVM
            {
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                Description = vac.Description,
                TargetAudience = vac.TargetAudience
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeTarget(ChangeTargetVacVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please confirm to proceed!";
                    return View(vm);
                }

                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac == null)
                {
                    return HttpNotFound();
                };

                vac.TargetAudience = vm.TargetAudience;
                vac.LastUpdateDate = DateTime.Now;
                vac.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(vac).State = EntityState.Modified;
                try
                {
                    await db.SaveChangesAsync();
                    return RedirectToAction("Details", new { id = vm.VacID });
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! Error " + e.Message;
                    return View(vm);
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }
            return View(vm);
        }

        // GET: Vac
        [CustomAuthorize("Vac_Index")]
        public ActionResult Index()
        {
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "Vac_Index", (string)Session["CurrentUser"]);


            return View();
        }

        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvVacListPartial()
        {

            var appnNos = from m in db.Appns
                          group m by m.VacID into appGrp
                          select new
                          {
                              VacID = appGrp.Key,
                              NumberOfAppns = appGrp.Count()
                          };


            var model = from m in db.Vacs
                        from n in appnNos
                        .Where(o => m.VacID == o.VacID)
                        .DefaultIfEmpty()
                        select new
                        {
                            m.VacID,
                            m.VacRef,
                            m.Description,
                            m.Grade,
                            m.ReportingTo,
                            m.AvailableSlots,
                            m.TargetAudience,
                            m.SalaryScale,
                            m.MinimumAge,
                            m.MaximumAge,
                            m.MinimumWorkExperience,
                            m.Status,
                            m.CurrentProcessOwner,
                            m.Purpose,
                            m.DutyStation,
                            m.PublishDate,
                            m.EndDate,
                            NumberOfAppns = n == null ? 0 : n.NumberOfAppns
                        };
           
            return PartialView("_gvVacListPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvVacListPartialDelete(System.Int32 VacID)
        {
            var model = db.Vacs;
            if (VacID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.VacID == VacID);
                    if (item != null)
                    {

                        //check the status before adding
                        if (ORSDataProvider.GetVacancyStatus(item.VacID) != "Incomplete")
                        {
                            ErrorVM e = new ErrorVM
                            {

                                ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                                LinkText1 = "Home",
                                ActionName1 = "Index",
                                ControllerName1 = "Home",
                                ObjectRouteValues1 = new { },
                                LinkText2 = "Back",
                                ActionName2 = "Index",
                                ControllerName2 = "Vac",
                                ObjectRouteValues2 = new { },
                                Prompt = "The operation is aborted",
                                Title = "Vacancy Edit Error",
                                ErrorID = 1

                            };
                            TempData["ErrorObject"] = e;
                            return RedirectToAction("ShowError", "Error", new { });
                        }
                        model.Remove(item);
                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvVacListPartial", model.ToList());
        }

        #endregion Vacancy Listing

        #region Vacancy
        [CustomAuthorize("Vac_CopyVacancy")]
        public async Task<ActionResult> CopyVacancy(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.OldVacID = id;
            ViewBag.VacID = 0;

            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "The specified vacancy was not found";
                return View();
            }

            Vac newVac = new Vac
            {
                AdditionalInfo = vac.AdditionalInfo,
                Administrator = vac.Administrator,
                AutoFilterOnAge = vac.AutoFilterOnAge,
                AutoFilterOnCompetence = vac.AutoFilterOnCompetence,
                AutoFilterOnCourses = vac.AutoFilterOnCourses,
                AutoFilterOnExperience = vac.AutoFilterOnExperience,
                AutoFilterOnMajors = vac.AutoFilterOnMajors,
                AutoFilterOnQualification = vac.AutoFilterOnQualification,
                AvailableSlots = vac.AvailableSlots,
                MaximumAge = vac.MaximumAge,
                TargetAudience = vac.TargetAudience,
                MinimumAge = vac.MinimumAge,
                FirstApprover = vac.FirstApprover,
                SecondApprover = vac.SecondApprover,
                ThirdApprover = vac.ThirdApprover,
                Description = vac.Description,
                Duties = vac.Duties,
                DutyStation = vac.DutyStation,
                EmploymentTerms = vac.EmploymentTerms,
                ExpectedOutputs = vac.ExpectedOutputs,
                MinimumWorkExperience = vac.MinimumWorkExperience,
                Grade = vac.Grade,
                Purpose = vac.Purpose,
                ReportingTo = vac.ReportingTo,
                RoleType = vac.RoleType,
                SupervisedRoles = vac.SupervisedRoles,
                Responsibilities = vac.Responsibilities,
                SalaryScale = vac.SalaryScale,
                VacRef = vac.VacRef,
                ValidityPeriod = vac.ValidityPeriod,
                CreateDate = DateTime.Now,
                CreatedBy = (string)Session["CurrentUser"]
                
            };

            try
            {
                db.Vacs.Add(newVac);
                await db.SaveChangesAsync();
                int vacID = newVac.VacID;

                if (vacID != 0)
                {
                    ViewBag.VacID = vacID;
                    
                    //Vac courses
                    var vacMajor = (from m in db.VacMajors
                                   where m.VacID == id
                                   select m).ToList();
                    for (int i = 0; i < vacMajor.Count(); i++)
                    {
                        VacMajor n = new VacMajor
                        {
                            Course = vacMajor[i].Course,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"],
                            Major = vacMajor[i].Major,
                            MajorPriority = vacMajor[i].MajorPriority,
                            VacID = vacID
                        };

                        try
                        {
                            db.VacMajors.Add(n);
                            await db.SaveChangesAsync();
                        }
                        catch
                        {
                            continue;
                        }
                    }


                    //Vac qualifications
                    var vacQualfn = (from m in db.VacQualfns
                                    where m.VacID == id
                                    select m).ToList();
                    for (int i = 0; i < vacQualfn.Count(); i++)
                    {
                        VacQualfn n = new VacQualfn
                        {
                            AcademicLevel = vacQualfn[i].AcademicLevel,
                            VacID = vacID,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"],
                            QualfnClass = vacQualfn[i].QualfnClass,
                            QualfnPriority = vacQualfn[i].QualfnPriority
                            
                        };

                        try
                        {
                            db.VacQualfns.Add(n);
                            await db.SaveChangesAsync();
                        }
                        catch
                        {
                            continue;
                        }
                    }



                    //Vac Prof Qulfn

                    var vacProfQualfn = (from m in db.VacProfQualfns
                                         where m.VacID == id
                                     select m).ToList();
                    for (int i = 0; i < vacProfQualfn.Count(); i++)
                    {
                        VacProfQualfn n = new VacProfQualfn
                        {
                            VacID = vacID,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"],
                            ProfessionalCourse = vacProfQualfn[i].ProfessionalCourse,
                            Priority = vacProfQualfn[i].Priority

                        };

                        try
                        {
                            db.VacProfQualfns.Add(n);
                            await db.SaveChangesAsync();
                        }
                        catch
                        {
                            continue;
                        }
                    }

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "The vacancy was successfully copied";

                }
                else
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There was an error creating the new vacancy";
                }
                
            }
            catch (Exception e)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "The vacancy could not be created. Error: " + e.Message;
            }

            return View();
        }

        /// <summary>
        /// Select vacancy to take further action
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //GET: SelectVacancy
       //[CustomAuthorize("Vac_SelectVacancy")]
        public ActionResult SelectVacancy(string id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.SelectedAction = id;

            SelectVacVM vm = new SelectVacVM
            {
                SelectedAction = id
            };
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SelectVacancy(SelectVacVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SelectedAction == null)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Please select an action to continue!";
                    return View(vm);
                }

                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Please select a vacancy to continue!";
                    return View(vm);
                }

                switch (vm.SelectedAction)
                {
                    case "Edit":
                        return RedirectToAction("Edit", new { id = vm.VacID });
                        
                    case "Submit":
                        return RedirectToAction("SubmitVacancy", new { id = vm.VacID });
                    case "Details":
                        return RedirectToAction("JobDetails", new { id = vm.VacID });
                        
                    case "Approve":
                        return RedirectToAction("VacancyApproval", new { id = vm.VacID });
                        
                    case "Publish":
                        return RedirectToAction("PublishVacancy", new { id = vm.VacID });
                    case "Cancel":
                        return RedirectToAction("CancelVacancy", new { id = vm.VacID });
                    case "Withdraw":
                        return RedirectToAction("WithdrawVacancy", new { id = vm.VacID });
                    case "Extend":
                        return RedirectToAction("ExtendVacancy", new { id = vm.VacID });
                    case "CreateOffer":
                        return RedirectToAction("Create", "Offer", new { id = vm.VacID });
                    case "EditOffer":
                        return RedirectToAction("Edit", "Offer", new { id = vm.VacID });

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


        /// <summary>
        /// Cancel a vacancy
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //GET: SelectVacancy
        [CustomAuthorize("Vac_CancelVacancy")]
        public async Task<ActionResult> CancelVacancy(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Cancel" });
            }
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            Vac vac = await db.Vacs.FindAsync((int)id);
            if (vac == null)
            {
                return HttpNotFound();
            }

            
            SelectVacVM vm = new SelectVacVM
            {
                VacID = (int)id,
                SelectedAction = "Cancel",
                ConfirmAction = false
            };
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> CancelVacancy(SelectVacVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SelectedAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select an action to continue!";
                    return View(vm);
                }

                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select a vacancy to continue!";
                    return View(vm);
                }

                
                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! You didn't confirm the action!";
                    return View(vm);
                }

                //change the status of the vacancy to 'Canceled'
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac != null)
                {
                    if (vac.Status == "In Process" || vac.Status == "Approved" || vac.Status == "Future Published")
                    {
                        vac.Status = "Canceled";
                        vac.LastUpdateDate = DateTime.Now;
                        vac.LastUpdatedBy = (string)Session["CurrentUser"];

                        db.Entry(vac).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " canceled", "Vacancy", (string)Session["CurrentUser"]);
                        return RedirectToAction("Details",new { id = vac.VacID});
                    }
                    else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The selected action is not allowed for this vacancy!";
                        return View(vm);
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


        /// <summary>
        /// Withdraw a vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        //GET: SelectVacancy
        [CustomAuthorize("Vac_WithdrawVacancy")]
        public async Task<ActionResult> WithdrawVacancy(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Withdraw" });
            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            Vac vac = await db.Vacs.FindAsync((int)id);
            if (vac == null)
            {
                return HttpNotFound();
            }

            SelectVacVM vm = new SelectVacVM
            {
                VacID = (int)id,
                SelectedAction = "Withdraw",
                ConfirmAction = false,
                VacRef = vac.VacRef,
                Description = vac.Description
            };
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> WithdrawVacancy(SelectVacVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SelectedAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select an action to continue!";
                    return View(vm);
                }

                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select a vacancy to continue!";
                    return View(vm);
                }


                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! You didn't confirm the action!";
                    return View(vm);
                }

                //change the status of the vacancy to 'Withdrawn'
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac != null)
                {
                    if (vac.Status == "Published" || vac.Status == "Future Published")
                    {
                        vac.Status = "Withdrawn";
                        vac.LastUpdateDate = DateTime.Now;
                        vac.LastUpdatedBy = (string)Session["CurrentUser"];

                        db.Entry(vac).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " withdrawn", "Vacancy", (string)Session["CurrentUser"]);

                        //notify applicants
                        var model = (from m in db.Appns
                                     where m.VacID == vac.VacID
                                     select m).ToList();
                        string msg = "Please note that the vacancy '" + vac.Description + "' Ref: (" + vac.VacRef + ") has been withdrawn. Your application for this vacancy has been cancelled";
                        for (int i = 0; i < model.Count(); i++)
                        {
                            //cancel the application
                            model[0].Status = "Cancelled";
                            db.Entry(model[0]).State = EntityState.Modified;

                            //create a notification
                            Notification n = new Notification
                            {
                                Username = model[0].Email,
                                Message = msg,
                                MessageType = "Applications",
                                NotificationDate = DateTime.Now,
                                Subject = "Vacancy withdrawal",
                                CreateDate = DateTime.Now,
                                CreatedBy = (string)Session["CurrentUser"],
                                Status = "Active"

                            };

                            db.Notifications.Add(n);
                            try
                            {
                                await db.SaveChangesAsync();
                            }
                            catch
                            {
                                continue;
                            }
                            
                        }


                    }
                    else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The selected action is not allowed for this vacancy!";
                        return View(vm);
                    }
                }
                return RedirectToAction("Details", new { id = vac.VacID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }


        /// <summary>
        /// Extend a published vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        //GET: SelectVacancy
        [CustomAuthorize("Vac_ExtendVacancy")]
        public async Task<ActionResult> ExtendVacancy(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Extend" });
            }
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            Vac vac = await db.Vacs.FirstOrDefaultAsync(it => it.VacID == (int)id && it.Status == "Published");
            if (vac == null)
            {
                return HttpNotFound();
            }

            ExtendVacVM vm = new ExtendVacVM
            {
                VacID = (int)id,
                SelectedAction = "Extend",
                PublishDate = (DateTime)vac.PublishDate,
                Duration = (int)vac.ValidityPeriod,
                ConfirmAction = false,
                VacRef = vac.VacRef,
                Description = vac.Description,
                EndDate = (DateTime)vac.EndDate

            };
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<ActionResult> ExtendVacancy(ExtendVacVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.SelectedAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select an action to continue!";
                    return View(vm);
                }

                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please select a vacancy to continue!";
                    return View(vm);
                }


                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! You didn't confirm the action!";
                    return View(vm);
                }

                //change the status of the vacancy to 'Withdrawn'
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac != null)
                {
                    if (vac.Status == "Published")
                    {
                        vac.ValidityPeriod = vm.Duration;
                        //vac.EndDate = DateTime.Now.AddDays((double)vm.Duration);
                        //vac.EndDate = ((DateTime)vac.PublishDate).AddDays((double)vm.Duration);
                        vac.EndDate = ORSDataProvider.CalculateEndDate((DateTime)vac.PublishDate, vm.Duration);
                        vac.LastUpdateDate = DateTime.Now;
                        vac.LastUpdatedBy = (string)Session["CurrentUser"];

                        db.Entry(vac).State = EntityState.Modified;
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " published", "Vacancy", (string)Session["CurrentUser"]);

                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The selected action is not allowed for this vacancy!";
                        return View(vm);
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
        // GET: Vac/Create

        [CustomAuthorize("Vac_Create")]
        public ActionResult Create()
        {
            VacCreateVM vm = new VacCreateVM();

            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "Vac_Create", (string)Session["CurrentUser"]);

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Vac/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(VacCreateVM vac)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vac.SubmitForm)
                {
                    //check where to copy from
                    if (vac.CopyFromRequest)
                    {
                        Request req = await db.Requests.FindAsync(vac.CopyRequestID);
                        vac.Description = req.PositionName;
                        vac.Purpose = req.Job;
                        vac.MinimumAge = req.MinAge;
                        vac.MaximumAge = req.MaxAge;
                        vac.MinimumWorkExperience = req.MinExperience;
                        vac.ReportingTo = req.ReportingTo;
                        vac.Responsibilities = req.Responsibilities;
                        vac.ExpectedOutputs = req.ExpectedOutputs;
                        vac.EmploymentTerms = req.EmploymentTerms;
                        vac.SupervisedRoles = req.Supervises;
                        vac.CopyFromVacancy = false;

                        return View(vac);

                    }
                    else if (vac.CopyFromVacancy)
                    {
                        Vac req = await db.Vacs.FindAsync(vac.CopyVacID);
                        vac.Description = req.Description;
                        vac.Purpose = req.Purpose;
                        vac.MinimumAge = req.MinimumAge;
                        vac.MaximumAge = req.MaximumAge;
                        vac.MinimumWorkExperience = req.MinimumWorkExperience;
                        vac.ReportingTo = req.ReportingTo;
                        vac.Responsibilities = req.Responsibilities;
                        vac.ExpectedOutputs = req.ExpectedOutputs;
                        vac.EmploymentTerms = req.EmploymentTerms;
                        vac.SupervisedRoles = req.SupervisedRoles;
                        vac.RoleType = req.RoleType;
                        vac.SalaryRange = req.SalaryRange;
                        vac.SalaryScale = req.SalaryScale;
                        vac.TargetAudience = req.TargetAudience;
                        vac.Grade = req.Grade;
                        vac.CopyFromRequest = false;

                        return View(vac);
                    }
                    

                }
                if (vac.VacRef == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Enter a reference for the vacancy to continue";
                    return View(vac);
                }

                Vac model = new Vac
                {
                    VacRef = vac.VacRef,
                    Description = vac.Description,
                    Purpose = vac.Purpose,
                    Grade = vac.Grade,
                    ReportingTo = vac.ReportingTo,
                    TargetAudience = vac.TargetAudience,
                    DutyStation = vac.DutyStation,
                    SalaryScale = vac.SalaryScale,
                    SalaryRange = vac.SalaryRange,   
                    MinimumAge = vac.MinimumAge,
                    MaximumAge = vac.MaximumAge,
                    MinimumWorkExperience = vac.MinimumWorkExperience,
                    PublishDate = vac.PublishDate,
                    ValidityPeriod = vac.ValidityPeriod,
                    AvailableSlots = vac.AvailableSlots,
                    AdditionalInfo = vac.AdditionalInfo,
                    AutoFilterOnAge = vac.AutoFilterOnAge,
                    AutoFilterOnExperience = vac.AutoFilterOnExperience,
                    AutoFilterOnCourses = vac.AutoFilterOnCourses,
                    AutoFilterOnQualification = vac.AutoFilterOnQualification,
                    AutoFilterOnCompetence = vac.AutoFilterOnCompetence,
                    AutoFilterOnMajors = vac.AutoFilterOnMajors,
                    Duties = vac.Duties,
                    Responsibilities = vac.Responsibilities,
                    ExpectedOutputs = vac.ExpectedOutputs,
                    EmploymentTerms = vac.EmploymentTerms,
                    Administrator = vac.Administrator,
                    RoleType = vac.RoleType,
                    SupervisedRoles = vac.SupervisedRoles,
                    
                    Status = "Incomplete",
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                //compute end date
                if ((model.PublishDate != null) && (model.ValidityPeriod != null))
                {
                    //model.EndDate = ((DateTime)model.PublishDate).AddDays((double)model.ValidityPeriod);
                    model.EndDate = ORSDataProvider.CalculateEndDate((DateTime)model.PublishDate, (double)model.ValidityPeriod);
                }
                        
                db.Vacs.Add(model);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " added", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vac);
        }

        /// <summary>
        /// Edit a vacancy when status = 'Incomplete'
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>

        // GET: Vac/Edit/1
        [CustomAuthorize("Vac_Edit")]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Edit" });
            }
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Page access", "Vac_Edit", (string)Session["CurrentUser"]);


            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();

            if (vac.Status != "Incomplete") //show error
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1,
                    ShowButton1 = true,
                    ShowButton2 = true

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            VacCreateVM vm = new VacCreateVM
            {
                AdditionalInfo = vac.AdditionalInfo,
                AvailableSlots = vac.AvailableSlots,
                MaximumAge = vac.MaximumAge,
                MinimumAge = vac.MinimumAge,
                TargetAudience = vac.TargetAudience,
                Description = vac.Description,
                Duties = vac.Duties,
                ReportingTo = vac.ReportingTo,
                Responsibilities = vac.Responsibilities,
                DutyStation = vac.DutyStation,
                ExpectedOutputs = vac.ExpectedOutputs,
                Grade = vac.Grade,
                MinimumWorkExperience = vac.MinimumWorkExperience,
                PublishDate = vac.PublishDate,
                Purpose = vac.Purpose,
                SalaryRange = vac.SalaryRange,
                SalaryScale = vac.SalaryScale,
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                ValidityPeriod = vac.ValidityPeriod,
                AutoFilterOnAge = vac.AutoFilterOnAge,
                AutoFilterOnExperience = vac.AutoFilterOnExperience,
                AutoFilterOnCourses = vac.AutoFilterOnCourses,
                AutoFilterOnQualification = vac.AutoFilterOnQualification,
                AutoFilterOnCompetence = vac.AutoFilterOnCompetence,
                AutoFilterOnMajors = vac.AutoFilterOnMajors,
                EmploymentTerms = vac.EmploymentTerms,
                Administrator = vac.Administrator,
                RoleType = vac.RoleType,
                SupervisedRoles = vac.SupervisedRoles
                

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Vac/Edit/1
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(VacCreateVM vac)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {


                Vac model = await db.Vacs.FindAsync(vac.VacID);

                if (model == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The vacancy could not be find";
                    return View(vac);
                }
                    //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

                if (model != null)
                {
                    model.VacRef = vac.VacRef;
                    model.Description = vac.Description;
                    model.Purpose = vac.Purpose;
                    model.Grade = vac.Grade;
                    model.ReportingTo = vac.ReportingTo;
                    model.TargetAudience = vac.TargetAudience;
                    model.DutyStation = vac.DutyStation;
                    model.SalaryScale = vac.SalaryScale;
                    model.SalaryRange = vac.SalaryRange;
                    model.Responsibilities = vac.Responsibilities;
                    model.MinimumAge = vac.MinimumAge;
                    model.MaximumAge = vac.MaximumAge;
                    model.MinimumWorkExperience = vac.MinimumWorkExperience;
                    model.PublishDate = vac.PublishDate;
                    model.ValidityPeriod = vac.ValidityPeriod;
                    model.AvailableSlots = vac.AvailableSlots;
                    model.AdditionalInfo = vac.AdditionalInfo;
                    model.ExpectedOutputs = vac.ExpectedOutputs;

                    model.AutoFilterOnAge = vac.AutoFilterOnAge;
                    model.AutoFilterOnExperience = vac.AutoFilterOnExperience;
                    model.AutoFilterOnCourses = vac.AutoFilterOnCourses;
                    model.AutoFilterOnQualification = vac.AutoFilterOnQualification;
                    model.AutoFilterOnCompetence = vac.AutoFilterOnCompetence;
                    model.AutoFilterOnMajors = vac.AutoFilterOnMajors;

                    model.Status = "Incomplete";
                    model.LastUpdateDate = DateTime.Now;
                    model.LastUpdatedBy = (string)Session["CurrentUser"];

                    model.Administrator = vac.Administrator;
                    model.SupervisedRoles = vac.SupervisedRoles;
                    model.RoleType = vac.RoleType;
                    model.EmploymentTerms = vac.EmploymentTerms;

                };

                //compute end date
                if ((model.PublishDate != null) && (model.ValidityPeriod != null))
                {
                    //model.EndDate = ((DateTime)model.PublishDate).AddDays((double)model.ValidityPeriod);
                    model.EndDate = ORSDataProvider.CalculateEndDate((DateTime)model.PublishDate, (double)model.ValidityPeriod);
                }

                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " modified", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Details", new { id = model.VacID});
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            return View(vac);
        }

        /// <summary>
        /// Vacancy details available to recruiter but not to candidates
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        [CustomAuthorize("Vac_Details")]
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Details" });
            }

            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();
            string userName = (string)Session["CurrentUser"];


            VacVM vm = new VacVM
            {
                AdditionalInfo = vac.AdditionalInfo,
                AvailableSlots = vac.AvailableSlots,
                MaximumAge = vac.MaximumAge,
                MinimumAge = vac.MinimumAge,
                TargetAudience = vac.TargetAudience,
                Description = vac.Description,
                Duties = vac.Duties,
                ReportingTo = vac.ReportingTo,
                Responsibilities = vac.Responsibilities,
                DutyStation = vac.DutyStation,
                ExpectedOutputs = vac.ExpectedOutputs,
                Grade = vac.Grade,
                MinimumWorkExperience = vac.MinimumWorkExperience,
                PublishDate = vac.PublishDate,
                Purpose = vac.Purpose,
                SalaryRange = vac.SalaryRange,
                SalaryScale = vac.SalaryScale,
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                ValidityPeriod = vac.ValidityPeriod,
                EndDate = vac.EndDate,
                FirstApprover = vac.FirstApprover,
                FirstApproverComments = vac.FirstApproverComments,
                SecondApprover = vac.SecondApprover,
                SecondApproverComments = vac.SecondApproverComments,
                ThirdApprover = vac.ThirdApprover,
                ThirdApproverComments = vac.ThirdApproverComments,
                Status = vac.Status,
                CurrentProcessOwner = vac.CurrentProcessOwner,
                AutoFilterOnAge = vac.AutoFilterOnAge,
                AutoFilterOnExperience = vac.AutoFilterOnExperience,
                AutoFilterOnCourses = vac.AutoFilterOnCourses,
                AutoFilterOnQualification = vac.AutoFilterOnQualification,
                AutoFilterOnCompetence = vac.AutoFilterOnCompetence,
                AutoFilterOnMajors = vac.AutoFilterOnMajors,
                RoleType = vac.RoleType,
                SupervisedRoles = vac.SupervisedRoles,
                EmploymentTerms = vac.EmploymentTerms,
                Administrator = vac.Administrator,
                ShowEdit = vac.Status == "Incomplete" ? true : false,
                ShowApproval = vac.Status == "In Process" && vac.CurrentProcessOwner == userName ? true : false,
                ShowSubmit = vac.Status == "Incomplete" ? true : false,
                ShowPublish = vac.Status == "Approved" ? true : false,
                ShowCancel = vac.Status == "In Process" || vac.Status == "Approved" || vac.Status == "Future Published" ? true : false,
                ShowExtend = vac.Status == "Published",
                ShowWithdraw = vac.Status == "Published" && DateTime.Now <= vac.EndDate,
                ShowRepublish = vac.Status == "Withdrawn" ? true : false,

            };
            return View(vm);
        }

        
        public async Task<ActionResult> JobDetails(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Details" });
            }

            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();


            VacVM vm = new VacVM
            {
                AdditionalInfo = vac.AdditionalInfo,
                AvailableSlots = vac.AvailableSlots,
                MaximumAge = vac.MaximumAge,
                MinimumAge = vac.MinimumAge,
                Description = vac.Description,
                Duties = vac.Duties,
                ReportingTo = vac.ReportingTo,
                Responsibilities = vac.Responsibilities,
                DutyStation = vac.DutyStation,
                ExpectedOutputs = vac.ExpectedOutputs,
                Grade = vac.Grade,
                MinimumWorkExperience = vac.MinimumWorkExperience,
                PublishDate = vac.PublishDate,
                Purpose = vac.Purpose,
                SalaryRange = vac.SalaryRange,
                SalaryScale = vac.SalaryScale,
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                ValidityPeriod = vac.ValidityPeriod,
                EndDate = vac.EndDate

            };
            return View(vm);
        }
        #endregion Vacancy

        #region Vacancy Qualifications

        /// <summary>
        /// Listing of vacancy qualification criteria
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns>View</returns>
        /// 

        [CustomAuthorize("Vac_VacancyQualfn")]
        public async Task<ActionResult> VacancyQualfn(int id)
        {

            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();


            ViewBag.VacID = id;
            ViewBag.VacRef = vac.VacRef;
            ViewBag.VacDescription = vac.Description;

            var model = from m in db.VacQualfns
                        where m.VacID == id
                        select m;

            return View(model.ToList());
        }

        /// <summary>
        /// Adds a qualification specification to a vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        /// 
        [CustomAuthorize("Vac_AddVacancyQualfn")]
        public ActionResult AddVacancyQualfn(int id)
        {
            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(id) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }
            VacQualfnVM vm = new VacQualfnVM()
            {
                VacID = id
            };

            ViewBag.VacID = id;
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }

        // POST: Vac/AddVacancyQualfn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddVacancyQualfn(VacQualfnVM vm)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    if (vm.QualfnClass == "New Award" && vm.NewAward != null && vm.AcademicLevel != null)
                    {
                        //save the new award
                        ListOfValue lov = new ListOfValue
                        {
                            LOVType = "Award Types",
                            LOVCode = vm.NewAward,
                            LOVDescription = vm.NewAward,
                            LOVDetail1 = vm.AcademicLevel,
                            SystemDefined = false
                        };
                        db.ListOfValues.Add(lov);
                        await db.SaveChangesAsync();
                        vm.QualfnClass = vm.NewAward;
                        vm.NewAward = null;
                        
                    }
                    return View(vm);
                }

                if (vm.AcademicLevel == null)
                {
                    ViewBag.ErrorMessage = "The academic level is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.QualfnClass == null)
                {
                    ViewBag.ErrorMessage = "The class of award is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.QualfnPriority == null)
                {
                    ViewBag.ErrorMessage = "The priority is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                VacQualfn model = new VacQualfn
                {
                    VacID = vm.VacID,
                    AcademicLevel = vm.AcademicLevel,
                    QualfnClass = vm.QualfnClass,
                    QualfnPriority = vm.QualfnPriority,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.VacQualfns.Add(model);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Vacancy qualification for " + vm.VacID + " added", "Vacancy", (string)Session["CurrentUser"]);

                //return RedirectToAction("VacancyQualfn", new { id = vm.VacID });
                return RedirectToAction("Edit", new { id = vm.VacID });
            }
            return View(vm);
        }

        [CustomAuthorize("Vac_EditVacancyQualfn")]
        public async Task<ActionResult> EditVacancyQualfn(int id)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            VacQualfn vacm = await db.VacQualfns.FindAsync(id);
            if (vacm == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(vacm.VacID) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }


            ViewBag.VacID = vacm.VacID;
            VacQualfnVM vm = new VacQualfnVM()
            {
                VacID = vacm.VacID,
                QID = vacm.QID,
                AcademicLevel = vacm.AcademicLevel,
                QualfnClass = vacm.QualfnClass,
                QualfnPriority = vacm.QualfnPriority
            };
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }

        // POST: Vac/EditVacancyMajor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditVacancyQualfn(VacQualfnVM vm)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            if (ModelState.IsValid)
            {
                if (!vm.SubmitForm)
                {
                    if (vm.QualfnClass == "New Award" && vm.NewAward != null && vm.AcademicLevel != null)
                    {
                        //save the new award
                        ListOfValue lov = new ListOfValue
                        {
                            LOVType = "Award Types",
                            LOVCode = vm.NewAward,
                            LOVDescription = vm.NewAward,
                            LOVDetail1 = vm.AcademicLevel,
                            SystemDefined = false
                        };
                        db.ListOfValues.Add(lov);
                        await db.SaveChangesAsync();
                        vm.QualfnClass = vm.NewAward;
                        vm.NewAward = null;
                        
                    }
                    return View(vm);
                }

                if (vm.AcademicLevel == null)
                {
                    ViewBag.ErrorMessage = "The academic level is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.QualfnClass == null)
                {
                    ViewBag.ErrorMessage = "The class of award is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.QualfnPriority == null)
                {
                    ViewBag.ErrorMessage = "The priority is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                VacQualfn model = await db.VacQualfns.FindAsync(vm.QID);


                model.AcademicLevel = vm.AcademicLevel;
                model.QualfnPriority = vm.QualfnPriority;
                model.QualfnClass = vm.QualfnClass;
                model.LastUpdateDate = DateTime.Now;
                model.LastUpdatedBy = (string)Session["CurrentUser"];



                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy qualification for " + vm.VacID + " modified", "Vacancy", (string)Session["CurrentUser"]);

                //return RedirectToAction("VacancyQualfn", new { id = vm.VacID });
                return RedirectToAction("Edit", new { id = vm.VacID });
            }
            return View(vm);
        }



        [ValidateInput(false)]
        public ActionResult gvVavQualfnPartial(int id)
        {
            var model = from m in db.VacQualfns
                        from l in db.ListOfValues
                        where m.VacID == id && l.LOVType == "Academic Levels" && m.AcademicLevel == l.LOVCode
                        select new { 
                        m.QualfnClass,
                        m.QualfnPriority,
                        m.QID,
                        m.AcademicLevel,
                        AcademicLevelDescription = l.LOVDescription
                        };
            return PartialView("_gvVavQualfnPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvVacROQualfnPartial(int id)
        {
            var model = from m in db.VacQualfns
                        from l in db.ListOfValues
                        where m.VacID == id && l.LOVType == "Academic Levels" && m.AcademicLevel == l.LOVCode
                        select new
                        {
                            m.QualfnClass,
                            m.QualfnPriority,
                            m.QID,
                            m.AcademicLevel,
                            AcademicLevelDescription = l.LOVDescription
                        };
            return PartialView("_gvVacROQualfnPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvVavQualfnPartialDelete(System.Int32 QID)
        {
            var model = db.VacQualfns;
            int vacID=0;
            if (QID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.QID == QID);
                    if (item != null)
                    {
                        //remember the VacID
                        vacID = item.VacID;
                        //check the status before adding
                        if (ORSDataProvider.GetVacancyStatus(item.VacID) != "Incomplete")
                        {
                            ErrorVM e = new ErrorVM
                            {

                                ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                                LinkText1 = "Home",
                                ActionName1 = "Index",
                                ControllerName1 = "Home",
                                ObjectRouteValues1 = new { },
                                LinkText2 = "Back",
                                ActionName2 = "Index",
                                ControllerName2 = "Vac",
                                ObjectRouteValues2 = new { },
                                Prompt = "The operation is aborted",
                                Title = "Vacancy Edit Error",
                                ErrorID = 1

                            };
                            TempData["ErrorObject"] = e;
                            return RedirectToAction("ShowError", "Error", new { });
                        }
                        model.Remove(item);
                    }
                        
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.VacQualfns
                        from l in db.ListOfValues
                        where m.VacID == vacID && l.LOVType == "Academic Levels" && m.AcademicLevel == l.LOVCode
                        select new
                        {
                            m.QualfnClass,
                            m.QualfnPriority,
                            m.QID,
                            m.AcademicLevel,
                            AcademicLevelDescription = l.LOVDescription
                        };

            return PartialView("_gvVavQualfnPartial", model1.ToList());
        }

        #endregion Vacancy Qualifications


        #region Vacancy Majors

        [CustomAuthorize("Vac_VacancyMajor")]
        public async Task<ActionResult> VacancyMajor(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();


            ViewBag.VacID = id;
            ViewBag.VacRef = vac.VacRef;
            ViewBag.VacDescription = vac.Description;

            var model = from m in db.VacMajors
                        where m.VacID == id
                        select m;

            return View(model.ToList());
        }

        /// <summary>
        /// Adds majors specification to a vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        /// 

        [CustomAuthorize("Vac_AddVacancyMajor")]
        public async Task<ActionResult> AddVacancyMajor(int id)
        {

            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(id) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            ViewBag.VacID = id;
            VacMajorVM vm = new VacMajorVM()
            {
                VacID = id
            };
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }

        // POST: Vac/AddVacancyMajor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddVacancyMajor(VacMajorVM vm)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            if (ModelState.IsValid)
            {

                if (!vm.SubmitForm)
                {
                    if (vm.Course == "New Course" && vm.NewCourse != null && vm.Major != null)
                    {
                        //save the new award
                        ListOfValue lov = new ListOfValue
                        {
                            LOVType = "Courses",
                            LOVCode = vm.NewCourse,
                            LOVDescription = vm.NewCourse,
                            LOVDetail1 = vm.Major,
                            SystemDefined = false
                        };
                        db.ListOfValues.Add(lov);
                        await db.SaveChangesAsync();
                        vm.Course = vm.NewCourse;
                        vm.NewCourse = null;
                        
                    }
                    return View(vm);
                }

                if (vm.Major == null)
                {
                    ViewBag.ErrorMessage = "The category is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.Course == null)
                {
                    ViewBag.ErrorMessage = "The course is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.MajorPriority == null)
                {
                    ViewBag.ErrorMessage = "The priority is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }
                VacMajor model = new VacMajor
                {
                    VacID = vm.VacID,
                    Major = vm.Major,
                    MajorPriority = vm.MajorPriority,
                    Course = vm.Course,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.VacMajors.Add(model);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Vacancy course for " + vm.VacID.ToString() + " added", "Vacancy", (string)Session["CurrentUser"]);
                //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Vacancy qualification for " + vm.VacID + " added", "Vacancy", (string)Session["CurrentUser"]);
                return RedirectToAction("Edit", new { id = vm.VacID });
            }
            return View(vm);
        }

        /// <summary>
        /// Edit a vacancy major
        /// </summary>
        /// <param name="id">MajorID</param>
        /// <returns>View</returns>
        /// 
        [CustomAuthorize("Vac_EditVacancyMajor")]
        public async Task<ActionResult> EditVacancyMajor(int id)
        {
            VacMajor vacm = await db.VacMajors.FindAsync(id);
            if (vacm == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(vacm.VacID) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }


            ViewBag.VacID = vacm.VacID;
            VacMajorVM vm = new VacMajorVM()
            {
                VacID = vacm.VacID,
                MajorID = vacm.MajorID,
                Major = vacm.Major,
                Course = vacm.Course,
                MajorPriority = vacm.MajorPriority
            };
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }

        // POST: Vac/EditVacancyMajor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditVacancyMajor(VacMajorVM vm)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;

            if (ModelState.IsValid)
            {

                if (!vm.SubmitForm)
                {
                    if (vm.Course == "New Course" && vm.NewCourse != null && vm.Major != null)
                    {
                        //save the new award
                        ListOfValue lov = new ListOfValue
                        {
                            LOVType = "Courses",
                            LOVCode = vm.NewCourse,
                            LOVDescription = vm.NewCourse,
                            LOVDetail1 = vm.Major,
                            SystemDefined = false
                        };
                        db.ListOfValues.Add(lov);
                        await db.SaveChangesAsync();
                        vm.Course = vm.NewCourse;
                        vm.NewCourse = null;
                    }
                    return View(vm);
                }

                if (vm.Major == null)
                {
                    ViewBag.ErrorMessage = "The category is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.Course == null)
                {
                    ViewBag.ErrorMessage = "The course is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.MajorPriority == null)
                {
                    ViewBag.ErrorMessage = "The priority is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                VacMajor model = await db.VacMajors.FindAsync(vm.MajorID);
                

                    model.Major = vm.Major;
                    model.MajorPriority = vm.MajorPriority;
                    model.Course = vm.Course;
                    model.LastUpdateDate = DateTime.Now;
                    model.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy major for " + vm.VacID + " modified", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Edit", new { id = vm.VacID });
            }
            else
            {
                ViewBag.ErrorMessage = "There validation errors!";
                ViewBag.ProcessResult = false;
            }
            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvVavMajorPartial(int id)
        {
            //var model = db.VacMajors;
            var model = from m in db.VacMajors
                        where m.VacID == id
                        select m;

            return PartialView("_gvVavMajorPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvVacROMajorPartial(int id)
        {
            //var model = db.VacMajors;
            var model = from m in db.VacMajors
                        where m.VacID == id
                        select m;

            return PartialView("_gvVacROMajorPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvVavMajorPartialDelete(System.Int32 MajorID)
        {
            var model = db.VacMajors;
            int vacID = 0;

            if (MajorID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.MajorID == MajorID);
                    if (item != null)
                    {
                        //get the VacID
                        vacID = item.VacID;

                        //check the status before adding
                        if (ORSDataProvider.GetVacancyStatus(item.VacID) != "Incomplete")
                        {
                            ErrorVM e = new ErrorVM
                            {

                                ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                                LinkText1 = "Home",
                                ActionName1 = "Index",
                                ControllerName1 = "Home",
                                ObjectRouteValues1 = new { },
                                LinkText2 = "Back",
                                ActionName2 = "Index",
                                ControllerName2 = "Vac",
                                ObjectRouteValues2 = new { },
                                Prompt = "The operation is aborted",
                                Title = "Vacancy Edit Error",
                                ErrorID = 1

                            };
                            TempData["ErrorObject"] = e;
                            return RedirectToAction("ShowError", "Error", new { });
                        }
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.VacMajors
                        where m.VacID == vacID
                        select m;
            return PartialView("_gvVavMajorPartial", model1.ToList());
        }

        #endregion Vacancy Majors


        #region Vacancy Competences

        /// <summary>
        /// Listing of vacancy competences
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns>View</returns>
        /// 
        [CustomAuthorize("Vac_VacancyCompetence")]
        public async Task<ActionResult> VacancyCompetence(int id)
        {
            ViewBag.VacID = id;
            Vac vac = await db.Vacs.FindAsync(id);
            ViewBag.VacRef = vac.VacRef;
            ViewBag.Description = vac.Description;

            var model = from m in db.VacCompetences
                        where m.VacID == id
                        select m;

            return View(model.ToList());
        }

        /// <summary>
        /// Adds Competences specification to a vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        /// 
        [CustomAuthorize("Vac_AddVacancyCompetence")]
        public ActionResult AddVacancyCompetence(int id)
        {
            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(id) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            ViewBag.VacID = id;
            VacCompetenceVM vm = new VacCompetenceVM()
            {
                VacID = id
            };

            return View(vm);
        }

        // POST: Vac/AddVacancyCompetence
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddVacancyCompetence(VacCompetenceVM vm)
        {
            if (ModelState.IsValid)
            {
                VacCompetence model = new VacCompetence
                {
                    VacID = vm.VacID,
                    CompetenceType = vm.CompetenceType,
                    Competence = vm.Competence,
                    Description = vm.Description,
                    CreateDate = DateTime.Now,                
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.VacCompetences.Add(model);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Vacancy competence for " + vm.VacID + " added", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("VacancyCompetence", new { id = vm.VacID });
            }
            return View(vm);
        }

        /// <summary>
        /// Edit a vacancy Competence
        /// </summary>
        /// <param name="id">CompId</param>
        /// <returns>View</returns>
        /// 
        [CustomAuthorize("Vac_EditVacancyCompetence")]
        public async Task<ActionResult> EditVacancyCompetence(int id)
        {
            VacCompetence vacm = await db.VacCompetences.FindAsync(id);
            if (vacm == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(vacm.VacID) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }


            ViewBag.VacID = vacm.VacID;
            VacCompetenceVM vm = new VacCompetenceVM()
            {
                CompId = vacm.CompId,
                VacID = (int)vacm.VacID,
                CompetenceType = vacm.CompetenceType,
                Competence = vacm.Competence,
                Description = vacm.Description
            };

            return View(vm);
        }

        // POST: Vac/AddVacancyCompetence
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditVacancyCompetence(VacCompetenceVM vm)
        {
            if (ModelState.IsValid)
            {
                VacCompetence model = await db.VacCompetences.FindAsync(vm.CompId);


                model.Competence = vm.Competence;
                model.CompetenceType = vm.CompetenceType;
                model.Description = vm.Description;
                model.LastUpdateDate = DateTime.Now;
                model.LastUpdatedBy = (string)Session["CurrentUser"];



                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy competence for " + vm.VacID + " modified", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("VacancyCompetence", new { id = vm.VacID });
            }
            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvVacCompetencePartial(int id)
        {
            //var model = db.VacCompetences;
            var model = from m in db.VacCompetences
                        where m.VacID == id
                        select m;
            return PartialView("_gvVacCompetencePartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvVacCompetencePartialDelete(System.Int32 CompId)
        {
            var model = db.VacCompetences;
            int vacID = 0;

            if (CompId >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.CompId == CompId);
                    if (item != null)
                    {
                        //get VacID
                        vacID = item.VacID;

                        //check the status before adding
                        if (ORSDataProvider.GetVacancyStatus(item.VacID) != "Incomplete")
                        {
                            ErrorVM e = new ErrorVM
                            {

                                ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                                LinkText1 = "Home",
                                ActionName1 = "Index",
                                ControllerName1 = "Home",
                                ObjectRouteValues1 = new { },
                                LinkText2 = "Back",
                                ActionName2 = "Index",
                                ControllerName2 = "Vac",
                                ObjectRouteValues2 = new { },
                                Prompt = "The operation is aborted",
                                Title = "Vacancy Edit Error",
                                ErrorID = 1

                            };
                            TempData["ErrorObject"] = e;
                            return RedirectToAction("ShowError", "Error", new { });
                        }
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.VacCompetences
                        where m.VacID == vacID
                        select m;
            return PartialView("_gvVacCompetencePartial", model1.ToList());
        }

        #endregion Vacancy Competences

        #region Professional Courses
        /// <summary>
        /// Listing of vacancy ProfQualfns
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns>View</returns>
        /// 

        [CustomAuthorize("Vac_VacancyProfQualfn")]
        public async Task<ActionResult> VacancyProfQualfn(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();


            ViewBag.VacID = id;
            ViewBag.VacRef = vac.VacRef;
            ViewBag.VacDescription = vac.Description;
            var model = from m in db.VacProfQualfns
                        where m.VacID == id
                        select m;

            return View(model.ToList());
        }

        /// <summary>
        /// Adds ProfQualfns specification to a vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        /// 

        [CustomAuthorize("Vac_AddVacancyProfQualfn")]
        public ActionResult AddVacancyProfQualfn(int id)
        {
            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(id) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            ViewBag.VacID = id;
            VacProfQualfnVM vm = new VacProfQualfnVM()
            {
                VacID = id
            };
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }

        // POST: Vac/AddVacancyProfQualfn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddVacancyProfQualfn(VacProfQualfnVM vm)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            if (ModelState.IsValid)
            {

                if (!vm.SubmitForm)
                {
                    if (vm.ProfessionalCourse == "New Award" && vm.NewCourse != null )
                    {
                        //save the new award
                        ListOfValue lov = new ListOfValue
                        {
                            LOVType = "Professional Courses",
                            LOVCode = vm.NewCourse,
                            LOVDescription = vm.NewCourse,
                            SystemDefined = false
                        };
                        db.ListOfValues.Add(lov);
                        await db.SaveChangesAsync();
                        vm.ProfessionalCourse = vm.NewCourse;
                        vm.NewCourse = null;

                    }
                    return View(vm);
                }

                if (vm.ProfessionalCourse == null)
                {
                    ViewBag.ErrorMessage = "The course is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.Priority == null)
                {
                    ViewBag.ErrorMessage = "The priority is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }


                VacProfQualfn model = new VacProfQualfn
                {
                    VacID = vm.VacID,
                    ProfessionalCourse = vm.ProfessionalCourse,
                    Priority = vm.Priority,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.VacProfQualfns.Add(model);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Vacancy professional qualification " + vm.VacID.ToString() + " added", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Edit", new { id = vm.VacID });
            }
            return View(vm);
        }

        /// <summary>
        /// Edit a vacancy ProfQualfn
        /// </summary>
        /// <param name="id">CompId</param>
        /// <returns>View</returns>
        /// 
        [CustomAuthorize("Vac_EditVacancyProfQualfn")]
        public async Task<ActionResult> EditVacancyProfQualfn(int id)
        {
            VacProfQualfn vacm = await db.VacProfQualfns.FindAsync(id);
            if (vacm == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            //check the status before adding
            if (ORSDataProvider.GetVacancyStatus(vacm.VacID) != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Edit Error",
                    ErrorID = 1,
                    ShowButton1 = true,
                    ShowButton2 = true

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            ViewBag.VacID = vacm.VacID;
            VacProfQualfnVM vm = new VacProfQualfnVM()
            {
                VacID = (int)vacm.VacID,
                ProfessionalCourse = vacm.ProfessionalCourse,
                Priority = vacm.Priority
            };
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }

        // POST: Vac/EditVacancyProfQualfn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditVacancyProfQualfn(VacProfQualfnVM vm)
        {
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            if (ModelState.IsValid)
            {


                if (!vm.SubmitForm)
                {
                    if (vm.ProfessionalCourse == "New Award" && vm.NewCourse != null)
                    {
                        //save the new award
                        ListOfValue lov = new ListOfValue
                        {
                            LOVType = "Professional Courses",
                            LOVCode = vm.NewCourse,
                            LOVDescription = vm.NewCourse,
                            SystemDefined = false
                        };
                        db.ListOfValues.Add(lov);
                        await db.SaveChangesAsync();
                        vm.ProfessionalCourse = vm.NewCourse;
                        vm.NewCourse = null;

                    }
                    return View(vm);
                }

                if (vm.ProfessionalCourse == null)
                {
                    ViewBag.ErrorMessage = "The course is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.Priority == null)
                {
                    ViewBag.ErrorMessage = "The priority is required!";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                VacProfQualfn model = await db.VacProfQualfns.FindAsync(vm.QID);


                model.ProfessionalCourse = vm.ProfessionalCourse;
                model.Priority = vm.Priority;
                model.LastUpdateDate = DateTime.Now;
                model.LastUpdatedBy = (string)Session["CurrentUser"];



                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy professional qualification modified", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Edit", new { id = vm.VacID });
            }
            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvVacProfQualfnPartial(int id)
        {
            //var model = db.VacProfQualfns;
            var model = from m in db.VacProfQualfns
                        where m.VacID == id
                        select m;
            return PartialView("_gvVacProfQualfnPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvVacROProfQualfnPartial(int id)
        {
            //var model = db.VacProfQualfns;
            var model = from m in db.VacProfQualfns
                        where m.VacID == id
                        select m;
            return PartialView("_gvVacROProfQualfnPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvVacProfQualfnPartialDelete(System.Int32 QID)
        {
            var model = db.VacProfQualfns;
            int vacID = 0;
            if (QID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.QID == QID);
                    if (item != null)
                    {
                        //get VacID
                        vacID = item.VacID;

                        //check the status before adding
                        if (ORSDataProvider.GetVacancyStatus(item.VacID) != "Incomplete")
                        {
                            ErrorVM e = new ErrorVM
                            {

                                ErrorMessage = "Only vacancies with status 'Incomplete' can be edited",
                                LinkText1 = "Home",
                                ActionName1 = "Index",
                                ControllerName1 = "Home",
                                ObjectRouteValues1 = new { },
                                LinkText2 = "Back",
                                ActionName2 = "Index",
                                ControllerName2 = "Vac",
                                ObjectRouteValues2 = new { },
                                Prompt = "The operation is aborted",
                                Title = "Vacancy Edit Error",
                                ErrorID = 1

                            };
                            TempData["ErrorObject"] = e;
                            return RedirectToAction("ShowError", "Error", new { });
                        }
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.VacProfQualfns
                        where m.VacID == vacID
                        select m;
            return PartialView("_gvVacProfQualfnPartial", model1.ToList());
        }


        #endregion Professional Courses

        #region Vacancy Approvals

        //submission
        /// <summary>
        /// Opens a form to specify approvers and submit a specified vacancy for approval
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        /// HHTP: GET Vac/SubmitVacancy/1
        /// 
        [CustomAuthorize("Vac_SubmitVacancy")]
        public async Task<ActionResult> SubmitVacancy(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Submit" });
            }
            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            //check if the vacancy is in Incomplete status
            if (vac.Status != "Incomplete")
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Only vacancies with status 'Incomplete' can be submitted for approval",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id = vac.VacID },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Submission Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError","Error", new { });
            }


            string ErrorMessage = "";

            if (!ORSDataProvider.IsValidVacancy((int)id, out ErrorMessage))
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = ErrorMessage,
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id = vac.VacID},
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Submission Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            };


            VacApprovalVM vm = new VacApprovalVM
            {
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                Description = vac.Description,
                Grade = vac.Grade,
                FirstApprover = vac.FirstApprover,
                FirstApproverComments = vac.FirstApproverComments,
                SecondApprover = vac.SecondApprover,
                SecondApproverComments = vac.SecondApproverComments,
                ThirdApprover = vac.ThirdApprover,
                ThirdApproverComments = vac.ThirdApproverComments,
                Status = vac.Status

            };
            ViewBag.VacID = vac.VacID;
            ViewBag.ErrorMessage = "";
            ViewBag.ProcessResult = true;
            return View(vm);
        }


        // POST: Vac/SubmitVacancy/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SubmitVacancy(VacApprovalVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac == null)
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                //first approver is mandatory
                if (vm.FirstApprover == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "At least one approver is required to submit the vacancy";
                    return View(vm);
                }

                //if third approver is specified then second approver must also be specified
                if (vm.ThirdApprover != null)
                {
                    if (vm.ThirdApprover == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "If a third approver is specified then a second approver is mandatory";
                        return View(vm);
                    }
                }

                vac.Status = "In Process";
                vac.FirstApprover = vm.FirstApprover;
                vac.CurrentProcessOwner = vm.FirstApprover;
                vac.SecondApprover = vm.SecondApprover;
                vac.ThirdApprover = vm.ThirdApprover;
                vac.LastUpdateDate = DateTime.Now;
                vac.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(vac).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vm.Description + " submitted for approval", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There are validation errors on the form. Please enter valid information before submitting";
            }

            return View(vm);
        }

        [CustomAuthorize("Vac_VacancyApproval")]
        public async Task<ActionResult> VacancyApproval(int? id)
        {

            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Approve" });
            }
            string strView = "";

            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            if ((string)Session["CurrentUser"] == vac.CurrentProcessOwner)
            {
                if (vac.CurrentProcessOwner == vac.FirstApprover)
                {
                    strView = "FirstVacancyApproval";
                }
                else if (vac.CurrentProcessOwner == vac.SecondApprover)
                {
                    strView = "SecondVacancyApproval";
                }
                else if (vac.CurrentProcessOwner == vac.ThirdApprover)
                {
                    strView = "ThirdVacancyApproval";
                }
                else
                {
                    strView = "ShowError";
                }

                return RedirectToAction(strView, new { id });
            }

            ViewBag.ProcessResult = false;
            ViewBag.ErrorMessage = "Oops! It seems you are not the process owner for the selected vacancy. See system administrator for help";
            ViewBag.VacID = vac.VacID;
            return View();
        }


        /// <summary>
        /// Implements vacancy approval by first approver
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns>view</returns>
        /// 
        [CustomAuthorize("Vac_FirstVacancyApproval")]
        public async Task<ActionResult> FirstVacancyApproval(int id)
        {

            
            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            //validate
            if (vac.Status != "In Process")
            {
                //show error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "The vacancy must be with status 'In Process' to be approved",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Vacancy Details",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id },
                    Prompt = "Abort operation",
                    Title = "Vacancy Approval Error",
                    ErrorID = 1,
                    ShowButton1 = true,
                    ShowButton2 = true

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            //check permission
            if (vac.CurrentProcessOwner != (string)Session["CurrentUser"])
            {
                //show error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You don't have approval access to the vacancy",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Vacancy Details",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id },
                    Prompt = "Abort operation",
                    Title = "Vacancy Approval Error",
                    ErrorID = 1,
                    ShowButton1 = true,
                    ShowButton2 = true

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }


            VacApprovalVM vm = new VacApprovalVM
            {
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                Description = vac.Description,
                Grade = vac.Grade,
                Status = vac.Status,
                FirstApprover = vac.FirstApprover,
                FirstApproverComments = vac.FirstApproverComments,
                CurrentProcessOwner = vac.CurrentProcessOwner
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.VacID = vac.VacID;

            return View(vm);
        }

        // POST: Vac/FirstVacancyApprovaly/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> FirstVacancyApproval(VacApprovalVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac == null)
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

                if (vm.ApprovalAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Select an action to continue";
                    return View(vm);
                }

                switch (vm.ApprovalAction)
                {
                    case "Approve":
                        if (vac.SecondApprover != null)
                        {
                            vac.Status = "In Process";
                            vac.CurrentProcessOwner = vac.SecondApprover;
                        }
                        else
                        {
                            vac.Status = "Approved";

                        }
                        break;
                    case "Cancel":
                        vac.Status = "Cancelled";
                        break;
                    case "Reject":
                        vac.Status = "Incomplete";
                        vac.CurrentProcessOwner = vac.CreatedBy;
                        break;
                    case "Return":
                        vac.Status = "Incomplete";
                        vac.CurrentProcessOwner = vac.CreatedBy;
                        break;
                     
                }


                vac.FirstApproverComments = vm.FirstApproverComments;
                vac.LastUpdateDate = DateTime.Now;
                vac.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(vac).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " first approver", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There are validation errors on the form. Please enter valid information before submitting";
            }

            return View(vm);
        }


        /// <summary>
        /// Implements vacancy approval by second approver
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns>view</returns>
        /// 
        [CustomAuthorize("Vac_SecondVacancyApproval")]
        public async Task<ActionResult> SecondVacancyApproval(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            //validate
            if (vac.Status != "In Process")
            {
                //show error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "The vacancy must be with status 'In Process' to be approved",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Vacancy Details",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id },
                    Prompt = "Abort operation",
                    Title = "Vacancy Approval Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            //check permission
            if (vac.CurrentProcessOwner != (string)Session["CurrentUser"])
            {
                //show error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You don't have approval access to the vacancy",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Vacancy Details",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id },
                    Prompt = "Abort operation",
                    Title = "Vacancy Approval Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            VacApprovalVM vm = new VacApprovalVM
            {
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                Description = vac.Description,
                Grade = vac.Grade,
                Status = vac.Status,
                SecondApprover = vac.SecondApprover,
                SecondApproverComments = vac.SecondApproverComments,
                CurrentProcessOwner = vac.CurrentProcessOwner
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.VacID = vac.VacID;
            return View(vm);
        }

        // POST: Vac/SecondVacancyApprovaly/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SecondVacancyApproval(VacApprovalVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac == null)
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

                if (vm.ApprovalAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Select an action to continue";
                    return View(vm);
                }

                switch (vm.ApprovalAction)
                {
                    case "Approve":
                        if (vac.ThirdApprover != null)
                        {
                            vac.Status = "In Process";
                            vac.CurrentProcessOwner = vac.ThirdApprover;
                        }
                        else
                        {
                            vac.Status = "Approved";
                        }
                        break;
                    case "Cancel":
                        vac.Status = "Cancelled";
                        break;
                    case "Reject":
                        vac.Status = "Incomplete";
                        vac.CurrentProcessOwner = vac.CreatedBy;
                        break;
                    case "Return":
                        vac.Status = "In Process";
                        vac.CurrentProcessOwner = vac.FirstApprover;
                        break;

                }

                
                vac.SecondApproverComments = vm.SecondApproverComments;
                vac.LastUpdateDate = DateTime.Now;
                vac.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(vac).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " second approver", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There are validation errors on the form. Please enter valid information before submitting";
            }

            return View(vm);
        }


        /// <summary>
        /// Implements vacancy approval by third approver
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns>view</returns>
        /// 

        [CustomAuthorize("Vac_ThirdVacancyApproval")]
        public async Task<ActionResult> ThirdVacancyApproval(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            //validate
            if (vac.Status != "In Process")
            {
                //show error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "The vacancy must be with status 'In Process' to be approved",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Vacancy Details",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id },
                    Prompt = "Abort operation",
                    Title = "Vacancy Approval Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            //check permission
            if (vac.CurrentProcessOwner != (string)Session["CurrentUser"])
            {
                //show error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You don't have approval access to the vacancy",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Vacancy Details",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id },
                    Prompt = "Abort operation",
                    Title = "Vacancy Approval Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            VacApprovalVM vm = new VacApprovalVM
            {
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                Description = vac.Description,
                Grade = vac.Grade,
                Status = vac.Status,
                ThirdApprover = vac.ThirdApprover,
                ThirdApproverComments = vac.ThirdApproverComments,
                CurrentProcessOwner = vac.CurrentProcessOwner
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.VacID = vac.VacID;

            return View(vm);
        }

        // POST: Vac/ThirdVacancyApprovaly/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ThirdVacancyApproval(VacApprovalVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (vac == null)
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);


                if (vm.ApprovalAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Select an action to continue";
                    return View(vm);
                }

                switch (vm.ApprovalAction)
                {
                    case "Approve":
                        vac.Status = "Approved";                        
                        break;
                    case "Cancel":
                        vac.Status = "Cancelled";
                        break;
                    case "Reject":
                        vac.Status = "Incomplete";
                        vac.CurrentProcessOwner = vac.CreatedBy;
                        break;
                    case "Return":
                        vac.Status = "In Process";
                        vac.CurrentProcessOwner = vac.SecondApprover;
                        break;

                }

                vac.LastUpdateDate = DateTime.Now;
                vac.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(vac).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " third approver", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There are validation errors on the form. Please enter valid information before submitting";
            }

            return View(vm);
        }



        #endregion Vacancy Approvals

        #region Vacancy Publication

        [CustomAuthorize("Vac_PublishVacancy")]
        public async Task<ActionResult> PublishVacancy(int? id)
        {

            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Publish" });
            }
            Vac vac = await db.Vacs.FindAsync( id );

            if (vac == null)
                return HttpNotFound();

            if (vac.Status != "Approved")
            {
                ErrorVM e = new ErrorVM
                {
                    ErrorMessage = "Only approved vacancies can be published",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id = vac.VacID },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Submission Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            VacPublishVM vm = new VacPublishVM
            {
                VacID = vac.VacID,
                AvailableSlots = vac.AvailableSlots,
                Description = vac.Description,
                Grade = vac.Grade,
                Purpose = vac.Purpose,
                VacRef = vac.VacRef,
                ValidityPeriod = vac.ValidityPeriod,
                EndDate = (DateTime)vac.EndDate,
                PublishDate = (DateTime)vac.PublishDate,
                PublishAction = "Publish",
                PublishDateLabel = ((DateTime)vac.PublishDate).ToString(),
                ValidityPeriodLabel = vac.ValidityPeriod.ToString()
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.VacID = vac.VacID;

            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> PublishVacancy(VacPublishVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                
                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (!vm.SubmitForm)
                {

                    vm.Description = vac.Description;
                    vm.VacRef = vac.VacRef;
                    vm.ValidityPeriod = vac.ValidityPeriod;
                    vm.EndDate = (DateTime)vac.EndDate;
                    vm.PublishDate = (DateTime)vac.PublishDate;
                
                    return View(vm);
                }

                //if not action selected then bail out
                if (vm.PublishAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No action specified";
                    return View();
                }
                //if action is Publish then publish date is now
                if (vm.PublishAction == "Publish")
                {
                    vac.PublishDate = DateTime.Now;
                    vac.ValidityPeriod = vac.ValidityPeriod;
                    //vac.EndDate = DateTime.Now.AddDays((double)vm.ValidityPeriod);
                    vac.EndDate = ORSDataProvider.CalculateEndDate(DateTime.Today, (double)vm.ValidityPeriod);
                    vac.Status = "Published";

                }

                if (vm.PublishAction == "Future Publish")
                {
                    //check if the publish date is in future
                    if ((DateTime.Compare((DateTime)vm.PublishDate, DateTime.Now) < 0 ) || (DateTime.Compare((DateTime)vm.PublishDate, DateTime.Now) == 0))
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The publish date must be in the future for the vacancy to be future published";
                        return View(vm);
                    }
                    
                    vac.ValidityPeriod = vm.ValidityPeriod;
                    //vac.EndDate = DateTime.Now.AddDays((double)vm.ValidityPeriod);
                    vac.EndDate = ORSDataProvider.CalculateEndDate((DateTime)vm.PublishDate, (double)vm.ValidityPeriod);
                    vac.Status = "Published";

                }

                db.Entry(vac).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " published", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Details", new { id = vac.VacID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors on the form. Check all values and resubmit";
            }

            return View(vm);
        }

        [CustomAuthorize("Vac_RepublishVacancy")]
        public async Task<ActionResult> RepublishVacancy(int? id)
        {

            if (id == null)
            {
                return RedirectToAction("SelectVacancy", new { id = "Publish" });
            }
            Vac vac = await db.Vacs.FindAsync(id);

            if (vac == null)
                return HttpNotFound();

            if (vac.Status != "Withdrawn")
            {
                ErrorVM e = new ErrorVM
                {
                    ErrorMessage = "Only withdrawn vacancies can be republished",
                    LinkText1 = "Vacancy List",
                    ActionName1 = "Index",
                    ControllerName1 = "Vac",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Details",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { id = vac.VacID },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Submission Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            VacPublishVM vm = new VacPublishVM
            {
                VacID = vac.VacID,
                AvailableSlots = vac.AvailableSlots,
                Description = vac.Description,
                Grade = vac.Grade,
                Purpose = vac.Purpose,
                VacRef = vac.VacRef,
                ValidityPeriod = vac.ValidityPeriod,
                EndDate = (DateTime)vac.EndDate,
                PublishDate = (DateTime)vac.PublishDate,
                PublishAction = "Publish",
                PublishDateLabel = ((DateTime)vac.PublishDate).ToString(),
                ValidityPeriodLabel = vac.ValidityPeriod.ToString()
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.VacID = vac.VacID;

            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RepublishVacancy(VacPublishVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                Vac vac = await db.Vacs.FindAsync(vm.VacID);
                if (!vm.SubmitForm)
                {

                    vm.Description = vac.Description;
                    vm.VacRef = vac.VacRef;
                    vm.ValidityPeriod = vac.ValidityPeriod;
                    vm.EndDate = (DateTime)vac.EndDate;
                    vm.PublishDate = (DateTime)vac.PublishDate;

                    return View(vm);
                }

                //if not action selected then bail out
                if (vm.PublishAction == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No action specified";
                    return View();
                }
                //if action is Publish then publish date is now
                if (vm.PublishAction == "Publish")
                {
                    vac.PublishDate = DateTime.Now;
                    vac.ValidityPeriod = vac.ValidityPeriod;
                    //vac.EndDate = DateTime.Now.AddDays((double)vm.ValidityPeriod);
                    vac.EndDate = ORSDataProvider.CalculateEndDate(DateTime.Today, (double)vm.ValidityPeriod);
                    vac.Status = "Published";

                }

                if (vm.PublishAction == "Future Publish")
                {
                    //check if the publish date is in future
                    if ((DateTime.Compare((DateTime)vm.PublishDate, DateTime.Now) < 0) || (DateTime.Compare((DateTime)vm.PublishDate, DateTime.Now) == 0))
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The publish date must be in the future for the vacancy to be future published";
                        return View(vm);
                    }

                    vac.ValidityPeriod = vm.ValidityPeriod;
                    //vac.EndDate = DateTime.Now.AddDays((double)vm.ValidityPeriod);
                    vac.EndDate = ORSDataProvider.CalculateEndDate((DateTime)vm.PublishDate, (double)vm.ValidityPeriod);
                    vac.Status = "Published";

                }

                db.Entry(vac).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Vacancy " + vac.Description + " published", "Vacancy", (string)Session["CurrentUser"]);

                return RedirectToAction("Details", new { id = vac.VacID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors on the form. Check all values and resubmit";
            }

            return View(vm);
        }


        #endregion Vacancy Publication

        #region Applications
        /// <summary>
        /// Listing of applications submitted for a selected vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        [CustomAuthorize("Vac_Applications")]
        public async Task<ActionResult> Applications(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "The selected vacancy was not found. It might have been deleted by another user",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Applications Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error");
            }

            VacAdvertVM vm = new VacAdvertVM
            {
                AvailableSlots = vac.AvailableSlots,
                Description = vac.Description,
                Grade = vac.Grade,
                Purpose = vac.Purpose,
                VacID = vac.VacID,
                VacRef = vac.VacRef, 
                MaximumAge = vac.MaximumAge,
                MinimumAge = vac.MinimumAge,
                DutyStation = vac.DutyStation,
                MinimumWorkExperience =  vac.MinimumWorkExperience,
                ReportingTo = vac.ReportingTo,
                SalaryScale = vac.SalaryScale,
                PublishDate = vac.PublishDate,
                EndDate = vac.EndDate
            };

            ViewBag.VacID = id;

            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvVacAppnPartial(int id)
        {
        
            var model = from m in db.vAppnShortlistings
                        where m.VacID == id
                        select m;

            return PartialView("_gvVacAppnPartial", model.ToList());
        }

        #endregion Applications

        #region Schedules
        /// <summary>
        /// List scheduled interviews for the selected vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>


        [CustomAuthorize("Vac_Schedules")]
        public async Task<ActionResult> Schedules(int id)
        {
            Vac vac = await db.Vacs.FindAsync(id);
            if (vac == null)
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "The selected vacancy was not found. It might have been deleted by another user",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Vac",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Vacancy Applications Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error");
            }

            VacAdvertVM vm = new VacAdvertVM
            {
                AvailableSlots = vac.AvailableSlots,
                Description = vac.Description,
                Grade = vac.Grade,
                Purpose = vac.Purpose,
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                MaximumAge = vac.MaximumAge,
                MinimumAge = vac.MinimumAge,
                DutyStation = vac.DutyStation,
                MinimumWorkExperience = vac.MinimumWorkExperience,
                ReportingTo = vac.ReportingTo,
                SalaryScale = vac.SalaryScale,
                PublishDate = vac.PublishDate,
                EndDate = vac.EndDate
            };

            ViewBag.VacID = id;

            return View(vm);


        }

        [ValidateInput(false)]
        public ActionResult gvVacSchedulePartial(int id)
        {
            var model = from m in db.Interviews
                        from n in db.InterviewSchedules
                        where m.VacID == id && m.InterviewID == n.InterviewID
                        select n;
            //ViewBag.InterviewID = id;
            return PartialView("_gvVacSchedulePartial", model.ToList());
        }

        #endregion Schedules

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }



        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        
    }
}

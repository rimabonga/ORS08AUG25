using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using System.Threading.Tasks;

namespace ORS.Controllers
{
    [NoCache]
    public class HomeController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        
        public ActionResult ContentLeftPartial()
        {
            int roleID = 0;
            if (Session["RoleID"] != null)
            {
                roleID = (int)Session["RoleID"];
            }
            ViewBag.RoleID = roleID;
            
            VMenuCollection menuCollection = ORS.Models.VCommon.GetRootCategories(roleID);
            return PartialView("_ContentLeftPartialView", menuCollection);
        }


        /// <summary>
        /// Before authentication only external vacancies to be given. After authentication the cases 
        /// displayed depend on whether the user is internal or external. Only active published jobs are shown
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {

            
            //check for any user that did not signout on this browser and sign them out
            if (User.Identity.IsAuthenticated)
            {
                if (Session["RoleID"] == null)
                {
                    return RedirectToAction("LogOff", "Account");
                }
            }
            //set global session constants
            //Session["CurrentUser"] = "annambozo@gmail.com";
            //Session["CurrentEmail"] = "annambozo@gmail.com";
            Session["Shortlist"] = new List<int>();
            Session["Shortlisted"] = new List<int>();
            Session["Schedulelist"] = new List<int>();
            Session["Applicantlist"] = new List<int>();
            
            Session["SelectedList"] = "";
            AppnSearchVM vm = new AppnSearchVM();
            Session["SelectCriteria"] = vm;

            //AppnShortlistedVM vm1 = new AppnShortlistedVM();
            //Session["ShortlistedCriteria"] = vm1;

            CandidateSearchVM cvm = new CandidateSearchVM();
            Session["SelectCandidateCriteria"] = cvm;
            Session["CandidateSearchList"] = new List<int>();
            Session["Searchlist"] = new List<int>();
            Session["SelectedCandidateID"] = new List<int>();
            Session["WorkflowList"] = new List<int>();
            Session["SelectedCandidates"] = null;
            bool isInternalUser = false;

            Session["ViewApplicants"] = new List<int>();
            Session["ViewIndex"] = 0;

            /*
            List<int> appList = (List<int>)Session["ViewApplicants"];
            if (appList.Count() == 0)
            {
                appList.Add(1010);
                appList.Add(2015);
                appList.Add(4030);
                appList.Add(4036);
            }
            */
            if (Session["CurrentUser"] == null)
            {
                ViewBag.IsAuthenticated = false;
            }
            else
            {
                isInternalUser = (bool)Session["IsInternalUser"];
                ViewBag.IsAuthenticated = true;
                SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);
            }


            if (isInternalUser)
            {
                var model = from m in db.Vacs
                            where m.Status == "Published" && DateTime.Now >= m.PublishDate && DateTime.Now <= m.EndDate &&
                            (m.TargetAudience == "All" || m.TargetAudience == "Internal")
                            select new VacAdvertVM
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                AvailableSlots = m.AvailableSlots,
                                Description = m.Description,
                                Grade = m.Grade,
                                Purpose = m.Purpose,
                                EndDate = m.EndDate
                               

                            };
                return View(model.ToList());
            }
            else
            {
                var model1 = from m in db.Vacs
                            where m.Status == "Published" && DateTime.Now >= m.PublishDate && DateTime.Now <= m.EndDate &&
                            (m.TargetAudience == "All" || m.TargetAudience == "External")
                            select new VacAdvertVM
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                AvailableSlots = m.AvailableSlots,
                                Description = m.Description,
                                Grade = m.Grade,
                               
                                EmploymentTerms = m.EmploymentTerms,
                                EndDate = m.EndDate,
                                Purpose = m.Purpose
                                

                            };
                return View(model1.ToList());
            }
            

            

            
        }

        public ActionResult GridViewPartialView() 
        {
            // DXCOMMENT: Pass a data model for GridView in the PartialView method's second parameter
            return PartialView("GridViewPartialView", NorthwindDataProvider.GetCustomers());
        }

       

        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult cvJobsPartial()
        {
            //var model = db1.VacAdvertVMs;
            var x = Request.Params["selectedValues"];

            if (x != null)
            {
                string[] y = x.Split(',');

                return RedirectToAction("JobDetails","Home", new { id = y[0] });
            }


            bool isInternalUser = false;

            if (Session["CurrentUser"] == null)
            {
                ViewBag.IsAuthenticated = false;
            }
            else
            {
                isInternalUser = (bool)Session["IsInternalUser"];
                ViewBag.IsAuthenticated = true;
            }


            if (isInternalUser)
            {
                var model = from m in db.Vacs
                            where m.Status == "Published" && DateTime.Now >= m.PublishDate && DateTime.Now <= m.EndDate &&
                            (m.TargetAudience == "All" || m.TargetAudience == "Internal")
                            select new VacAdvertVM
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                AvailableSlots = m.AvailableSlots,
                                Description = m.Description,
                                Grade = m.Grade,
                                Purpose = m.Purpose,
                                EndDate = m.EndDate
                            };
                return PartialView("_cvJobsPartial", model.ToList());
            }
            else
            {

                var model1 = from m in db.Vacs
                            where m.Status == "Published" && DateTime.Now >= m.PublishDate && DateTime.Now <= m.EndDate &&
                            (m.TargetAudience == "All" || m.TargetAudience == "External")
                            select new VacAdvertVM
                            {
                                VacID = m.VacID,
                                VacRef = m.VacRef,
                                AvailableSlots = m.AvailableSlots,
                                Description = m.Description,
                                Grade = m.Grade,
                                Purpose = m.Purpose,
                                EndDate = m.EndDate

                            };
                return PartialView("_cvJobsPartial", model1.ToList());
            }


/*
            var model = from m in db.Vacs
                        where m.Status == "Published" && DateTime.Now >= m.PublishDate && DateTime.Now <= m.EndDate
                        select new VacAdvertVM
                        {
                            VacID = m.VacID,
                            VacRef = m.VacRef,
                            AvailableSlots = m.AvailableSlots,
                            Description = m.Description,
                            Grade = m.Grade,
                            Purpose = m.Purpose

                        };
            */


        }

        public ActionResult JobDetails(int id)
        {

            Vac vac = db.Vacs.Find(id);

            if (vac == null)
                return HttpNotFound();

            List<VacQualfnVM> mlst = ORSDataProvider.GetVacancyQualifications(id);
            List<VacQualfnVM> plst = ORSDataProvider.GetVacancyProfQualifications(id);
            List<VacMajorVM> clst = ORSDataProvider.GetVacancyCourses(id);
            JobDetailVM vm = new JobDetailVM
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
                EndDate = vac.EndDate,
                EligibleQualifications = mlst,
                EligibleProfCourses = plst,
                EligibleCourses = clst,
                EligibleCompetences = ORSDataProvider.GetVacancyCompetences(id)
            };
            if (Session["CurrentUser"] == null)
            {
                ViewBag.IsAuthenticated = false;
            }
            else
            {
                ViewBag.IsAuthenticated = true;
            }

            return View(vm);
        }

        [ValidateInput(false)]
        public ActionResult gvVacQualfnPartial(int id)
        {
            //var model = db.VacQualfns;

            var model = from m in db.VacQualfns
                        where m.VacID == id
                        select m;
            return PartialView("_gvVacQualfnPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvVacMajorPartial(int id)
        {
            //var model = db.VacMajors;
            var model = from m in db.VacMajors
                        where m.VacID == id
                        select m;
            return PartialView("_gvVacMajorPartial", model.ToList());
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

        [ValidateInput(false)]
        public ActionResult gvVacProfQualfnPartial(int id)
        {
            //var model = db.VacProfQualfns;
            var model = from m in db.VacProfQualfns
                        where m.VacID == id
                        select m;
            return PartialView("_gvVacProfQualfnPartial", model.ToList());
        }

        #region Notifications

        public ActionResult Notifications()
        {
            /*
            var strUser = (string)Session["CurrentUser"];

            var model = from m in db.Notifications
                        where m.Username == strUser
                        select m;
            */
            ViewBag.IsAdmin = ORSDataProvider.IsSysAdmin((string)Session["CurrentUser"]);
            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvNotificationPartial()
        {
            string user = (string)Session["CurrentUser"];
            var model = from m in db.Notifications
                        where (m.Username == user || m.CreatedBy == user ) && m.Status == "Active"
                        select m;
            return PartialView("_gvNotificationPartial", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvNotificationPartialAddNew(ORS.Models.Notification item)
        {
            var model = db.Notifications;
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
            return PartialView("_gvNotificationPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvNotificationPartialUpdate(ORS.Models.Notification item)
        {
            var model = db.Notifications;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.Id == item.Id);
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
            return PartialView("_gvNotificationPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvNotificationPartialDelete(System.Int32 Id)
        {
            var model = db.Notifications;
            if (Id >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.Id == Id);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvNotificationPartial", model.ToList());
        }
        #endregion Notifications

        #region Helpers

        private string GetIPAddress()
        {
            string hostName = System.Net.Dns.GetHostName();
            string ipAddresses = "";
            System.Net.IPAddress[] ff = System.Net.Dns.GetHostEntry(hostName).AddressList;
            for (int i = 0; i < ff.Count(); i++)
            {
                ipAddresses = ipAddresses + "; " + ff[i].ToString();

            }
            return ipAddresses;

        }


        #endregion Helpers


    }
}
using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using DevExpress.Web;
using System.Data.Entity;
using System.Data.Entity.Validation;
using ORS.Attributes;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.AspNet.Identity;
using Serilog;
using System.Threading.Tasks;

namespace ORS.Controllers
{
    public class AppnController : Controller
    {



        private BORDBEntities db = new BORDBEntities();

        #region Reports
        [CustomAuthorize("Appn_ApplicationsByVacancyReport")]
        public ActionResult ApplicationsByVacancyReport()
        {
            return View();
        }

        #endregion Reports


        #region Applicant Details
        [CustomAuthorize("Appn_ApplicantDetails")]
        public ActionResult ApplicantDetails(int? id)
        {
            
            if (id == null)
            {
                //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return HttpNotFound();
            }

            List<int> appList = (List<int>)Session["ViewApplicants"];
            if (appList.Count() == 0)
            {
                return HttpNotFound();
            }

            Session["ViewIndex"] = appList.IndexOf((int)id);
            
            Appn candidate = db.Appns.Find(id);
            if (candidate == null)
            {
                return HttpNotFound();
            }

            AppnVM cand = new AppnVM
            {
                CandidateID = candidate.CandidateID,
                Surname = candidate.Surname,
                FirstName = candidate.FirstName,
                MiddleName = candidate.MiddleName,
                Gender = candidate.Gender,
                BirthDate = candidate.BirthDate,
                Email = candidate.Email,
                Phone = candidate.Phone,
                ResidentialAddress = candidate.ResidentialAddress,
                PostalAddress = candidate.PostalAddress,
                City = candidate.City,
                NationalID = candidate.NationalID,
                PassportNo = candidate.PassportNo,
                Nationality = candidate.Nationality,
                Portrait = candidate.Portrait,
                AppnID = candidate.AppnID,
            };

            //store the Candidate ID
            Session["AppnID"] = id;
            ViewBag.CandidateID = cand.CandidateID;

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(cand);
        }



        [ValidateInput(false)]
        public ActionResult gvInstnPartial(int? id)
        {

            if (id == null)
            {
                id = (int)Session["AppnID"];
            }
            var model = from m in db.AppnInstns
                        where m.AppnID == id
                        select m;
            return PartialView("_gvInstnPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvQualfnPartial(int? id)
        {
            if (id == null)
            {
                id = (int)Session["AppnID"];
            }
            // var model = db.Qualfns;
            var model = from m in db.AppnQualfns
                        where m.AppnID == id
                        select m;
            return PartialView("_gvQualfnPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvPublicationPartial(int? id)
        {
            if (id == null)
            {
                id = (int)Session["AppnID"];
            }
            //var model = db.Publications;
            var model = from m in db.AppnPublications
                        where m.AppnID == id
                        select m;
            return PartialView("_gvPublicationPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvEmplmtDetailPartial(int? id)
        {
            if (id == null)
            {
                id = (int)Session["AppnID"];
            }
            
            //var model = db.Emplmts;
            var model = from m in db.AppnEmplmts
                        from n in db.AppnEmplmtDetails
                        where m.AppnID == id && m.LinkEmplmtID == n.EmplmtID
                        select new { 
                        n.DetailID,
                        n.Job,
                        n.Position,
                        n.EmplmtStartDate,
                        n.EmplmtEndDate,
                        n.Responsibilities,
                        m.AppnID,
                        m.Employer,
                        m.EmployerType,
                        m.TerminationReason
                        };
            return PartialView("_gvEmplmtDetailPartial", model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvRefereePartial(int? id)
        {

            if (id == null)
            {
                id = (int)Session["AppnID"];
            }
            var model = from m in db.AppnReferees
                        where m.AppnID == id
                        select m;
            return PartialView("_gvRefereePartial", model.ToList());
        }
        #endregion Applicant Details

        #region Exporting
        [CustomAuthorize("Appn_Export")]
        public ActionResult Export()
        {
            List<int> listCommon = new List<int>();
            List<string> appnQualfnList = ORSDataProvider.GetAppnQualfns();

            var model = from m in db.vAppnShortlistings
                        from q in appnQualfnList
                        where m.AppnID == 0 && q.StartsWith(m.AppnID.ToString() + ";")
                        select new AppnQfnList
                        {
                            AppnID = m.AppnID,
                            VacRef = m.VacRef,
                            Description = m.Description,
                            Surname = m.Surname,
                            FirstName = m.FirstName,
                            BirthDate = m.BirthDate,
                            SumOfExperience = m.SumOfExperience,
                            Age = m.Age,
                            TSelected = m.TSelected,
                            FSelected = m.FSelected,
                            QualfnList = q
                        };

            if (Session["ExportList"] != null)
            {
                listCommon = (List<int>)Session["ExportList"];

                model = from m in db.vAppnShortlistings
                        from n in listCommon
                        from q in appnQualfnList
                        where m.AppnID == n && q.StartsWith(m.AppnID.ToString() + ";")
                        select new AppnQfnList
                        {
                            AppnID = m.AppnID,
                            VacRef = m.VacRef,
                            Description = m.Description,
                            Surname = m.Surname,
                            FirstName = m.FirstName,
                            BirthDate = m.BirthDate,
                            SumOfExperience = m.SumOfExperience,
                            Age = m.Age,
                            TSelected = m.TSelected,
                            FSelected = m.FSelected,
                            QualfnList = q
                        };

            }
            return View(model.ToList());
        }
        public ActionResult ExportPartial()
        {
            List<int> listCommon = new List<int>();
            List<string> appnQualfnList = ORSDataProvider.GetAppnQualfns();

            var model = from m in db.vAppnShortlistings
                        from q in appnQualfnList
                        where m.AppnID == 0 && q.StartsWith(m.AppnID.ToString() + ";")
                        select new
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected,
                            QualfnList = q
                        };

            if (Session["ExportList"] != null)
            {
                listCommon = (List<int>)Session["ExportList"];

                model = from m in db.vAppnShortlistings
                        from n in listCommon
                        from q in appnQualfnList
                        where m.AppnID == n && q.StartsWith(m.AppnID.ToString() + ";")
                        select new
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected,
                            QualfnList = q
                        };

            }
            return PartialView("_ExportPartial", model.ToList());
        }

        #endregion Exporting


        #region Application Search

        [ValidateInput(false)]
        public ActionResult gvAppnSearchPartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;
            List<string> appnQualfnList = ORSDataProvider.GetAllAppnQualfns();
            /*
            var model = from m in db.vAppnShortlistings
                        where m.AppnID == 0
                        select m;
            */


            //check if there are any filtered items
            if (Session["Searchlist"] != null)
            {
                List<int> listCommon = (List<int>)Session["Searchlist"];
                if (listCommon.Count() > 0)
                {
                    /*
                    model = from m in db.vAppnShortlistings
                            from n in listCommon.ToList()
                            where m.AppnID == n
                            select m;
                    */
                    var model1 = from m in db.vAppnShortlistings
                                 from n in listCommon
                                 from q in appnQualfnList
                                 where m.AppnID == n && q.StartsWith(m.AppnID.ToString() + ";")
                                 select new
                                 {
                                     m.AppnID,
                                     m.VacRef,
                                     m.Description,
                                     m.Surname,
                                     m.FirstName,
                                     m.BirthDate,
                                     m.SumOfExperience,
                                     m.Age,
                                     m.TSelected,
                                     m.FSelected,
                                     QualfnList = q,
                                     m.Status,
                                     m.StageStatus
                                 };
                    return PartialView("_gvAppnSearchPartial", model1.ToList());
                }
            }

            var model = from m in db.vAppnShortlistings
                        from q in appnQualfnList
                        where m.AppnID == 0 && q.StartsWith(m.AppnID.ToString() + ";")
                        select new
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected,
                            QualfnList = q,
                            m.Status,
                            m.StageStatus
                        };

            return PartialView("_gvAppnSearchPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvAppnAllPartial()
        {

            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;
            List<string> appnQualfnList = ORSDataProvider.GetAllAppnQualfns();
            /*
            var model = from m in db.vAppnShortlistings
                        where m.AppnID == 0
                        select m;
            */

            var model = from m in db.vAppnShortlistings
                        from q in appnQualfnList
                        where q.StartsWith(m.AppnID.ToString() + ";")
                        select new
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected,
                            QualfnList = q,
                            m.Status,
                            m.StageStatus
                        };

            return PartialView("_gvAppnAllPartial", model.ToList());
        }


        [CustomAuthorize("Appn_Index")]
        public ActionResult Index()
        {
            return View();
        }


        [CustomAuthorize("Appn_Applications")]
        public ActionResult Applications(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("SelectSearchVacancy");
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            AppnSearchVM vm = (AppnSearchVM)Session["SelectCriteria"];
            vm.VacID = id;
            vm.VacancyName = ORSDataProvider.GetVacancyName((int)id);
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

        public async Task<ActionResult> Applications(AppnSearchVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {
                vm.VacancyName = ORSDataProvider.GetVacancyName((int)vm.VacID);
                Session["SelectCriteria"] = vm;  //keep the select criteria
                var appns = db.vAppnShortlistings;
                var appnQualfns = db.AppnQualfns;
                var appnCourses = db.AppnMajors;
                var equivalents = db.vApprovedEquivalents;
                //var appnExperience = db.vCandidateExperiences;
                var appnComp = db.AppnCompetences;
                int minimumCandidateAge = ORSDataProvider.GetMinimumCandidateAge();

                List<int> listAppnID = new List<int>();
                List<int> listCommon = new List<int>();
                /*
                                var appnExperience = db.vAllAppnEmplmtDetails
                                    .GroupBy(it => it.AppnID)
                                    .Select(it => new { TotalExperience = it.Sum(b => b.Experience), keyAppnID = it.Key })
                                    .OrderBy(it => it.keyAppnID)
                                    .ToList();
                */               //list of see

                if (vm.SelectedAction == "Search")
                {
                    //search in all applications
                    listCommon = await (from m in appns
                                  select m.AppnID).ToListAsync();

                    if (vm.VacID != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.VacID == vm.VacID
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    if (vm.ProcessSubset == "Shortlisted")
                    {
                        listAppnID = await (from m in appns
                                      where (bool)m.FSelected
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    if (vm.ProcessSubset == "Not Shortlisted")
                    {
                        listAppnID = await (from m in appns
                                      where !(bool)m.FSelected
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //by status
                    if (vm.Status != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Status == vm.Status
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //by surname
                    if (vm.Surname != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Surname == vm.Surname
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //by first name
                    if (vm.FirstName != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.FirstName == vm.FirstName
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if qualification is selected then search among qualifications
                    if (vm.Award != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.AppnID == n.AppnID && n.Award == vm.Award
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.Distinctions != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.AppnID == n.AppnID && n.Distinctions >= vm.Distinctions
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.Credits != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.AppnID == n.AppnID && n.Credits >= vm.Credits
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.PrincipalPasses != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.AppnID == n.AppnID && n.PrincipalPasses >= vm.PrincipalPasses
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }



                    //if the minimum age is indicated
                    if (vm.MinAge != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Age >= vm.MinAge && m.Age >= minimumCandidateAge
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if the maximum age is given
                    if (vm.MaxAge != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Age <= vm.MaxAge && m.Age >= minimumCandidateAge
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if the experience is given
                    if (vm.Experience != null)
                    {
                        int experience = Convert.ToInt32(vm.Experience);

                        listAppnID = await (from m in appns
                                      where m.SumOfExperience >= experience
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    //if a course is selected
                    if (vm.Course != null)
                    {

                        listAppnID = await (from m in appns
                                      from n in appnCourses
                                      where n.AppnID == m.AppnID && n.Course == vm.Course
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if a course equivalent is selected
                    if (vm.CourseEquivalent != null)
                    {

                        listAppnID = await (from m in appns
                                      from n in appnCourses
                                      from q in equivalents
                                      where n.AppnID == m.AppnID && n.Course == q.Course && q.CourseEquivalent == vm.CourseEquivalent && n.Course != vm.CourseEquivalent
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }


                    //if a major is given
                    if (vm.Major != null)
                    {

                        listAppnID = await (from m in appns
                                      from n in appnCourses
                                      where n.AppnID == m.AppnID && n.Major == vm.Major
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    if (vm.Competence != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnComp
                                      where n.AppnID == m.AppnID && n.Competence == vm.Competence
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by gender
                    if (vm.Gender != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Gender == vm.Gender
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by academic level
                    if (vm.AcademicLevel != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.AppnID == n.AppnID && n.AcademicLevel == vm.AcademicLevel
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by minimum GPA
                    if (vm.MinGPA != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.AppnID == n.AppnID && n.GPA >= vm.MinGPA
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //store the shortlist
                    Session["Searchlist"] = listCommon;
                }



                //send a message to selected appns
                if (vm.SelectedAction == "Notify")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }

                    //convert the SelectedAppnID string list to List<int>
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');


                    var model3 = await (from m in db.vAppnShortlistings
                                  from n in slist.ToList()
                                  where m.AppnID == n
                                  select m.CandidateID).ToListAsync();

                    var candList = ORSDataProvider.ListIntToString(model3, ',');

                    Session["SelectedCandidateID"] = candList;
                    return RedirectToAction("BulkCreate", "Notification");

                }

                //blacklist an application - irreversible action. The selected applications are closed with status 'Blacklisted'
                if (vm.SelectedAction == "Blacklist")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }

                    //convert the SelectedAppnID string list to List<int>
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                    for (int i = 0; i < slist.Count(); i++)
                    {
                        Appn appn = db.Appns.Find(slist[i]);

                        appn.Status = "Blacklisted";

                        db.Entry(appn).State = EntityState.Modified;
                        //db.SaveChanges();

                        try
                        {
                            db.SaveChanges();
                            //log the event
                            //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Some applications were removed from shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);
                            //log the event
                            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + appn.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(appn.AppnID) + " was blacklisted for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);

                        }
                        catch (DbEntityValidationException e)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The requested changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                            Log.Error(e, "Failure to save. Applications - AppnController");
                            return View(vm);
                        }
                    }
                }


                //close the selected appns -  irreversible action. 
                if (vm.SelectedAction == "Close")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }

                    //convert the SelectedAppnID string list to List<int>
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                    for (int i = 0; i < slist.Count(); i++)
                    {
                        Appn appn = db.Appns.Find(slist[i]);

                        appn.Status = "Closed";

                        db.Entry(appn).State = EntityState.Modified;
                        //db.SaveChanges();

                        try
                        {
                            db.SaveChanges();
                            //log the event
                            //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Some applications were removed from shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);
                            //log the event
                            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + appn.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(appn.AppnID) + " was closed for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);

                        }
                        catch (DbEntityValidationException e)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The requested changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                            Log.Error(e, "Failure to save. Applications - AppnController");
                            return View(vm);
                        }
                    }
                }

                //reject the selected appns -  irreversible action. 
                if (vm.SelectedAction == "Reject")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }

                    //convert the SelectedAppnID string list to List<int>
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                    for (int i = 0; i < slist.Count(); i++)
                    {
                        Appn appn = db.Appns.Find(slist[i]);

                        appn.Status = "Rejected";

                        db.Entry(appn).State = EntityState.Modified;
                        //db.SaveChanges();

                        try
                        {
                            db.SaveChanges();
                            //log the event
                            //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Some applications were removed from shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);
                            //log the event
                            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + appn.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(appn.AppnID) + " was rejected for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);

                        }
                        catch (DbEntityValidationException e)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The requested changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                            Log.Error(e, "Failure to save. Applications - AppnController");
                            return View(vm);
                        }
                    }
                }

                //export all 
                if (vm.SelectedAction == "Export All")
                {
                    if (Session["Searchlist"] != null)
                    {
                        Session["ExportList"] = Session["Searchlist"];
                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }
                //export selection only
                if (vm.SelectedAction == "Export Selection")
                {
                    if (vm.SelectedAppnID != null)
                    {
                        Session["Exportlist"] = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";
                }

                if (vm.SelectedAction == "View")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');
                    Session["ViewApplicants"] = slist;
                    Session["ViewIndex"] = 0;
                    return RedirectToAction("ApplicantDetails", new { id = slist[0] });

                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            //set page selection mode

            return View(vm);
        }


        public ActionResult ClearSearch()
        {
            Session["Searchlist"] = new List<int>();
            TempData["Cleared"] = true;
            TempData["ErrorMessage"] = "Search criteria have been cleared";
            TempData["ProcessResult"] = true;
            return RedirectToAction("Index");

        }

        #endregion Application Search


        #region Application Shortlisting
        /// <summary>
        /// Opens the application search page for applications
        /// User enters the search criteria and submits. A search is performed and the eligible applications are returned
        /// in a partial view
        /// </summary>
        /// <returns></returns>
        // GET: Appn


        [CustomAuthorize("Appn_Shortlisting")]
        public ActionResult Shortlisting()
        {
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            AppnSearchVM vm = (AppnSearchVM)Session["SelectCriteria"];  //the SelectCriteria session variable is initialized in Home controller and is required to store search criteria between searches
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

        public async Task<ActionResult> Shortlisting(AppnSearchVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {
                Session["SelectCriteria"] = vm;  //keep the select criteria
                var appns = db.vAppnShortlistings;
                var appnQualfns = db.AppnQualfns;
                var appnCourses = db.AppnMajors;
                var equivalents = db.vApprovedEquivalents;
                var courseEquivalents = db.vApprovedEquivalents;
                //var appnExperience = db.vCandidateExperiences;
                var appnComp = db.AppnCompetences;
                int minimumCandidateAge = ORSDataProvider.GetMinimumCandidateAge();

                List<int> listAppnID = new List<int>();
                List<int> listAppnID1 = new List<int>();

                List<int> listCommon = new List<int>();
                List<int> listException = new List<int>();

                if (vm.Refresh == 1)
                {
                    vm.Refresh = 0;
                    return View(vm);
                }
/*
                var appnExperience = db.vAllAppnEmplmtDetails
                    .GroupBy(it => it.AppnID)
                    .Select(it => new { TotalExperience = it.Sum(b => b.Experience), keyAppnID = it.Key })
                    .OrderBy(it => it.keyAppnID)
                    .ToList();
*/               //list of see


                //search in applications first
                if (vm.VacID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The vacancy is required. Please select a vacancy to continue";
                    return View(vm);
                }

                if (vm.SelectedAction == "Clear Shortlist")  //if the action is to clear the shortlist, then update
                {
                    //Appn ap = db.Appns.FirstOrDefault(it => it.TSelected == true && it.VacID == vm.VacID);
                    //if there is a selected appn list then those items should be the ones cleared otherwise all should be cleared
                    if (vm.SelectedAppnID == null)
                    {
                        var model = await (from m in db.Appns
                                    where m.VacID == vm.VacID && m.Status == "Received" && m.StageStatus == "Shortlisting" && !(bool)m.FSelected
                                    && (bool)m.TSelected
                                    select m).ToListAsync();

                        for (int i = 0; i < model.Count; i++)
                        {
                            Appn ap = model[i];
                            ap.TSelected = false;
                            ap.LastUpdatedBy = (string)Session["CurrentUser"];
                            ap.LastUpdateDate = DateTime.Now;
                            db.Entry(ap).State = EntityState.Modified;

                            try
                            {
                                db.SaveChanges();
                                //log the event
                                //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Some applications were removed from shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);
                                //log the event
                                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + ap.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(ap.AppnID) + " was was removed from the shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);

                            }
                            catch (DbEntityValidationException e)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The requested changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                                Log.Error(e, "Failure to save. Clear Shortlist. Shortlisting - AppnController");
                                return View(vm);
                            }
                        }

                    }
                    else
                    {
                        var selectedAppns = vm.SelectedAppnID.Split(',');//get the selected items
                        for (int i = 0; i < selectedAppns.Length; i++)
                        {
                            var apnID = Convert.ToInt32(selectedAppns[i]);
                            Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID);

                            if (ap != null)
                            {
                                ap.TSelected = false;
                                ap.LastUpdateDate = DateTime.Now;
                                ap.LastUpdatedBy = (string)Session["CurrentUser"];
                                db.Entry(ap).State = EntityState.Modified;

                                try
                                {
                                    db.SaveChanges();

                                    //log the event
                                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + ap.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(ap.AppnID) + " was was removed from the shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);

                                }
                                catch (Exception e)
                                {
                                    ViewBag.ProcessResult = false;
                                    ViewBag.ErrorMessage = "Some changes could not be saved! Rectify the issues and try again. Error: " + e.Message;
                                    Log.Error(e, "Failure to save changes. Clear Shortlist Shortlisting - AppnController");
                                    return View(vm);
                                }

                            }
                        }

                    }
                        

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "The shortlisted items have been cleared. You can restart the process";
                    return View(vm);

                }

                if (vm.SelectedAction == "Blacklist")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }

                    //convert the SelectedAppnID string list to List<int>
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                    for (int i = 0; i < slist.Count(); i++)
                    {
                        Appn appn = db.Appns.Find(slist[i]);

                        appn.Status = "Blacklisted";

                        db.Entry(appn).State = EntityState.Modified;
                        //db.SaveChanges();

                        try
                        {
                            db.SaveChanges();
                            //log the event
                            //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Some applications were removed from shortlist for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);
                            //log the event
                            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + appn.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(appn.AppnID) + " was blacklisted for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);

                        }
                        catch (DbEntityValidationException e)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The requested changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                            Log.Error(e, "Failure to save. Blacklist: Shortlisting - AppnController");
                            return View(vm);
                        }
                    }
                }



                if (vm.SelectedAction == "Final Shortlist") //this comfirms all the TSelected items
                {

                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There were no selected applications. Please select an application to shortlist";
                        return View(vm);
                    }

                    //process the selected items
                    //string l = vm.SelectedAppnID;  //get the string of selected items
                    var selectedAppns = vm.SelectedAppnID.Split(',');  //split it into a string array

                    var model = await (from m in db.Appns
                                 from n in selectedAppns
                                where m.AppnID.ToString() == n && m.VacID == vm.VacID && m.Status == "Received" && m.StageStatus == "Shortlisting" && !(bool)m.FSelected
                                && (bool)m.TSelected                                
                                select m).ToListAsync();
                    int failed = 0;
                    for (int i = 0; i < model.Count; i++)
                    {
                        Appn ap = model[i];
                        ap.FSelected = true;
                        ap.StageStatus = "Shortlisted";
                        ap.LastUpdateDate = DateTime.Now;
                        ap.LastUpdatedBy = (string)Session["CurrentUser"];
                        db.Entry(ap).State = EntityState.Modified;

                        try
                        {

                            db.SaveChanges();
                            //log the event
                            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + ap.AppnID.ToString() + " for " + ORSDataProvider.GetApplicantName(ap.AppnID) + " was finally shortlisted for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);


                        }
                        catch (Exception e)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Some of the changes were not successful! Rectify the issues and try again. Error: " + e.Message;
                            Log.Error(e, "Failure to save. Final Shortlist. Shortlisting - AppnController");
                            return View(vm);
                        }
                    }

                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Final shortlist performed for vacancy Ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID) + " created", "Shortlisting", (string)Session["CurrentUser"]);


                    ViewBag.ProcessResult = true;
                    if (failed == 0)
                    {
                        ViewBag.ErrorMessage = "The shortlisted items have been finally shortlisted";
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "The shortlisted items have been finally shortlisted except for " + failed.ToString() + " items";
                    }
                    
                    return View(vm);

                }

                if (vm.SelectedAction == "Search") //if the action is to simply search without updating
                {
                    if (vm.SelectionStartMode == "New Selection")
                    {
                        listCommon = await (from m in appns
                                      where m.VacID == vm.VacID 
                                      && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && !(bool)m.FSelected
                                      select m.AppnID).ToListAsync();
                    }
                    else if (vm.SelectionStartMode == "Previous Selection")
                    {
                        if (ORSDataProvider.GetTSelectedAppns((int)vm.VacID) == 0)
                        {
                            listCommon = await (from m in appns
                                          where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                          && !(bool)m.FSelected
                                          select m.AppnID).ToListAsync();
                        }
                        else
                        {
                            listCommon = await (from m in appns
                                          where m.VacID == vm.VacID 
                                          && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                          && !(bool)m.FSelected && (bool)m.TSelected
                                          select m.AppnID).ToListAsync();
                        }
                    }
                    

                    //if qualification is selected then search among qualifications

                    if (vm.Award != null)
                    {
                        var selectedAwards = vm.Award.Split(';');
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      from w in selectedAwards
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.AppnID == n.AppnID && (n.Award == w || n.OtherAwardEquivalent == w)
                                      select m.AppnID).ToListAsync();
                        
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                        
                    }

                    if (vm.Distinctions != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.Distinctions >= vm.Distinctions
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.Credits != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.Credits >= vm.Credits
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.PrincipalPasses != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.PrincipalPasses >= vm.PrincipalPasses
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    //if the minimum age is indicated
                    if (vm.MinAge != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.Age >= vm.MinAge && m.Age >= minimumCandidateAge
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if the maximum age is given
                    if (vm.MaxAge != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.Age <= vm.MaxAge && m.Age >= minimumCandidateAge
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if the experience is given
                    if (vm.Experience != null)
                    {
                        int experience = Convert.ToInt32(vm.Experience);

                        listAppnID = await (from m in appns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.SumOfExperience >= experience
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    //if a course is selected
                    if (vm.Course != null)
                    {
                        var selectedCourses = vm.Course.Split(';');

                        listAppnID = await (from m in appns
                                      from n in appnCourses
                                      from s in selectedCourses
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && n.AppnID == m.AppnID && n.Course == s
                                      select m.AppnID).ToListAsync();

                        //search among the equivalents as well
                        listAppnID1 = await (from m in appns
                                       from n in appnCourses
                                       from s in selectedCourses
                                       from q in equivalents
                                       where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                       && n.AppnID == m.AppnID && q.Course == s && q.CourseEquivalent == n.Course
                                       select m.AppnID).ToListAsync();
                        //combine the two lists
                        listAppnID = listAppnID.Union(listAppnID1).ToList();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if a major is given
                    if (vm.Major != null)
                    {

                        listAppnID = await (from m in appns
                                      from n in appnCourses
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && n.AppnID == m.AppnID && n.Major == vm.Major
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    if (vm.Competence != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnComp
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && n.AppnID == m.AppnID && n.Competence == vm.Competence
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by gender
                    if (vm.Gender != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.Gender == vm.Gender
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by academic level
                    if (vm.AcademicLevel != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.AcademicLevel == vm.AcademicLevel
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by minimum GPA
                    if (vm.MinGPA != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.GPA >= vm.MinGPA
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    

                    //store the shortlist
                    Session["Shortlist"] = listCommon;
                    //reset the Selection Start Mode
                    vm.SelectionStartMode = "Previous Selection";
                }

                if (vm.SelectedAction == "Shortlist")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There were no selected applications. Please select an application to shortlist";
                        return View(vm);
                    }

                    //process the selected items
                    //string l = vm.SelectedAppnID;  //get the string of selected items
                    var selectedAppns = vm.SelectedAppnID.Split(',');  //split it into a string array
                    //listCommon = CreateList(vm.SelectedAppnID,  ',' );
                    //listException = null;

                    if (ORSDataProvider.GetTSelectedAppns((int)vm.VacID) == 0)  //if there is no previous selection
                    {
                        for (int i = 0; i < selectedAppns.Count(); i++)
                        {
                            var apnID = Convert.ToInt32(selectedAppns[i]);

                            //build the common list
                            //listCommon.Add(apnID);
                            Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID);

                            if (ap != null)
                            {
                                ap.TSelected = true;
                                ap.LastUpdateDate = DateTime.Now;
                                ap.LastUpdatedBy = (string)Session["CurrentUser"];
                                db.Entry(ap).State = EntityState.Modified;

                                try
                                {
                                    db.SaveChanges();
                                    //log the event
                                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Application " + apnID.ToString() + " for " + ORSDataProvider.GetApplicantName(apnID) +  " was shortlisted for vacancy ref " + ORSDataProvider.GetVacancyRef((int)vm.VacID), "Shortlisting", (string)Session["CurrentUser"]);
                                }
                                catch (Exception e)
                                {
                                    ViewBag.ProcessResult = false;
                                    ViewBag.ErrorMessage = "Some changes could not be saved! Rectify the issues and try again. Error: " + e.Message;
                                    Log.Error(e, "Failure to save. Shortlist. Shortlisting - AppnController");
                                    return View(vm);
                                }
                            }
                        }

                        

                        //store the short list
                        //Session["Shortlist"] = listCommon;
                        Session["Shortlist"] = CreateList(vm.SelectedAppnID, ',');
                    }
                    else //if there is an existing selection then we have to either further refine the selection or add to the selection
                    {
                        //get the list of existing selections
                        listCommon = await (from m in appns
                                      where m.VacID == vm.VacID && m.StageStatus == "Shortlisting" && m.Status == "Received"
                                      && !(bool)m.FSelected && (bool)m.TSelected
                                      select m.AppnID).ToListAsync();

                        List<int> exceptionList = new List<int>();  //the list should contain exceptions
                        List<int> selectedList = new List<int>(); //list of selected items
                        List<int> unionList = new List<int>();

                        //build the list of selected items from the string array
                        for (int i = 0; i < selectedAppns.Count(); i++)
                        {
                            var apnID = Convert.ToInt32(selectedAppns[i]);
                            selectedList.Add(apnID);
                        }
                        
                        //check the operand to determine if to refine or add
                        if (vm.SelectedOperand == "AND") //means previous list is to be refined
                        {
                            //get the exception list from the common list and selected list
                            exceptionList = listCommon.Except(selectedList).ToList();

                            //update the database by clearing the selection from items in the exception list
                            for (int i = 0; i < exceptionList.Count(); i++)
                            {
                                var apnID = exceptionList[i];
                                Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID);

                                if (ap != null)
                                {
                                    ap.TSelected = false;
                                    ap.LastUpdatedBy = (string)Session["CurrentUser"];
                                    ap.LastUpdateDate = DateTime.Now;
                                    db.Entry(ap).State = EntityState.Modified;
                                    try
                                    {
                                        db.SaveChanges();
                                    }
                                    catch(Exception e)
                                    {
                                        Log.Error(e, "Failure to save. Shortlist. Shortlisting - AppnController");
                                        continue;
                                    }
                                }

                            }

                            //for the AND operator the current selected list is the shortlist
                            Session["Shortlist"] = selectedList;
                        }
                        else if (vm.SelectedOperand == "OR")  //means to add the items to the previous ones
                        {
                            //update the database with the new selection 
                            for (int i = 0; i < selectedList.Count(); i++)
                            {
                                var apnID = selectedList[i];
                                Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID);

                                if (ap != null)
                                {
                                    ap.TSelected = true;
                                    ap.LastUpdatedBy = (string)Session["CurrentUser"];
                                    ap.LastUpdateDate = DateTime.Now;
                                    db.Entry(ap).State = EntityState.Modified;
                                    
                                    try
                                    {
                                        db.SaveChanges();
                                    }
                                    catch (Exception e)
                                    {
                                         Log.Error(e, "Failure to save. Shortlist. Shortlisting - AppnController");
                                       continue;
                                    }
                                }

                            }

                            //for the OR operator the shortlist is rebuilt from the database
                            unionList = listCommon.Union(selectedList).ToList();

                            Session["Shortlist"] = unionList;
                        }

                        
                    }
                }

                //schedule selected appns for an interview
                if (vm.SelectedAction == "Schedule")
                {
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected applications were found";
                        return View(vm);
                    }

                    //convert the SelectedAppnID string list to List<int>
                    List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');


                    var model3 = await (from m in db.vAppnShortlistings
                                  from n in slist.ToList()
                                  where m.AppnID == n
                                  select m.CandidateID).ToListAsync();

                    var candList = ORSDataProvider.ListIntToString(model3, ',');

                    Session["SelectedCandidateID"] = candList;

                    return RedirectToAction("Schedule", "InterviewSchedule");


                }

                //export all 
                if (vm.SelectedAction == "Export All")
                {
                    if (Session["Shortlist"] != null)
                    {
                        Session["ExportList"] = Session["Shortlist"];
                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }
                //export selection only
                if (vm.SelectedAction == "Export Selection")
                {
                    if (vm.SelectedAppnID != null)
                    {
                        Session["Exportlist"] = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }




            }
            //set page selection mode

            return View(vm);
        }



        public ActionResult ClearShortlist(string id)
        {
            AppnSearchVM vm = new AppnSearchVM();
            Session["SelectCriteria"] = vm;
            Session["Shortlist"] = new List<int>();
            TempData["Cleared"] = true;
            TempData["ErrorMessage"] = "Search criteria have been cleared";
            TempData["ProcessResult"] = true;
            if (id != null)
            {
                return RedirectToAction(id);
            }
            
            return RedirectToAction("Index");


        }

        #endregion Application Shortlisting


        #region Shortlisted Applications
        [CustomAuthorize("Appn_ShortlistedAppn")]
        public ActionResult ShortlistedAppn()
        {

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            //AppnShortlistedVM vm = (AppnShortlistedVM)Session["ShortlistedCriteria"];
            AppnShortVM vm = new AppnShortVM();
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
        public async Task<ActionResult> ShortlistedAppn(AppnShortVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (ModelState.IsValid)
            {
                if (vm.VacRef != null)
                {
                    vm.VacID = ORSDataProvider.GetVacIDFromRef(vm.VacRef);
                }
                Session["ShortlistedCriteria"] = vm;  //keep the select criteria
                var appns = db.vAppnShortlistings;
                var appnQualfns = db.AppnQualfns;
                var appnCourses = db.AppnMajors;
                var equivalents = db.vApprovedEquivalents;
                //var appnExperience = db.vCandidateExperiences;
                var appnComp = db.AppnCompetences;
                int minimumCandidateAge = ORSDataProvider.GetMinimumCandidateAge();

                List<int> listAppnID = new List<int>();
                List<int> listCommon = new List<int>();
                /*
                                var appnExperience = db.vAllAppnEmplmtDetails
                                    .GroupBy(it => it.AppnID)
                                    .Select(it => new { TotalExperience = it.Sum(b => b.Experience), keyAppnID = it.Key })
                                    .OrderBy(it => it.keyAppnID)
                                    .ToList();
                */               //list of see

                //if (!vm.SubmitForm)
                //{
                //    return View(vm);
                //}
                if (vm.AllowSubmission == 0)
                {
                        return View(vm);
                }

                    //search in applications first
                if (vm.VacID == null)
                {
                    listCommon = await (from m in appns
                                  where m.Status == "Received"
                                  && (bool)m.FSelected
                                  select m.AppnID).ToListAsync();
                }
                else
                {
                    listCommon = await (from m in appns
                                  where m.VacID == vm.VacID && m.Status == "Received"
                                  && (bool)m.FSelected
                                  select m.AppnID).ToListAsync();
                }


                if (vm.SelectedAction == "Search") //if the action is to simply search without updating
                {
                    //if qualification is selected then search among qualifications

                    if (vm.Award != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.Award == vm.Award
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.Distinctions != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.Distinctions >= vm.Distinctions
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.Credits != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.Credits >= vm.Credits
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    if (vm.PrincipalPasses != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.PrincipalPasses >= vm.PrincipalPasses
                                      select m.AppnID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    //if the minimum age is indicated
                    if (vm.MinAge != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Status == "Received"
                                      && m.Age >= vm.MinAge && m.Age >= minimumCandidateAge
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if the maximum age is given
                    if (vm.MaxAge != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Status == "Received"
                                      && m.Age <= vm.MaxAge && m.Age >= minimumCandidateAge
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //if the experience is given
                    if (vm.Experience != null)
                    {
                        int experience = Convert.ToInt32(vm.Experience);

                        listAppnID = await (from m in appns
                                      where m.Status == "Received"
                                      && m.SumOfExperience >= experience
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }

                    }

                    //if a course is selected
                    if (vm.Course != null)
                    {

                        listAppnID = await (from m in appns
                                      from n in appnCourses
                                      where m.Status == "Received"
                                      && n.AppnID == m.AppnID && n.Course == vm.Course
                                      select m.AppnID).ToListAsync();

                        //search among the equivalents as well
                        List<int> listAppnID1 = await (from m in appns
                                       from n in appnCourses
                                       from q in equivalents
                                       where m.VacID == vm.VacID && m.Status == "Received"
                                       && n.AppnID == m.AppnID && q.Course == vm.Course && q.CourseEquivalent == n.Course
                                       select m.AppnID).ToListAsync();
                        //combine the two lists
                        listAppnID = listAppnID.Union(listAppnID1).ToList();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    

                    //search by gender
                    if (vm.Gender != null)
                    {
                        listAppnID = await (from m in appns
                                      where m.Status == "Received"
                                      && m.Gender == vm.Gender
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by academic level
                    if (vm.AcademicLevel != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.AcademicLevel == vm.AcademicLevel
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //search by minimum GPA
                    if (vm.MinGPA != null)
                    {
                        listAppnID = await (from m in appns
                                      from n in appnQualfns
                                      where m.Status == "Received"
                                      && m.AppnID == n.AppnID && n.GPA >= vm.MinGPA
                                      select m.AppnID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listAppnID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listAppnID).ToList();
                        }
                        else
                        {
                            listCommon = listAppnID;
                        }
                    }

                    //store the shortlist
                    Session["Shortlisted"] = listCommon;
                }

                //export all 
                if (vm.SelectedAction == "Export All")
                {
                    if (Session["Shortlisted"] != null)
                    {
                        Session["ExportList"] = Session["Shortlisted"];
                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }
                //export selection only
                if (vm.SelectedAction == "Export Selection")
                {
                    if (vm.SelectedAppnID != null)
                    {
                        Session["Exportlist"] = ORSDataProvider.StringToIntList(vm.SelectedAppnID, ',');

                        return RedirectToAction("Export");
                    }

                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Nothing to export";

                }

                

                //notify
                if (vm.SelectedAction == "Notify")
                {
                    if (vm.Message == null || vm.Subject == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The subject and message are required!";
                        return View(vm);
                    }
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There are no selected applicants to notify!";
                        return View(vm);
                    }
                    var selectedAppns = vm.SelectedAppnID.Split(',');
                    int failed = 0;
                    int succeeded = 0;

                    //send notifications

                    for (int i = 0; i < selectedAppns.Count(); i++)
                    {
                        var apnID = Convert.ToInt32(selectedAppns[i]);

                        //build the common list
                        //listCommon.Add(apnID);
                        Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID);
                        Notification n = new Notification
                        {
                            Message = vm.Message,
                            MessageType = "Notice",
                            NotificationDate = DateTime.Now,
                            ReadStatus = false,
                            Subject = vm.Subject,
                            Username = ap.Email,
                            UserID = ap.CandidateID,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"],
                            Status = "Active"
                            
                        };
                        db.Notifications.Add(n);
                        try
                        { 
                            db.SaveChanges();
                            succeeded++;
                        }
                        catch(Exception ex) 
                        {
                            failed++;
                            db.Notifications.Remove(n);
                            Log.Error(ex, "Failed to save notification. ShortlistedAppn - AppnController");
                        }
                    }

                    //if email is on then send by email as well
                    if (SecurityDataProvider.EmailOn())
                    {
                        for (int i = 0; i < selectedAppns.Count(); i++)
                        {
                            var apnID = Convert.ToInt32(selectedAppns[i]);

                            Appn ap = db.Appns.FirstOrDefault(it => it.AppnID == apnID);
                            NotificationVM n = new NotificationVM
                            {
                                Message = vm.Message,
                                MessageType = "Notice",
                                NotificationDate = DateTime.Now,
                                ReadStatus = false,
                                Subject = vm.Subject,
                                Username = ap.Email,
                                UserID = ap.CandidateID,
                                Status = "Active"
                            };
                            var result =  await SendNotificationsAsync(n);
                            
                        }
                    }

                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = succeeded.ToString() + " applicants were notified. " + failed.ToString() + " applicants could not be notified!";
                    return View(vm);        
                }

                //reject
                if (vm.SelectedAction == "Reject")
                {
                    //if there are no
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There are no selected applications";
                        return View(vm);
                    }
                }

                if (vm.SelectedAction == "Approval")
                {
                    //if there are no
                    if (vm.SelectedAppnID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "There are no selected applications";
                        return View(vm);
                    }
                    Session["VacID"] = vm.VacID;
                    Session["WorkflowList"] = Session["Shortlisted"];
                    return RedirectToAction("BulkCreateWF", "Util");
                }
 
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            //set page selection mode

            return View(vm);
        }


        ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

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
            List<string> appnQualfnList = ORSDataProvider.GetAllAppnQualfns();
            /*
            var model = from m in db1.vAppnShortlistings
                        where m.AssertAccuracy
                        select m;
            */
            

            //check if there are any filtered items
            if (Session["Shortlist"] != null)
            {
                List<int> listCommon = (List<int>)Session["Shortlist"];

                if (listCommon.Count() > 0)
                {
                    /*
                    model = from m in db1.vAppnShortlistings
                            from n in listCommon.ToList()
                            where m.AppnID == n 
                            select m;
                    */

                    var model1 = from m in db.vAppnShortlistings
                            from n in listCommon
                            from q in appnQualfnList
                            where m.AppnID == n && q.StartsWith(m.AppnID.ToString() + ";")
                            select new
                            {
                                m.AppnID,
                                m.VacRef,
                                m.Description,
                                m.Surname,
                                m.FirstName,
                                m.BirthDate,
                                m.SumOfExperience,
                                m.Age,
                                m.TSelected,
                                m.FSelected,
                                QualfnList = q,
                                m.Status,
                                m.StageStatus
                            };
                    return PartialView("_gvAppnPartial", model1.ToList());
                }
                
            }

            var model = from m in db.vAppnShortlistings
                        from q in appnQualfnList
                        where m.AppnID == 0 && q.StartsWith(m.AppnID.ToString() + ";")
                        select new
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected,
                            QualfnList = q,
                            m.Status,
                            m.StageStatus
                        };
            return PartialView("_gvAppnPartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvShortlistedAppnPartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {
            List<string> appnQualfnList = ORSDataProvider.GetAppnQualfns();
            //Session["SelectedList"] = selectedAllIDs;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;
            /*
            var model = from m in db1.vAppnShortlistings
                        from q in appnQualfnList
                        where m.AssertAccuracy && q.StartsWith(m.AppnID.ToString() + ";")
                        select new 
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected,
                            QualfnList = q

                        };
            */
            var model = from m in db1.vAppnShortlistings
                        where m.AssertAccuracy 
                        select new
                        {
                            m.AppnID,
                            m.VacRef,
                            m.Description,
                            m.Surname,
                            m.FirstName,
                            m.BirthDate,
                            m.SumOfExperience,
                            m.Age,
                            m.TSelected,
                            m.FSelected

                        };
            
            //check if there are any filtered items
            if (Session["Shortlisted"] != null)
            {
                List<int> listCommon = (List<int>)Session["Shortlisted"];

                if (listCommon.Count() > 0)
                {
                    /*
                    var model1 = from m in db1.vAppnShortlistings
                            from n in listCommon.ToList()
                            from q in appnQualfnList
                            where m.AppnID == n && q.StartsWith(m.AppnID.ToString() + ";")
                            select new
                            {
                                m.AppnID,
                                m.VacRef,
                                m.Description,
                                m.Surname,
                                m.FirstName,
                                m.BirthDate,
                                m.SumOfExperience,
                                m.Age,
                                m.TSelected,
                                m.FSelected,
                                QualfnList = q
                            };
                    */
                    var model1 = from m in db1.vAppnShortlistings
                                 from n in listCommon.ToList()
                                 where m.AppnID == n
                                 select new
                                 {
                                     m.AppnID,
                                     m.VacRef,
                                     m.Description,
                                     m.Surname,
                                     m.FirstName,
                                     m.BirthDate,
                                     m.SumOfExperience,
                                     m.Age,
                                     m.TSelected,
                                     m.FSelected
                                 };
                    return PartialView("_gvShortlistedAppnPartial", model1.ToList());
                }
                else
                {
                    /*
                    var model2 = from m in db1.vAppnShortlistings
                            from q in appnQualfnList
                            where m.AppnID == 0 && q.StartsWith(m.AppnID.ToString() + ";")
                            select new
                            {
                                m.AppnID,
                                m.VacRef,
                                m.Description,
                                m.Surname,
                                m.FirstName,
                                m.BirthDate,
                                m.SumOfExperience,
                                m.Age,
                                m.TSelected,
                                m.FSelected,
                                QualfnList = q
                            };
                    */
                    var model2 = from m in db1.vAppnShortlistings
                                 where m.AppnID == 0 
                                 select new
                                 {
                                     m.AppnID,
                                     m.VacRef,
                                     m.Description,
                                     m.Surname,
                                     m.FirstName,
                                     m.BirthDate,
                                     m.SumOfExperience,
                                     m.Age,
                                     m.TSelected,
                                     m.FSelected
                                 };
                    return PartialView("_gvShortlistedAppnPartial", model2.ToList());
                }
            
            }

            return PartialView("_gvShortlistedAppnPartial", model.ToList());
        }



        /// <summary>
        /// Lists applications of the specified user
        /// </summary>
        /// <param name="strUser"></param>
        /// <returns></returns>
        /// 
        [CustomAuthorize("Appn_MyAppn")]
        public ActionResult MyAppn()
        {
            string userName = (string)Session["CurrentUser"];
            var model = from m in db.Appns
                        where m.UserName == userName && m.Status == "Received"
                        select m;
            ViewBag.Username = userName;
            return View(model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvMyAppnPartial()
        {
            string userName = (string)Session["CurrentUser"];
            var model = from m in db.Appns
                        from n in db.Vacs
                        where m.UserName == userName && m.VacID == n.VacID
                        select new { 
                        m.AppnID,
                        m.CandidateID,
                        m.CreateDate,
                        m.Status,
                        n.VacID,
                        n.VacRef,
                        n.Description,
                        n.DutyStation,
                        n.EndDate
                        };

            return PartialView("_gvMyAppnPartial", model.ToList());
        }
        //[CustomAuthorize("Appn_CancelMyAppn")]
        public async Task<ActionResult> CancelMyAppn(int id)
        {
            string userName = (string)Session["CurrentUser"];
            var model = await (from m in db.Appns
                         from v in db.Vacs
                        where m.UserName == userName && m.AppnID == id && m.VacID == v.VacID && v.EndDate >= DateTime.Now
                        && m.Status == "Received"
                        select new { 
                        m.AppnID,
                        m.VacID,
                        v.VacRef,
                        v.Description
                        }).FirstOrDefaultAsync();
            if (model == null)
            {
                return HttpNotFound();
            }

            AppnCancelVM vm = new AppnCancelVM
            {
                ConfirmAction = false,
                VacID = model.VacID,
                VacRef = model.VacRef,
                VacancyName = model.Description,
                AppnID = model.AppnID
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CancelMyAppn(AppnCancelVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.ConfirmAction)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please confirm the cancellation to continue!";
                    return View(vm);
                }

                //first make sure the application status is Received and StageStatus is Shortlisting


                //delete from AppnReferees
                var refs = await (from m in db.AppnReferees
                            where m.AppnID == vm.AppnID
                            select m.ReferenceID).ToListAsync();

                for (int i = 0; i < refs.Count(); i++)
                {
                    int refID = refs[i];
                    AppnReferee model = db.AppnReferees.Find(refID);
                    if (model != null)
                    {
                        db.AppnReferees.Remove(model);
                        await db.SaveChangesAsync();


                    };
                }

                //delete from AppnPublications
                var pubs = await (from m in db.AppnPublications
                            where m.AppnID == vm.AppnID
                            select m.PublicationID).ToListAsync();

                for (int i = 0; i < pubs.Count(); i++)
                {
                    int pubID = pubs[i];
                    AppnPublication model = db.AppnPublications.Find(pubID);
                    if (model != null)
                    {
                        db.AppnPublications.Remove(model);
                        await db.SaveChangesAsync();
                    };
                }
                //delete from AppnEmplmtDetails
                var empDets = await (from m in db.AppnEmplmtDetails
                            where m.AppnID == vm.AppnID
                            select m.DetailID).ToListAsync();

                for (int i = 0; i < empDets.Count(); i++)
                {
                    int empDetID = empDets[i];
                    AppnEmplmtDetail model = db.AppnEmplmtDetails.Find(empDetID);
                    if (model != null)
                    {
                        db.AppnEmplmtDetails.Remove(model);
                        await db.SaveChangesAsync();
                    };
                }
                //delete from AppnEmplmts
                var emps = await (from m in db.AppnEmplmts
                               where m.AppnID == vm.AppnID
                               select m.EmplmtID).ToListAsync();

                for (int i = 0; i < emps.Count(); i++)
                {
                    int empID = emps[i];
                    AppnEmplmt model = db.AppnEmplmts.Find(empID);
                    if (model != null)
                    {
                        db.AppnEmplmts.Remove(model);
                        db.SaveChanges();
                    };
                }
                //delete from AppnQualfns
                var qfns = await (from m in db.AppnQualfns
                            where m.AppnID == vm.AppnID
                            select m.QualfnID).ToListAsync();

                for (int i = 0; i < qfns.Count(); i++)
                {
                    int qfnID = qfns[i];
                    AppnQualfn model = db.AppnQualfns.Find(qfnID);
                    if (model != null)
                    {
                        db.AppnQualfns.Remove(model);
                        await db.SaveChangesAsync();
                    };
                }

                //delete from AppnMajors
                var majs = await (from m in db.AppnMajors
                            where m.AppnID == vm.AppnID
                            select m.MajorsID).ToListAsync();

                for (int i = 0; i < majs.Count(); i++)
                {
                    int majID = majs[i];
                    AppnMajor model = db.AppnMajors.Find(majID);
                    if (model != null)
                    {
                        db.AppnMajors.Remove(model);
                        await db.SaveChangesAsync();
                    };
                }
                //delete from AppnInstns
                var inss = await (from m in db.AppnInstns
                            where m.AppnID == vm.AppnID
                            select m.InstnID).ToListAsync();

                for (int i = 0; i < inss.Count(); i++)
                {
                    int insID = inss[i];
                    AppnInstn model = db.AppnInstns.Find(insID);
                    if (model != null)
                    {
                        db.AppnInstns.Remove(model);
                        await db.SaveChangesAsync();
                    };
                }
                //delete from Appns
                var aps = await (from m in db.Appns
                            where m.AppnID == vm.AppnID
                            select m.AppnID).ToListAsync();

                for (int i = 0; i < aps.Count(); i++)
                {
                    int apID = aps[i];
                    Appn model = db.Appns.Find(apID);
                    if (model != null)
                    {
                        db.Appns.Remove(model);
                        await db.SaveChangesAsync();
                    };
                }

                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            return View(vm);
        }

        #endregion


        #region Vacancy
        /// <summary>
        /// Select vacancy to take further action
        /// </summary>
        /// <param name="id">CandidateID</param>
        /// <returns></returns>
        //GET: SelectVacancy
        [CustomAuthorize("Appn_SelectVacancy")]
        public ActionResult SelectVacancy()
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";


            SelectVacVM vm = new SelectVacVM();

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
                
                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Please select a vacancy to continue!";
                    return View(vm);
                }

                return RedirectToAction("ApplyForVacancy", new { id = vm.VacID });
                

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }
        [CustomAuthorize("Appn_SelectSearchVacancy")]
        public ActionResult SelectSearchVacancy()
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";


            SelectVacVM vm = new SelectVacVM();

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SelectSearchVacancy(SelectVacVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                if (vm.VacID == 0)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "Please select a vacancy to continue!";
                    return View(vm);
                }

                return RedirectToAction("Applications", new { id = vm.VacID });


            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Operation aborted";
            }

            return View(vm);
        }


        #endregion Vacancy


        #region Apply

        /// <summary>
        /// Apply for a vacancy
        /// </summary>
        /// <param name="id">VacID</param>
        /// <returns></returns>
        /// 
        [CustomAuthorize("Appn_ApplyForVacancy")]
        public ActionResult ApplyForVacancy(int id = 0)
        {
            bool bAppnError = false;
            string appnErrorMessage = "";

            if (id == 0)
            {
                return RedirectToAction("SelectVacancy");
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            string stUser = (string)Session["CurrentUser"];
            string stEmail = (string)Session["CurrentEmail"];

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            //first ensure the vacancy exists
            Vac vac = db.Vacs.Find(id);

            if (vac == null)
            {
                bAppnError = true;
                appnErrorMessage = "Vacancy was not found"; 
            }
                
            //ensure the vacancy is still published
            if (!ORSDataProvider.IsActivePublished(vac.VacID))
            {
                bAppnError = true;
                appnErrorMessage = "The selected vacancy is not not received applications";
            }

            //ensure the user is a candidate
            //int candidateID = ORSDataProvider.GetCandidateID(email);

            Candidate cand = db.Candidates.FirstOrDefault(it => it.Email == stEmail);

            if (cand == null)
            {
                bAppnError = true;
                appnErrorMessage = "You are not registered. To apply for a vacancy you must register and create a profile first!";
            }

            int candidateID = cand.CandidateID;

            if (ORSDataProvider.IsVacancyCandidate(vac.VacID, candidateID))
            {
                bAppnError = true;
                appnErrorMessage = "There is an existing application for this vacancy";
            }

            if (!ORSDataProvider.IDUploadExists(candidateID))
            {
                bAppnError = true;
                if (cand.NationalID != null)
                {
                    appnErrorMessage = "Please upload a scanned PDF copy of the National ID you specified in your profile! Take care because an incorrect copy of the National ID may disqualify your application";
                }
                else if (cand.PassportNo != null)
                {
                    appnErrorMessage = "Please upload a scanned PDF copy of the Passport you specified in your profile! Take care because an incorrect copy of the Passport may disqualify your application";
                }
                
            }

            if (ORSDataProvider.GetCandidateReferees(candidateID) < 3)
            {
                bAppnError = true;
                appnErrorMessage = "You must have at least three referees in your profile to apply for a vacancy! Please update your profile and try again";
            }

            if (!ORSDataProvider.IsQualfnExists(candidateID))
            {
                bAppnError = true;
                appnErrorMessage = "There is missing information on your qualifications! Ensure you have captured all relevant qualifications and have uploaded scanned PDF copies of the certificates for each qualification";
            }

            if (bAppnError)
            {
                Log.Error(appnErrorMessage);

                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = appnErrorMessage,
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    ShowButton1 = true,
                    ShowButton2 = true,
                    LinkText2 = "Back",
                    ActionName2 = "JobDetails",
                    ControllerName2 = "Home",
                    ObjectRouteValues2 = new { id = vac.VacID },
                    Prompt = "The operation is aborted!",
                    Title = "Application Submission Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            bool bChecked = ORSDataProvider.PassesBasicCriteria(candidateID, vac.VacID);
            if (!bChecked)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Your profile does not fit the vacancy you are trying to apply for! Your application will not be successful";
            }
            
            ApplyVM vm = new ApplyVM
            {
                VacID = vac.VacID,
                VacRef = vac.VacRef,
                CandidateID = candidateID,
                Description = vac.Description,
                UserName = stUser,
                BasicChecked = bChecked,
                CandidateName = cand.FirstName + " " + cand.Surname,
                Grade = vac.Grade,
                AssertAccuracy = false
            };
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task< ActionResult> ApplyForVacancy(ApplyVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (!vm.AssertAccuracy)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please assert the accuracy of your information before continuing";
                    return View(vm);
                }

                Candidate cand = await db.Candidates.FindAsync(vm.CandidateID);

                //check for stage status
                var stageStatus = "";
                var tSelected = false;
                var fSelected = false;

                //
                var autoFilter = ORSDataProvider.GetAutoFilterOnAge() || ORSDataProvider.GetAutoFilterOnExperience() ||
                    ORSDataProvider.GetAutoFilterOnQualfn() || ORSDataProvider.GetAutoFilterOnCourses();
                    //|| ORSDataProvider.GetAutoFilterOnMajors() || ORSDataProvider.GetAutoFilterOnCompetence();

                if (autoFilter)
                {
                    //if there is an autofilter and the application failed the basic check, then it cannot proceed
                    if (!vm.BasicChecked)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "You cannot apply for the selected vacancy";
                        return View(vm);
                    }

                    stageStatus = "Shortlisting";
                    tSelected = true;
                    fSelected = false;
                }
                else
                {
                    stageStatus = "Shortlisting";
                    tSelected = false;
                    fSelected = false;
                }


                //create the application
                Appn ap = new Appn
                {
                    
                    Surname = cand.Surname,
                    FirstName = cand.FirstName,
                    PostalAddress = cand.PostalAddress,
                    ResidentialAddress = cand.ResidentialAddress,
                    BirthDate = (DateTime)cand.BirthDate,
                    BirthCertificate = cand.BirthCertificate,
                    City = cand.City,
                    CV = cand.CV,
                    Email = cand.Email,
                    Gender = cand.Gender,
                    MiddleName = cand.MiddleName,
                    NationalID = cand.NationalID,
                    NIDBack = cand.NIDBack,
                    NIDFront = cand.NIDFront,
                    Phone = cand.Phone,
                    Portrait = cand.Portrait,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    VacID = vm.VacID,
                    UserName = (string)Session["CurrentUser"],
                    Status = "Received",
                    StageStatus = stageStatus,
                    TSelected = tSelected,
                    FSelected = fSelected,
                    CandidateID = vm.CandidateID,
                    Category = cand.Category,
                    EmployeeID = cand.EmployeeID,
                    AssertAccuracy = vm.AssertAccuracy,
                    BasicChecked = vm.BasicChecked
                 
                };

                try
                {
                    db.Appns.Add(ap);
                    await db.SaveChangesAsync();

                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "New candidate application for " + vm.CandidateName + " created", "Apply for Vacancy", (string)Session["CurrentUser"]);
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Failed to save the application. Error: " + e.Message;
                    Log.Error(e, "Failed to save the application. Object: ApplyForVacancy - AppnController");
                    return View(vm);
                }

                string msg = String.Format("Your application for the vacancy ref {0} has been received. You will be notified on further actions on your application. You can follow the status of your application in My Applications",vm.VacRef);
                
                //send notification
                await CreateNotificationAsync("Application", msg, (string)Session["CurrentUser"], "Application Receipt");
                

                //get the saved id

                var appnID = ap.AppnID;

                //save the institutions
                var modelInstn = await (from m in db.Instns
                                 where m.CandidateID == vm.CandidateID
                                 select m).ToListAsync();
                for (int i = 0; i < modelInstn.Count(); i++)
                {
                    Instn instn = modelInstn[i];
                    AppnInstn apInstn = new AppnInstn
                    {
                        AppnID = appnID,
                        InstnAddress = instn.InstnAddress,
                        City = instn.City,
                        InstnEmail = instn.InstnEmail,
                        InstnName = instn.InstnName,
                        InstnPhone = instn.InstnPhone,
                        InstnType = instn.InstnType,
                        InstnWebsite = instn.InstnWebsite,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        StartDate = instn.StartDate,
                        EndDate = instn.EndDate

                    };

                    db.AppnInstns.Add(apInstn);
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch(Exception ex)
                    {
                        Log.Error(ex, "Failed to save institution {0} for candidate {1} in ApplyForVacancy - AppnController", instn.InstnName, instn.CandidateID);
                        continue;
                    }
                    
                }
                //save the referees
                var modelRef = await (from m in db.Referees
                                  where m.CandidateID == vm.CandidateID
                                  select m).ToListAsync();
                for (int i = 0; i < modelRef.Count(); i++)
                {
                    Referee m = modelRef[i];
                    AppnReferee apRef = new AppnReferee
                    {
                        AppnID = appnID,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        Designation = m.Designation,
                        Referee = m.Referee1,
                        RefereeEmail = m.RefereeEmail,
                        RefereePhone = m.RefereePhone
                    };

                    db.AppnReferees.Add(apRef);
                    try
                    {
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save referee {0} for candidate {1} in ApplyForVacancy - AppnController", m.Referee1, m.CandidateID);
                        continue;
                    }

                }

                //save the publications

                var modelPub = await (from m in db.Publications
                                where m.CandidateID == vm.CandidateID
                                select m).ToListAsync();
                for (int i = 0; i < modelPub.Count(); i++)
                {
                    Publication m = modelPub[i];
                    AppnPublication apPub = new AppnPublication
                    {
                        AppnID = appnID,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        Paper = m.Paper,
                        PublicationDate = m.PublicationDate,
                        PublicationPlace = m.PublicationPlace,
                        CandidateID = m.CandidateID
                    };

                    db.AppnPublications.Add(apPub);
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save publication {0} for candidate {1} in ApplyForVacancy - AppnController", m.Paper, m.CandidateID);
                        continue;
                    }

                }

                //add employments
                var modelEmp = await (from m in db.Emplmts
                                where m.CandidateID == vm.CandidateID
                                select m).ToListAsync();
                for (int i = 0; i < modelEmp.Count(); i++)
                {
                    Emplmt m = modelEmp[i];
                    AppnEmplmt apEmp = new AppnEmplmt
                    {
                        AppnID = appnID,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        EmployerAddress = m.EmployerAddress,
                        Employer = m.Employer,
                        EmployerEmail = m.EmployerEmail,
                        EmployerPhone = m.EmployerPhone,
                        EmployerType = m.EmployerType,
                        EmployerWebsite = m.EmployerWebsite,
                        OtherEmployerType = m.OtherEmployerType,
                        TerminationReason = m.TerminationReason
                    };

                    db.AppnEmplmts.Add(apEmp);
                    try
                    {
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save employer {0} for candidate {1} in ApplyForVacancy - AppnController", m.Employer, m.CandidateID);
                        continue;
                    }

                }


                //add AppnEmplmntDetails
                var model = await (from m in db.Emplmts
                            from n in db.EmplmtDetails
                            where m.CandidateID == vm.CandidateID && m.EmplmtID == n.EmplmtID
                            select n).ToListAsync();
                
                //add each record 
                for (int i=0; i<model.Count; i++)
                {
                    
                    EmplmtDetail e = model.ToList()[i];
                    AppnEmplmtDetail appnEmp = new AppnEmplmtDetail
                    {
                        AppnID = appnID,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        EmplmtEndDate = e.EmplmtEndDate,
                        EmplmtStartDate = e.EmplmtStartDate,
                        EmplmtID = e.EmplmtID,
                        Job = e.Job,
                        Position = e.Position,
                        Responsibilities = e.Responsibilities
                        
                    };
                     

                    try
                    {
                        db.AppnEmplmtDetails.Add(appnEmp);
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save employment detail in ApplyForVacancy - AppnController");
                        continue;
                    }

                }

                //Add AppnQualfns
                var modelQualfn = await (from m in db.Qualfns
                             where m.CandidateID == vm.CandidateID
                             select m).ToListAsync();
                

                for (int i = 0; i < modelQualfn.Count; i++)
                {
                    
                    Qualfn qn = modelQualfn.ToList()[i];
                    AppnQualfn apQ = new AppnQualfn
                    {
                        AppnID = appnID,
                        AcademicLevel = qn.AcademicLevel,
                        Course = qn.Course,
                        Award = qn.Award,
                        AwardDate = qn.AwardDate,
                        AwardInstn = qn.AwardInstn,
                        GPA = qn.GPA,
                        Instn = qn.Instn,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        OtherAward = qn.OtherAward,
                        OtherAwardCourse = qn.GradingScheme,
                        OtherAwardEquivalent = qn.OtherAwardEquivalent,
                        OtherAwardPoints = qn.OtherAwardPoints,
                        Distinctions = qn.Distinctions,
                        Credits = qn.Credits,
                        Passes = qn.Passes,
                        PrincipalPasses = qn.PrincipalPasses,
                        AttachmentType = qn.AttachmentType,
                        CertificateType = qn.CertificateType,
                        TranscriptCopy = qn.TranscriptCopy,
                        QualfnCopy = qn.QualfnCopy,
                        GradingScheme = qn.GradingScheme,
                        Merits = qn.Merits
                    };
                    
                    try
                    {
                        db.AppnQualfns.Add(apQ);
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save qualification for candidate {1} in ApplyForVacancy - AppnController", qn.CandidateID);
                        continue;
                    }

                }

                //Add AppnMajors
                var modelMajor = await (from m in db.Instns
                                 from n in db.InstnMajors
                                 where m.CandidateID == vm.CandidateID && m.InstnID == n.InstnID
                                 select n).ToListAsync();


                for (int i = 0; i < modelMajor.Count; i++)
                {
                    
                    InstnMajor qn = modelMajor.ToList()[i];
                    AppnMajor apm = new AppnMajor
                    {
                        AppnID = appnID,
                        InstnID = qn.InstnID,
                        Course = qn.Course,
                        Major = qn.Major,
                        Credits = qn.Credits,
                        FinalScore = qn.FinalScore,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        
                    };
                     
                    try
                    {
                        db.AppnMajors.Add(apm);
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save major  in ApplyForVacancy - AppnController");
                        continue;
                    }

                }

                //Add AppnCompetences
                var modelComp = await (from m in db.Competences
                                where m.CandidateID == vm.CandidateID
                                select m).ToListAsync();


                for (int i = 0; i < modelComp.Count; i++)
                {
                    Competence qn = modelComp.ToList()[i];
                    AppnCompetence apc = new AppnCompetence
                    {
                        AppnID = appnID,
                        Competence = qn.Competence1,
                        Proficiency = qn.Proficiency,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]
                    };
                     

                    try
                    {
                        db.AppnCompetences.Add(apc);
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save competence for candidate {1} in ApplyForVacancy - AppnController", qn.CandidateID);
                        continue;
                    }

                }

                return RedirectToAction("MyAppn");
                
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were errors in the submitted information. Try again";
            }

                return View(vm);
        }

        /// <summary>
        /// Apply for a job. Only logged in candidates can apply
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Appn_ApplyForJob")]
        public ActionResult ApplyForJob()
        {
            var userName = "";
            if (Session["CurrentUser"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            else
            {
                userName = (string)Session["CurrentUser"];
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);


            ApplyForJobVM vm = new ApplyForJobVM
            {
                Id = 1,
                Username = userName
            };
            

            if (!ORSDataProvider.IsCandidate(userName))
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "You have not set up a profile. Create a profile first before applying a for a job";
                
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
        public ActionResult ApplyForJob(ApplyForJobVM vm)
        {

            if (ModelState.IsValid)
            {
                if (vm.Username == null || vm.VacID == 0 )
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The user and vacancy are mandatory";
                    return View(vm);
                }

                //Session["CurrentUser"] = vm.Username;
                //Session["CurrentEmail"] = vm.Username;
                return RedirectToAction("ApplyForVacancy", new { id = vm.VacID });

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
                Log.Error("There were validation errors in ApplyForJob - AppnController");
            }
            return View(vm);
            
        }

        #endregion Apply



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
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to send email notifications");
                return false;
            }

            //return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Creates a notification to the specified username
        /// </summary>
        /// <param name="messageType"></param>
        /// <param name="message"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private async Task<int> CreateNotificationAsync(string messageType, string message, string userList, int linkID = 0)
        {
            BORDBEntities db = new BORDBEntities();
            int sentNotices = 0;

            List<string> ulist = ORSDataProvider.StringToStringList(userList, ';');
            for (int i = 0; i < ulist.Count(); i++)
            {
                var username = ulist[i];
                Notification n = new Notification
                {
                    LinkID = linkID,
                    Message = message,
                    MessageType = messageType,
                    NotificationDate = DateTime.Now,
                    ReadStatus = false,
                    Subject = "General Notice",
                    Username = username,
                    CreateDate = DateTime.Now,
                    CreatedBy = SecurityDataProvider.GetCurrentUserName(),
                    Status = "Active"
                };

                try
                {
                    db.Notifications.Add(n);
                    await db.SaveChangesAsync();
                    sentNotices++;
                }
                catch
                {
                    continue;
                }
            }

            //if email is on
            if (SecurityDataProvider.EmailOn())
            {
                for (int i = 0; i < ulist.Count(); i++)
                {
                    var username = ulist[i];
                    NotificationVM n = new NotificationVM
                    {
                        LinkID = linkID,
                        Message = message,
                        MessageType = messageType,
                        NotificationDate = DateTime.Now,
                        ReadStatus = false,
                        Subject = "General Notice",
                        Username = username,
                        Status = "Active",
                        Email = username
                    };

                    await SendNotificationsAsync(n);
                }
            }

            return sentNotices;
        }

        private async Task<int> CreateNotificationAsync(string messageType, string message, string userList, string subject, int linkID = 0)
        {
            BORDBEntities db = new BORDBEntities();
            int sentNotices = 0;

            List<string> ulist = ORSDataProvider.StringToStringList(userList, ';');
            for (int i = 0; i < ulist.Count(); i++)
            {
                var username = ulist[i];
                Notification n = new Notification
                {
                    LinkID = linkID,
                    Message = message,
                    MessageType = messageType,
                    NotificationDate = DateTime.Now,
                    ReadStatus = false,
                    Subject = subject,
                    Username = username,
                    CreateDate = DateTime.Now,
                    CreatedBy = SecurityDataProvider.GetCurrentUserName(),
                    Status = "Active"
                };

                try
                {
                    db.Notifications.Add(n);
                    await db.SaveChangesAsync();
                    sentNotices++;
                }
                catch
                {
                    continue;
                }
            }

            //if email is on
            if (SecurityDataProvider.EmailOn())
            {
                for (int i = 0; i < ulist.Count(); i++)
                {
                    var username = ulist[i];
                    NotificationVM n = new NotificationVM
                    {
                        LinkID = linkID,
                        Message = message,
                        MessageType = messageType,
                        NotificationDate = DateTime.Now,
                        ReadStatus = false,
                        Subject = subject,
                        Username = username,
                        Status = "Active",
                        Email = username

                    };

                    await SendNotificationsAsync(n);
                }
            }

            return sentNotices;
        }

        private async Task<int> CreateNotificationAsync(string messageType, string message, string userList, string subject, string url, int linkID = 0)
        {
            BORDBEntities db = new BORDBEntities();

            int sentNotices = 0;

            List<string> ulist = ORSDataProvider.StringToStringList(userList, ';');
            for (int i = 0; i < ulist.Count(); i++)
            {
                var username = ulist[i];
                Notification n = new Notification
                {
                    LinkID = linkID,
                    Message = message,
                    MessageType = messageType,
                    NotificationDate = DateTime.Now,
                    ReadStatus = false,
                    Subject = subject,
                    Username = username,
                    CreateDate = DateTime.Now,
                    CreatedBy = SecurityDataProvider.GetCurrentUserName(),
                    Url = url,
                    Status = "Active"
                };

                try
                {
                    db.Notifications.Add(n);
                    await db.SaveChangesAsync();
                    sentNotices++;
                }
                catch
                {
                    continue;
                }
            }

            if (SecurityDataProvider.EmailOn())
            {
                for (int i = 0; i < ulist.Count(); i++)
                {
                    var username = ulist[i];
                    NotificationVM n = new NotificationVM
                    {
                        LinkID = linkID,
                        Message = message,
                        MessageType = messageType,
                        NotificationDate = DateTime.Now,
                        ReadStatus = false,
                        Subject = subject,
                        Username = username,
                        Url = url,
                        Status = "Active",
                        Email = username
                    };

                    await SendNotificationsAsync(n);

                }
            }

            return sentNotices;
        }

        public List<int> CreateList(string inStr, params char[] separator)
        {
            List<int> lst = new List<int>();
            var s = inStr.Split(separator);
            for (int i = 0; i < s.Count(); i++)
            {
                var apnID = Convert.ToInt32(s[i]);

                //build the common list
                lst.Add(apnID);
            }

            return lst;
        }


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
        private string GetCurrentUser()
        {

            if (User.Identity.GetUserId() == null)
            {
                return "";
            }
            else
            {
                var cUser = UserManager.FindById(User.Identity.GetUserId());
                if (cUser != null)
                {
                    return cUser.UserName;
                }
                else
                {
                    return "";
                }
            }


        }

        public string GetCurrentUserEmail()
        {

            if (User.Identity.GetUserId() == null)
            {
                return "";
            }
            else
            {
                var cUser = UserManager.FindById(User.Identity.GetUserId());
                if (cUser != null)
                {
                    return cUser.Email;
                }
                else
                {
                    return "";
                }
            }


        }

        #endregion Helpers
    }
}
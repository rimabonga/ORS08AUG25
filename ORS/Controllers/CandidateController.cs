using DevExpress.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using DevExpress.Web;
using ORS.Attributes;
using System.IO;
using Serilog;
using System.Threading.Tasks;

namespace ORS.Controllers
{

    public class CandidateController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        #region April Changes

        /// <summary>
        /// Form to create a course pursued and then add the qualifications awarded. On save
        /// </summary>
        /// <param name="id">CandidateID</param>
        /// <returns></returns>
        public async Task<ActionResult> CreateQualfns(int id)
        {
            return View();
        }

        #endregion April Changes

        #region Reports

        public async Task<ActionResult> CandidateProfile(int id)
        {
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != (int)id)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to view this report!",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }


            DevExpress.XtraReports.UI.XtraReport myreport = new ORS.Reports.CandidateProfile1();
            
            //var report = new DevExpress.XtraReports.Web.CachedReportSourceWeb(new ORS.Reports.CandidateProfile1());
            
            myreport.Parameters["paramCand"].Value = id;
            myreport.Parameters["paramCand"].Visible = false;
            ViewBag.CandidateID = id;
            return View(myreport);
        }

        [CustomAuthorize("Candidate_CandidateDetailsReport")]
        public async Task<ActionResult> CandidateDetailsReport()
        {
            return View();
        }

        #endregion Reports

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        #region My Profile

        [CheckSessionTimeOut]
        [CustomAuthorize("Candidate_MyProfile")]
        public async Task<ActionResult> MyProfile()
        {
            //this function is only available to a user who is logged in
            if (Session["CurrentUser"] == null)
            {
                Session["CurrentUser"] = SecurityDataProvider.GetCurrentUserName();
            }
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            string userName = (string)Session["CurrentUser"];

            if (userName != null)
            {
                Session["IsCandidate"] = true;

                //check if TAC have been agreed
                if (!ORSDataProvider.IsAgreedTAC(userName))
                {
                    return RedirectToAction("AgreeTAC");
                }
                //check if there exists a profile already
                if (ORSDataProvider.MyProfileExists(userName))
                {
                    int candidateID = ORSDataProvider.MyProfileID(userName);
                    return RedirectToAction("Edit", new { id = candidateID });
                }
                return RedirectToAction("CreateMyProfile");
            }
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View();
        }
        [CustomAuthorize("Candidate_MyPortrait")]
        public async Task<ActionResult> MyPortrait(int id)
        {
            Candidate cand = await db.Candidates.FindAsync(id);
            if (cand == null)
            {
                return HttpNotFound();
            }

            if (cand.Portrait == null)
            {
                return RedirectToAction("AttachImage", "Attach", new { id, imageType = "Portrait" });
            }

            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }

        [CustomAuthorize("Candidate_NIDFront")]
        public async Task<ActionResult> NIDFront(int id)
        {
            Candidate cand = await db.Candidates.FindAsync(id);
            if (cand == null)
            {
                return HttpNotFound();
            }

            if (cand.NIDFront == null)
            {
                return RedirectToAction("UploadDocument", "Util", new { docType = "NIDFront", id  });
            }
            Session["PdfFile"] = cand.NIDFront;
            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }
        [CustomAuthorize("Candidate_NIDBack")]
        public async Task<ActionResult> NIDBack(int id)
        {
            Candidate cand = await db.Candidates.FindAsync(id);
            if (cand == null)
            {
                return HttpNotFound();
            }
            /*
            if (cand.NIDBack == null)
            {
                return RedirectToAction("AttachFile", "Attach", new { id, docType = "NIDBack" });
            }
            */
            if (cand.NIDBack == null)
            {
                return RedirectToAction("UploadDocument", "Util", new { docType = "NIDBack", id });
            }
            Session["PdfFile"] = cand.NIDBack;
            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }

        [CustomAuthorize("Candidate_Passport")]
        public async Task<ActionResult> Passport(int id)
        {
            Candidate cand = await db.Candidates.FindAsync(id);
            if (cand == null)
            {
                return HttpNotFound();
            }

            if (cand.PassportImage == null)
            {
                //return RedirectToAction("AttachImage", "Attach", new { id, imageType = "NIDBack" });
                return RedirectToAction("UploadDocument", "Util", new { docType = "Passport", id });
            }

            Session["PdfFile"] = cand.PassportImage;
            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }

        [CustomAuthorize("Candidate_Transcript")]
        public async Task<ActionResult> Transcript(int id)
        {
            Qualfn qlfn = await db.Qualfns.FindAsync(id);
            if (qlfn == null)
            {
                return HttpNotFound();
            }
            /*
            if (qlfn.TranscriptCopy == null)
            {
                return RedirectToAction("AttachQualfnDoc", "Candidate", new { id = qlfn.QualfnID });
                //return RedirectToAction("UploadDocument", "Util", new { docType = "Transcript", id });
            }
            */
            Session["PdfFile"] = qlfn.TranscriptCopy;
            ViewBag.ID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(qlfn);
        }
        [CustomAuthorize("Candidate_Certificate")]
        public async Task<ActionResult> Certificate(int id)
        {
            Qualfn qlfn = await db.Qualfns.FindAsync(id);
            if (qlfn == null)
            {
                return HttpNotFound();
            }

            /*
            if (qlfn.QualfnCopy == null)
            {
                return RedirectToAction("AttachQualfnDoc", "Candidate", new { id = qlfn.QualfnID });
                //return RedirectToAction("UploadDocument", "Util", new { docType = "Transcript", id });
            }
            */

            Session["PdfFile"] = qlfn.QualfnCopy;
            ViewBag.ID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(qlfn);
        }

        [CustomAuthorize("Candidate_BirthCertificate")]
        public async Task<ActionResult> BirthCertificate(int id)
        {
            Candidate cand = await db.Candidates.FindAsync(id);
            if (cand == null)
            {
                return HttpNotFound();
            }
            /*
            if (cand.BirthCertificate == null)
            {
                return RedirectToAction("AttachImage", "Attach", new { id, imageType = "BirthCertificate" });
            }
            */
            if (cand.BirthCertificate == null)
            {
                //return RedirectToAction("AttachImage", "Attach", new { id, imageType = "NIDBack" });
                return RedirectToAction("UploadDocument", "Util", new { docType = "BirthCertificate", id });
            }

            Session["PdfFile"] = cand.BirthCertificate;
            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }

        [CustomAuthorize("Candidate_CV")]
        public async Task<ActionResult> CV(int id)
        {
            Candidate cand = await db.Candidates.FindAsync(id);
            if (cand == null)
            {
                return HttpNotFound();
            }

            if (cand.CV == null)
            {
                return RedirectToAction("AttachDoc", "Attach", new { id, docType = "CV" });
            }

            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }


        #endregion My Profile

        #region Candidate Search


        [ValidateInput(false)]
        public ActionResult gvCandidateSearchPartial(GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.Page)
        {

            //Session["SelectedList"] = selectedAllIDs;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //ViewBag.SelectAllCheckBoxMode = GridViewSelectAllCheckBoxMode.AllPages;


            var model = from m in db.vCandidates
                        select m;

            //check if there are any filtered items
            if (Session["CandidateSearchList"] != null)
            {
                List<int> listCommon = (List<int>)Session["CandidateSearchList"];

                if (listCommon.Count() > 0)
                {
                    
                    model = from m in db.vCandidates
                            from n in listCommon.ToList()
                            where m.CandidateID == n
                            select m;
                }
                else
                {
                    model = from m in db.vCandidates
                            where m.CandidateID == 0 
                            select m;
                }

            }

            return PartialView("_gvCandidateSearchPartial", model.ToList());
        }

        [CustomAuthorize("Candidate_CandidateSearch")]
        public ActionResult CandidateSearch()
        {



            CandidateSearchVM vm = (CandidateSearchVM)Session["SelectCandidateCriteria"];
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;

            if (TempData["CandidateCleared"] != null)
            {
                if ((bool)TempData["CandidateCleared"])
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

        public async Task<ActionResult> CandidateSearch(CandidateSearchVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            GridViewSelectAllCheckBoxMode selectAllMode = GridViewSelectAllCheckBoxMode.AllPages;
            ViewBag.SelectAllCheckBoxMode = selectAllMode;
            //log the event
            SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.BROWSE, "Candidate searches", "Candidate Search", (string)Session["CurrentUser"]);


            if (ModelState.IsValid)
            {
                var candidates = db.vCandidates;
                var qualfns = db.Qualfns;
                var courses = db.Majors;
                //var appnExperience = db.vCandidateExperiences;
                var comp = db.Competences;
                int minimumCandidateAge = ORSDataProvider.GetMinimumCandidateAge();

                List<int> listCandidateID = new List<int>();
                List<int> listCommon = new List<int>();


                if (vm.SelectedAction == "Search") //if the action is to simply search without updating
                {

                        listCommon = await (from m in candidates
                                      select m.CandidateID).ToListAsync();



                    //if qualification is selected then search among qualifications

                    if (vm.Award != null)
                    {
                        listCandidateID = await (from m in candidates
                                      from n in qualfns
                                      where m.CandidateID == n.CandidateID && n.Award == vm.Award
                                      select m.CandidateID).ToListAsync();

                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }

                    }

                    //if the minimum age is indicated
                    if (vm.MinAge != null)
                    {
                        listCandidateID = await (from m in candidates
                                      where m.Age >= vm.MinAge && m.Age >= minimumCandidateAge
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }

                    //if the maximum age is given
                    if (vm.MaxAge != null)
                    {
                        listCandidateID = await (from m in candidates
                                      where m.Age <= vm.MaxAge && m.Age >= minimumCandidateAge
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }

                    //if the experience is given
                    if (vm.Experience != null)
                    {
                        int experience = Convert.ToInt32(vm.Experience);

                        listCandidateID = await (from m in candidates
                                           from n in db.vCandidateExperiences1
                                      where m.CandidateID == n.CandidateID 
                                      && n.SumOfExperience >= experience
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }

                    }

                    //if a course is selected
                    if (vm.Course != null)
                    {

                        listCandidateID = await (from m in candidates
                                      from n in qualfns
                                      where n.CandidateID == m.CandidateID && n.Course == vm.Course
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }


                    //if a major is given
                    if (vm.Major != null)
                    {

                        listCandidateID = await (from m in candidates
                                      from n in qualfns
                                      from k in courses
                                      where n.CandidateID == m.CandidateID && k.QualfnID == n.QualfnID && k.Subject == vm.Major
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }

                    if (vm.Competence != null)
                    {
                        listCandidateID = await (from m in candidates
                                      from n in comp
                                      where n.CandidateID == m.CandidateID && n.Competence1 == vm.Competence
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }

                    //search by gender
                    if (vm.Gender != null)
                    {
                        listCandidateID = await (from m in candidates
                                      where  m.Gender == vm.Gender
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }

                    //search by academic level
                    if (vm.AcademicLevel != null)
                    {
                        listCandidateID = await (from m in candidates
                                      from n in qualfns
                                      where m.CandidateID == n.CandidateID && n.AcademicLevel == vm.AcademicLevel
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }

                    //search by minimum GPA
                    if (vm.MinGPA != null)
                    {
                        listCandidateID = await (from m in candidates
                                      from n in qualfns
                                      where m.CandidateID == n.CandidateID && n.GPA >= vm.MinGPA
                                      select m.CandidateID).ToListAsync();
                        //select the operand
                        if (vm.SelectedOperand == "AND")
                        {
                            listCommon = listCommon.Intersect(listCandidateID).ToList();
                        }
                        else if (vm.SelectedOperand == "OR")
                        {
                            listCommon = listCommon.Union(listCandidateID).ToList();
                        }
                        else
                        {
                            listCommon = listCandidateID;
                        }
                    }



                    //store the shortlist
                    Session["CandidateSearchlist"] = listCommon;
                }

                //if the action is to notify the selected candidates, create notifications 
                if (vm.SelectedAction == "Notify")
                {
                    if (vm.SelectedCandidateID == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected candidates were found. Please select the candidate to notify";
                        return View(vm);
                    }

                    if (vm.Message == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Please enter a notification message";
                        return View(vm);
                    }

                    //process the selected items
                    //get the string of selected items
                    var selectedCandidates = vm.SelectedCandidateID.Split(',');  //split it into a string array
                    //listCommon = CreateList(vm.SelectedAppnID,  ',' );

                    for (int i = 0; i < selectedCandidates.Count(); i++)
                    {
                        var candidateID = Convert.ToInt32(selectedCandidates[i]);

                        //build the common list
                        //listCommon.Add(apnID);
                        Candidate ap = await db.Candidates.FirstOrDefaultAsync(it => it.CandidateID == candidateID);

                        //create a notification
                        Notification n = new Notification
                        {
                            Username = ap.UserName,
                            Message = vm.Message,
                            MessageType = vm.MessageType,
                            NotificationDate = DateTime.Now,
                            Subject = vm.Subject,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"],
                            Status = "Active"

                        };

                        db.Notifications.Add(n);
                        await db.SaveChangesAsync();


                    }
                }

            }
            //set page selection mode

            return View(vm);
        }

        public async Task<ActionResult> ClearSearch()
        {
            Session["CandidateSearchlist"] = new List<int>();
            TempData["CandidateCleared"] = true;
            TempData["ErrorMessage"] = "Search criteria have been cleared";
            TempData["ProcessResult"] = true;
            return RedirectToAction("CandidateSearch");

        }

        #endregion Candidate Search


        #region Candidates
        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        // GET: Candidate
        [CheckSessionTimeOut]
        [CustomAuthorize("Candidate_Index")]
        public async Task<ActionResult> Index()
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(await db.Candidates.ToListAsync());
        }

        // GET: Candidate/Details/5
        [CustomAuthorize("Candidate_Details")]
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != (int)id)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }


            if (id == null)
            {
                //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return RedirectToAction("Create");
            }
            Candidate candidate = await db.Candidates.FindAsync(id);
            CandidateVM cand = new CandidateVM();

            if (candidate == null)
            {
                return HttpNotFound();
            }
            else
            {
                cand.CandidateID = candidate.CandidateID;
                cand.Surname = candidate.Surname;
                cand.FirstName = candidate.FirstName;
                cand.MiddleName = candidate.MiddleName;
                cand.Gender = candidate.Gender;
                cand.BirthDate = candidate.BirthDate;
                cand.Email = candidate.Email;
                cand.Phone = candidate.Phone;
                cand.ResidentialAddress = candidate.ResidentialAddress;
                cand.PostalAddress = candidate.PostalAddress;
                cand.City = candidate.City;
                cand.NationalID = candidate.NationalID;
                cand.PassportNo = candidate.PassportNo;
                cand.Nationality = candidate.Nationality;
                cand.Portrait = candidate.Portrait;
            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(cand);
        }


        // GET: Candidate/Create
        [CustomAuthorize("Candidate_Create")]
        public async Task<ActionResult> Create(string id)
        {
            //this option is only available to system admins
            string username = (string)Session["CurrentUser"];
            if (ORSDataProvider.GetRoleName(username) != "Recruiter")
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CandidateVM cvm = new CandidateVM();

            if (id != null)
            {

                cvm.UserName = id;
                cvm.Email = id;
            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.UserName = id;

            return View(cvm);
        }

        // POST: Candidate/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Bind(Include = "Surname,FirstName,MiddleName,Gender,DOB,Email,Phone,ResidentialAddress,PostalAddress,City,NationalID")]
        public async Task<ActionResult> Create(CandidateVM cvm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (cvm.NationalID == null && cvm.PassportNo == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "A national ID or Passport is required!";
                    return View(cvm);
                }
                //Validate the mandatory fields
                if (cvm.Surname == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the surname to continue!";
                    return View(cvm);
                }

                if (cvm.BirthDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the date of birth to continue!";
                    return View(cvm);
                }

                if (cvm.Email == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the email address to continue!";
                    return View(cvm);
                }

                if (cvm.Phone == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter at least one phone contact to continue! If more than one, separate with a comma";
                    return View(cvm);
                }


                //check for duplicate profiles first

                CandidateProfileSearchVM cps = new CandidateProfileSearchVM
                {
                    UserName = cvm.UserName,
                    Email = cvm.Email,
                    NationalID = cvm.NationalID,
                    PassportNo = cvm.PassportNo,
                    Surname = cvm.Surname,
                    FirstName = cvm.FirstName,
                    MiddleName = cvm.MiddleName,
                    Gender = cvm.Gender,
                    DOB = (DateTime)cvm.BirthDate,
                    Phone = cvm.Phone
                };

                if (CandidateProfileExists(cps))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "A profile already exists for this candidate!";
                    return View(cvm);
                }
                
                
                Candidate c = new Candidate();

                c.Surname = cvm.Surname;
                c.FirstName = cvm.FirstName;
                c.MiddleName = cvm.MiddleName;
                c.Gender = cvm.Gender;
                c.BirthDate = cvm.BirthDate;
                c.Email = cvm.Email;
                c.Phone = cvm.Phone;
                c.ResidentialAddress = cvm.ResidentialAddress;
                c.PostalAddress = cvm.PostalAddress;
                c.City = cvm.City;
                c.NationalID = cvm.NationalID;
                c.PassportNo = cvm.PassportNo;
                c.Nationality = cvm.Nationality;
                c.CreateDate = DateTime.Now;
                c.CreatedBy = SecurityDataProvider.GetCurrentUserName();
                c.UserName = cvm.UserName;

                db.Candidates.Add(c);
                

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "New candidate profile for " + cvm.Surname + " " + cvm.FirstName + " created", "Candidate Profile", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    var errMsg = Utils.GetInnerErrors(e);
                    Utils.LogError(errMsg);
                    Log.Error(e, errMsg);
                }

                //log the event
                //SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "New candidate profile for " + cvm.Surname + " " + cvm.FirstName + " created", "Candidate Profile", (string)Session["CurrentUser"]);

                return RedirectToAction("Index");
            }

            return View(cvm);
        }


        // GET: Candidate/CreateMyProfile
        [CustomAuthorize("Candidate_CreateMyProfile")]
        public ActionResult CreateMyProfile()
        {
            string userName = (string)Session["CurrentUser"];
            if (userName == null)  //if not logged in or session expired
            {
                return RedirectToAction("Login","Account");
            }

            //check if the candidate has agreed to terms and conditions
            if (!ORSDataProvider.IsAgreedTAC(userName))
            {
                return RedirectToAction("AgreeTAC");
            }



            CandidateVM cvm = new CandidateVM
            {

                UserName = userName,
                Email = userName
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.UserName = userName;

            return View(cvm);
        }

        // POST: Candidate/CreateMyProfile
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Bind(Include = "Surname,FirstName,MiddleName,Gender,DOB,Email,Phone,ResidentialAddress,PostalAddress,City,NationalID")]
        public async Task<ActionResult> CreateMyProfile(CandidateVM cvm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {

                if (cvm.NationalID == null && cvm.PassportNo == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "A national ID or Passport is required!";
                    return View(cvm);
                }
                //Validate the mandatory fields
                if (cvm.Surname == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the surname to continue!";
                    return View(cvm);
                }

                if (cvm.BirthDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the date of birth to continue!";
                    return View(cvm);
                }

                if (cvm.Email == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the email address to continue!";
                    return View(cvm);
                }

                if (cvm.Phone == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter at least one phone contact to continue! If more than one, separate with a comma";
                    return View(cvm);
                }

                if (cvm.NationalID == null && cvm.PassportNo == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please provide either the National ID or Passport Number!";
                    return View(cvm);
                }

                if (cvm.NationalID != null)
                {
                    if (cvm.NationalID.Length < 14)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The National ID must be at least 14 characters long";
                        return View(cvm);
                    }
                }

                //check for duplicate profiles first

                CandidateProfileSearchVM cps = new CandidateProfileSearchVM
                {
                    UserName = cvm.UserName,
                    Email = cvm.Email,
                    NationalID = cvm.NationalID,
                    PassportNo = cvm.PassportNo,
                    Surname = cvm.Surname,
                    FirstName = cvm.FirstName,
                    MiddleName = cvm.MiddleName,
                    Gender = cvm.Gender,
                    DOB = (DateTime)cvm.BirthDate,
                    Phone = cvm.Phone
                };

                if (CandidateProfileExists(cps))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "A profile already exists for this candidate!";
                    return View(cvm);
                }


                bool isInternalUser = false;
                if (Session["IsInternalUser"] == null)
                {
                    isInternalUser = SecurityDataProvider.GetOrgEmailDomain() == SecurityDataProvider.GetEmailDomain(cvm.Email);
                }
                else
                {
                    isInternalUser = (bool)Session["IsInternalUser"];
                }

                Candidate c = new Candidate();

                c.Surname = cvm.Surname;
                c.FirstName = cvm.FirstName;
                c.MiddleName = cvm.MiddleName;
                c.Gender = cvm.Gender;
                c.BirthDate = cvm.BirthDate;
                c.Email = cvm.Email;
                c.Phone = cvm.Phone;
                c.ResidentialAddress = cvm.ResidentialAddress;
                c.PostalAddress = cvm.PostalAddress;
                c.City = cvm.City;
                c.NationalID = cvm.NationalID;
                c.PassportNo = cvm.PassportNo;
                c.Nationality = cvm.Nationality;
                c.CreateDate = DateTime.Now;
                c.CreatedBy = SecurityDataProvider.GetCurrentUserName();
                c.UserName = cvm.UserName;
                c.Category = isInternalUser ? "Internal" : "External";

                db.Candidates.Add(c);

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "New candidate profile for " + cvm.Surname + " created", "Candidate Profile", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    var errMsg = Utils.GetInnerErrors(e);
                    Utils.LogError(errMsg);
                    Log.Error(e, errMsg);

                }


                //log the event


                Session["IsCandidate"] = true;
                Session["CandidateID"] = c.CandidateID;
                return RedirectToAction("Edit", new { id = c.CandidateID });
                //return RedirectToAction("Index","Home");
            }

            return View(cvm);
        }

        /// <summary>
        /// Edit a candidate profile
        /// </summary>
        /// <param name="id">CandidateID</param>
        /// <returns></returns>
        // GET: Candidate/Edit/5
        [CheckSessionTimeOut]
        [CustomAuthorize("Candidate_Edit")]
        public async Task<ActionResult> Edit(int? id)
        {
            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != (int)id)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }


            if (id == null)
            {
                //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return RedirectToAction("Create");
            }

            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);

            Candidate candidate = await db.Candidates.FindAsync(id);
            CandidateVM cand = new CandidateVM();

            if (candidate == null)
            {
                return HttpNotFound();
            }
            else
            {
                cand.CandidateID = candidate.CandidateID;
                cand.Surname = candidate.Surname;
                cand.FirstName = candidate.FirstName;
                cand.MiddleName = candidate.MiddleName;
                cand.Gender = candidate.Gender;
                cand.BirthDate = candidate.BirthDate;
                cand.Email = candidate.Email;
                cand.Phone = candidate.Phone;
                cand.ResidentialAddress = candidate.ResidentialAddress;
                cand.PostalAddress = candidate.PostalAddress;
                cand.City = candidate.City;
                cand.NationalID = candidate.NationalID;
                cand.PassportNo = candidate.PassportNo;
                cand.Nationality = candidate.Nationality;
                cand.Portrait = candidate.Portrait;
                cand.BirthDateString = ((DateTime)candidate.BirthDate).ToString("dd-MMM-yyyy");
            }

            //store the Candidate ID
            Session["CandidateID"] = id;
            ViewBag.CandidateID = id;

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(cand);
        }

        // POST: Candidate/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]

        //[Bind(Include = "CandidateID,Surname,FirstName,MiddleName,Gender,DOB,Email,Phone,ResidentialAddress,PostalAddress,City,NationalID")]
        public async Task<ActionResult> Edit(CandidateVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            string userName = (string)Session["CurrentUser"];
            if (ModelState.IsValid)
            {

                if (vm.NationalID == null && vm.PassportNo == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "A national ID or Passport is required!";
                    return View(vm);
                }
                //Validate the mandatory fields
                if (vm.Surname == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the surname to continue!";
                    return View(vm);
                }

                //if (vm.BirthDate == null)
                //{
                //    ViewBag.ProcessResult = false;
                //    ViewBag.ErrorMessage = "Please enter the date of birth to continue!";
                //    return View(vm);
                //}
                


                if (vm.Email == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the email address to continue!";
                    return View(vm);
                }

                if (vm.Phone == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter at least one phone contact to continue! If more than one, separate with a comma";
                    return View(vm);
                }

                CandidateProfileSearchVM cps = new CandidateProfileSearchVM
                {
                    CandidateID = vm.CandidateID,
                    UserName = vm.UserName,

                    NationalID = vm.NationalID,
                    PassportNo = vm.PassportNo,
                    Surname = vm.Surname,
                    FirstName = vm.FirstName,
                    MiddleName = vm.MiddleName,
                    Gender = vm.Gender,
                    DOB = (DateTime)vm.BirthDate,
                    Phone = vm.Phone
                };

                //only admin can change email
                if (ORSDataProvider.GetUserRoleList(userName).IndexOf("Recruiter") >= 0)
                {
                    cps.Email = vm.Email;
                }

                if (CandidateProfileExists(cps))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Another profile already exists for the changes!";
                    return View(vm);
                }

                Candidate cand = await db.Candidates.FindAsync(vm.CandidateID);

                if (cand != null)
                {
                    cand.Surname = vm.Surname;
                    cand.FirstName = vm.FirstName;
                    cand.MiddleName = vm.MiddleName;
                    cand.Gender = vm.Gender;
                    cand.BirthDate = vm.BirthDate;
                    cand.Email = vm.Email;
                    cand.Phone = vm.Phone;
                    cand.ResidentialAddress = vm.ResidentialAddress;
                    cand.PostalAddress = vm.PostalAddress;
                    cand.City = vm.City;
                    cand.NationalID = vm.NationalID;
                    cand.PassportNo = vm.PassportNo;
                    cand.Nationality = vm.Nationality;
                    cand.LastUpdateDate = DateTime.Now;
                    cand.LastUpdatedBy = SecurityDataProvider.GetCurrentUserName();

                    db.Entry(cand).State = EntityState.Modified;

                    try
                    {
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate " + cand.Surname + " " + cand.FirstName + " modified", "Candidate Profile", (string)Session["CurrentUser"]);

                    }
                    catch (Exception e)
                    {
                        var errMsg = Utils.GetInnerErrors(e);
                        Utils.LogError(errMsg);
                        Log.Error(e, errMsg);

                    }



                    return RedirectToAction("Edit",new { id = vm.CandidateID});
                }



            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        [CustomAuthorize("Candidate_EditMyProfile")]
        public async Task<ActionResult> EditMyProfile(int? id)
        {
            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != (int)id)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }


            if (id == null)
            {
                //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return RedirectToAction("Create");
            }
            Candidate candidate = await db.Candidates.FindAsync(id);
            CandidateVM cand = new CandidateVM();

            if (candidate == null)
            {
                return HttpNotFound();
            }
            else
            {
                cand.CandidateID = candidate.CandidateID;
                cand.Surname = candidate.Surname;
                cand.FirstName = candidate.FirstName;
                cand.MiddleName = candidate.MiddleName;
                cand.Gender = candidate.Gender;
                cand.BirthDate = candidate.BirthDate;
                cand.Email = candidate.Email;
                cand.Phone = candidate.Phone;
                cand.ResidentialAddress = candidate.ResidentialAddress;
                cand.PostalAddress = candidate.PostalAddress;
                cand.City = candidate.City;
                cand.NationalID = candidate.NationalID;
                cand.PassportNo = candidate.PassportNo;
                cand.Nationality = candidate.Nationality;
                cand.Portrait = candidate.Portrait;
                cand.BirthDateString = ((DateTime)candidate.BirthDate).ToString("dd-MMM-yyyy");

            }

            //store the Candidate ID
            Session["CandidateID"] = id;
            ViewBag.CandidateID = id;

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(cand);
        }

        // POST: Candidate/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]

        //[Bind(Include = "CandidateID,Surname,FirstName,MiddleName,Gender,DOB,Email,Phone,ResidentialAddress,PostalAddress,City,NationalID")]
        public async Task<ActionResult> EditMyProfile(CandidateVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {

                if (vm.NationalID == null && vm.PassportNo == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "A national ID or Passport is required!";
                    return View(vm);
                }
                //Validate the mandatory fields
                if (vm.Surname == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the surname to continue!";
                    return View(vm);
                }

                if (vm.BirthDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter the date of birth to continue!";
                    return View(vm);
                }


                if (vm.Phone == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Please enter at least one phone contact to continue! If more than one, separate with a comma";
                    return View(vm);
                }

                CandidateProfileSearchVM cps = new CandidateProfileSearchVM
                {
                    CandidateID = vm.CandidateID,
                    UserName = vm.UserName,
                    NationalID = vm.NationalID,
                    PassportNo = vm.PassportNo,
                    Surname = vm.Surname,
                    FirstName = vm.FirstName,
                    MiddleName = vm.MiddleName,
                    Gender = vm.Gender,
                    DOB = (DateTime)vm.BirthDate,
                    Phone = vm.Phone
                };

                if (CandidateProfileExists(cps))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Another profile already exists for the changes!";
                    return View(vm);
                }

                Candidate cand = await db.Candidates.FindAsync(vm.CandidateID);

                if (cand != null)
                {
                    cand.Surname = vm.Surname;
                    cand.FirstName = vm.FirstName;
                    cand.MiddleName = vm.MiddleName;
                    cand.Gender = vm.Gender;
                    cand.BirthDate = vm.BirthDate;
                    cand.Email = vm.Email;
                    cand.Phone = vm.Phone;
                    cand.ResidentialAddress = vm.ResidentialAddress;
                    cand.PostalAddress = vm.PostalAddress;
                    cand.City = vm.City;
                    cand.NationalID = vm.NationalID;
                    cand.PassportNo = vm.PassportNo;
                    cand.Nationality = vm.Nationality;
                    cand.LastUpdateDate = DateTime.Now;
                    cand.LastUpdatedBy = SecurityDataProvider.GetCurrentUserName();

                    db.Entry(cand).State = EntityState.Modified;
                    //await db.SaveChangesAsync();

                    try
                    {
                        await db.SaveChangesAsync();
                        //log the event
                        SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate " + cand.Surname + " " + cand.FirstName + " modified", "Candidate Profile", (string)Session["CurrentUser"]);

                    }
                    catch (Exception e)
                    {
                        var errMsg = Utils.GetInnerErrors(e);
                        Utils.LogError(errMsg);
                        Log.Error(e, errMsg);

                    }



                    return RedirectToAction("Edit", new { id = vm.CandidateID });
                }



            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }


        // GET: Candidate/Delete/5
        [CustomAuthorize("Candidate_Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            Candidate candidate = await db.Candidates.FindAsync(id);
            if (candidate == null)
            {
                return HttpNotFound();
            }

            //check if there are applications
            var model = (from m in db.Appns
                         where m.CandidateID == id
                         select m).FirstOrDefaultAsync();
            if (model != null)
            {
                //return an error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You cannot remove this profile because it has applications.  You can however modify elements of the profile!",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "MyProfile",
                    ControllerName2 = "Candidate",
                    ObjectRouteValues2 = new { id },
                    Prompt = "The operation is aborted",
                    Title = "Profile Delete Error",
                    ErrorID = 1

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }

            CandidateVM cand = new CandidateVM();

            if (candidate == null)
            {
                return HttpNotFound();
            }
            else
            {
                cand.CandidateID = candidate.CandidateID;
                cand.Surname = candidate.Surname;
                cand.FirstName = candidate.FirstName;
                cand.MiddleName = candidate.MiddleName;
                cand.Gender = candidate.Gender;
                cand.BirthDate = candidate.BirthDate;
                cand.Email = candidate.Email;
                cand.Phone = candidate.Phone;
                cand.ResidentialAddress = candidate.ResidentialAddress;
                cand.PostalAddress = candidate.PostalAddress;
                cand.City = candidate.City;
                cand.NationalID = candidate.NationalID;
                cand.PassportNo = candidate.PassportNo;
                cand.Nationality = candidate.Nationality;
                cand.Portrait = candidate.Portrait;
            }


            return View(cand);
        }

        // POST: Candidate/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            //Candidate candidate = db.Candidates.FindAsync(id);
            //db.Candidates.Remove(candidate);
            //await db.SaveChangesAsync();


            //delete references
            var referee = await (from m in db.Referees
                        where m.CandidateID == id
                        select m).ToListAsync();

            for (int i = 0; i < referee.Count(); i++)
            {
                db.Referees.Remove(referee[i]);
                await db.SaveChangesAsync();
            }

            //delete competences
            var comp = await (from m in db.Competences
                           where m.CandidateID == id
                           select m).ToListAsync();

            for (int i = 0; i < comp.Count(); i++)
            {
                db.Competences.Remove(comp[i]);
                await db.SaveChangesAsync();
            }

            //delete publications
            var pub = await (from m in db.Publications
                           where m.CandidateID == id
                           select m).ToListAsync();

            for (int i = 0; i < pub.Count(); i++)
            {
                db.Publications.Remove(pub[i]);
                await db.SaveChangesAsync();
            }
            //delete employmnet details
            var det = await (from m in db.EmplmtDetails
                       from n in db.Emplmts
                           where n.CandidateID == id && m.EmplmtID == n.EmplmtID
                           select m).ToListAsync();
            

            for (int i = 0; i < det.Count(); i++)
            {
                db.EmplmtDetails.Remove(det[i]);
                await db.SaveChangesAsync();
            }
            //delete employments 
            var rmp = await (from m in db.Emplmts
                           where m.CandidateID == id
                           select m).ToListAsync();

            for (int i = 0; i < rmp.Count(); i++)
            {
                db.Emplmts.Remove(rmp[i]);
                await db.SaveChangesAsync();
            }
            //delete professional qualifications
            var qlf = await (from m in db.Qualfns
                           where m.CandidateID == id
                           select m).ToListAsync();

            for (int i = 0; i < qlf.Count(); i++)
            {
                db.Qualfns.Remove(qlf[i]);
                await db.SaveChangesAsync();
            }
            //delete courses
            var course = await (from m in db.InstnMajors
                          from n in db.Instns
                           where n.CandidateID == id && m.InstnID == n.InstnID
                           select m).ToListAsync();

            for (int i = 0; i < course.Count(); i++)
            {
                db.InstnMajors.Remove(course[i]);
                await db.SaveChangesAsync();
            }

            //delete institutions
            var inst = await (from m in db.Instns
                           where m.CandidateID == id
                           select m).ToListAsync();

            for (int i = 0; i < inst.Count(); i++)
            {
                db.Instns.Remove(inst[i]);
                await db.SaveChangesAsync();
            }

            //candidates
            var cand = await (from m in db.Candidates
                           where m.CandidateID == id
                           select m).ToListAsync();

            for (int i = 0; i < cand.Count(); i++)
            {
                db.Candidates.Remove(cand[i]);
                //await db.SaveChangesAsync();

                try
                {
                    await db.SaveChangesAsync();
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.DELETE, "Candidate " + cand[i].Surname + " " + cand[i].FirstName + " was removed", "Candidate Profile", (string)Session["CurrentUser"]);

                }
                catch (Exception e)
                {
                    var errMsg = Utils.GetInnerErrors(e);
                    Utils.LogError(errMsg);
                    Log.Error(e, errMsg);

                }


            }
            return RedirectToAction("Home","Index","Home");
        }


        [ValidateInput(false)]
        public ActionResult gvCandidatePartial()
        {
            var model = db.Candidates;
            return PartialView("_gvCandidatePartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvCandidatePartialAddNew(ORS.Models.Candidate item)
        {
            var model = db.Candidates;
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
            return PartialView("_gvCandidatePartial", model.ToListAsync());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvCandidatePartialUpdate(ORS.Models.Candidate item)
        {
            var model = db.Candidates;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefaultAsync(it => it.CandidateID == item.CandidateID);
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
            return PartialView("_gvCandidatePartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvCandidatePartialDelete(System.Int32 CandidateID)
        {
            var model = db.Candidates;
            if (CandidateID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.CandidateID == CandidateID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("_gvCandidatePartial", model.ToListAsync());
        }
        #endregion Candidates

        #region Institutions

        /// <summary>
        /// Adds an institution to a candidate profile
        /// </summary>
        /// <param name="id">CandidateID</param>
        /// <returns></returns>
        /// 

        [CustomAuthorize("Candidate_AddCandidateInstn")]
        public ActionResult AddCandidateInstn(int id)
        {
            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != id)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }

            ViewBag.CandidateID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            InstnVM ivm = new InstnVM()
            {
                CandidateID = id
            };
            return View(ivm);
        }

        // POST: Candidate/AddCandidateInstn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCandidateInstn(InstnVM ivm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (ivm.StartDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Start date is required";
                    return View(ivm);
                }

                if (ivm.EndDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "End date is required";
                    return View(ivm);
                }

                if (ivm.InstnType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Institution type is required";
                    return View(ivm);
                }
                if (ivm.Category == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Institution category is required";
                    return View(ivm);
                }
                if (ivm.InstnName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Institution name is required";
                    return View(ivm);
                }

                if (ivm.InstnType == "Secondary")
                {
                    if (ivm.Category == "University")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Conflicting institution type and category. Please enter valid values1";
                        return View(ivm);
                    }
                }

                if (ivm.InstnType == "Tertiary")
                {
                    if (ivm.Category == "Secondary")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Conflicting institution type and category. Please enter valid values!";
                        return View(ivm);
                    }
                }

                if (ivm.StartDate > ivm.EndDate)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The end date cannot be earlier than the start date";
                    return View(ivm);
                }

                if (ivm.StartDate > DateTime.Today || ivm.EndDate > DateTime.Today)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Start or end date - out of range";
                    return View(ivm);
                }


                Instn instn = new Instn();
                instn.CandidateID = ivm.CandidateID;
                instn.City = ivm.City;
                instn.InstnName = ivm.InstnName;
                instn.InstnType = ivm.InstnType;
                instn.Category = ivm.Category;
                instn.StartDate = ivm.StartDate;
                instn.EndDate = ivm.EndDate;
                instn.InstnPhone = ivm.InstnPhone;
                instn.InstnEmail = ivm.InstnEmail;
                instn.InstnAddress = ivm.InstnAddress;
                instn.InstnWebsite = ivm.InstnWebsite;

                instn.CreateDate = DateTime.Now;
                instn.CreatedBy = (string)Session["CurrentUser"];
                instn.Location = ivm.Location;

                db.Instns.Add(instn);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch(Exception e)
                {
                    db.Instns.Remove(instn);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes were not saved. Error: " + e.Message;
                    Log.Error(e, "Changes were not saved. Error: ");

                    return View(ivm);
                }
                

                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate institution " + instn.InstnName + " added", "Institution", (string)Session["CurrentUser"]);

                //if institution is not existing then add it
                if (!ORSDataProvider.IsExistingLOV(ivm.Category, ivm.InstnName))
                {
                    ListOfValue lv = new ListOfValue
                    {
                        LOVType = ivm.Category,
                        LOVCode = ivm.InstnName,
                        LOVDescription = ivm.InstnName,
                        LOVDetail3 = ivm.Location
                    };

                    db.ListOfValues.Add(lv);
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch
                    {
                        //do nothing
                    }
                    
                }
                return RedirectToAction("AddInstnQualfn", new { id = instn.InstnID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(ivm);
        }

        // GET: Candidate/EditCandidateInstn/1
        /// <summary>
        /// Edit an institution
        /// </summary>
        /// <param name="id">InstnID</param>
        /// <returns></returns>
        /// 

        [CustomAuthorize("Candidate_EditCandidateInstn")]
        public async Task<ActionResult> EditCandidateInstn(int id)
        {
            Instn inst = await db.Instns.FindAsync(id);
            if (inst == null)
                return HttpNotFound();

            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != inst.CandidateID)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }


            InstnVM ivm = new InstnVM()
            {
                InstnID = inst.InstnID,
                CandidateID = inst.CandidateID,
                Category = inst.Category,
                City = inst.City,
                EndDate = inst.EndDate,
                InstnAddress = inst.InstnAddress,
                InstnEmail = inst.InstnEmail,
                InstnName = inst.InstnName,
                InstnPhone = inst.InstnPhone,
                InstnType = inst.InstnType,
                InstnWebsite = inst.InstnWebsite,
                StartDate = inst.StartDate,
                Location = inst.Location
            };

            ViewBag.CandidateID = inst.CandidateID;
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(ivm);
        }

        // POST: Candidate/EditCandidateInstn/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCandidateInstn(InstnVM ivm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (ivm.StartDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Start date is required";
                    return View(ivm);
                }

                if (ivm.EndDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "End date is required";
                    return View(ivm);
                }

                if (ivm.InstnType == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Institution type is required";
                    return View(ivm);
                }
                if (ivm.Category == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Institution category is required";
                    return View(ivm);
                }
                if (ivm.InstnName == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Institution name is required";
                    return View(ivm);
                }

                if (ivm.InstnType == "Secondary")
                {
                    if (ivm.Category == "University")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Conflicting institution type and category. Please enter valid values1";
                        return View(ivm);
                    }
                }

                if (ivm.InstnType == "Tertiary")
                {
                    if (ivm.Category == "Secondary")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Conflicting institution type and category. Please enter valid values!";
                        return View(ivm);
                    }
                }

                if (ivm.StartDate > ivm.EndDate)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The end date cannot be earlier than the start date";
                    return View(ivm);
                }

                if (ivm.StartDate > DateTime.Today || ivm.EndDate > DateTime.Today)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Start or end date - out of range";
                    return View(ivm);
                }



                Instn i = await db.Instns.FindAsync(ivm.InstnID);

                if (i == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "An error occurred and Changes could not be saved";
                    return View(ivm);
                }
                i.CandidateID = ivm.CandidateID;
                i.City = ivm.City;
                i.InstnName = ivm.InstnName;
                i.InstnType = ivm.InstnType;
                i.Category = ivm.Category;
                i.StartDate = ivm.StartDate;
                i.EndDate = ivm.EndDate;
                i.InstnPhone = ivm.InstnPhone;
                i.InstnEmail = ivm.InstnEmail;
                i.InstnAddress = ivm.InstnAddress;
                i.InstnWebsite = ivm.InstnWebsite;

                i.CreateDate = DateTime.Now;
                i.CreatedBy = (string)Session["CurrentUser"];
                i.Location = ivm.Location;

                db.Entry(i).State = EntityState.Modified;

                try
                {
                    await db.SaveChangesAsync();
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Changes could not be saved! Error " + e.Message;
                    Log.Error(e, "Changes could not be saved! Error ");
                }
                
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate institution " + i.InstnName + " modified", "Institution", (string)Session["CurrentUser"]);

                return RedirectToAction("Edit", new { id = ivm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors!";
            }

            
            return View(ivm);
        }


        [ValidateInput(false)]
        public ActionResult gvInstnPartial(int id)
        {
            var model = from m in db.Instns
                        where m.CandidateID == id
                        select m;
            return PartialView("_gvInstnPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvInstnPartialAddNew(ORS.Models.Instn item)
        {
            var model = db.Instns;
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
            return PartialView("_gvInstnPartial", model.ToListAsync());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvInstnPartialUpdate(ORS.Models.Instn item)
        {
            var model = db.Instns;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefaultAsync(it => it.InstnID == item.InstnID);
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
            return PartialView("_gvInstnPartial", model.ToListAsync());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvInstnPartialDelete(System.Int32 InstnID)
        {
            var model = db.Instns;
            var candidateID = 0;

            if (InstnID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.InstnID == InstnID);
                    if (item != null)
                    {
                        candidateID = item.CandidateID;
                        model.Remove(item);
                    }
                        
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Instns
                        where m.CandidateID == candidateID
                        select m;

            return PartialView("_gvInstnPartial", model1.ToListAsync());
        }

        #endregion Institutions

        #region Qualifications
        //ORS.Models.BORDBEntities db3 = new ORS.Models.BORDBEntities();
        /// <summary>
        /// Adds qualifications for the selected institution
        /// </summary>
        /// <param name="id">InstnID</param>
        /// <returns>View</returns>
        [CustomAuthorize("Candidate_AddInstnQualfn")]
        public async Task<ActionResult> AddInstnQualfn(int id)
        {
            Instn instn = await db.Instns.FindAsync(id);
            if (instn == null)
            {
                return HttpNotFound();
            }

            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != instn.CandidateID)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1,
                            HtmlAttributes = new {  }

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }

            ViewBag.InstnID = id;
            ViewBag.CandidateID = instn.CandidateID;
            string level = "";
            string awardInst = "";

            if (instn.Category == "University")
            {
                level = "BD";
                awardInst = instn.InstnName;
            }
            else if (instn.Category == "Secondary School")
            {
                level = "SS";
                awardInst = "Uganda National Examination Board";
            }
            else if (instn.Category == "Vocational School")
            {
                level = "Dip";
            }
            else if (instn.Category == "Other")
            {
                level = "PGDip";
            }

            InstnQualfnVM vm = new InstnQualfnVM()
            {
                CandidateID = instn.CandidateID,
                AcademicLevel = level,
                DefaultLevel = level,
                //ViewPage = strPage,
                //Course = ORSDataProvider.GetCandidateCourse(id, level),
                //AwardDate = ORSDataProvider.GetCandidateCourseDate(id, level),
                //AwardInstn = ORSDataProvider.GetCandidateCourseInstitution(id, level)
                //AwardInstn = instn.InstnName,
                AwardDate = instn.EndDate,
                OtherAwardEquivalent = null,
                InstnID = instn.InstnID,
                InstnType = instn.InstnType,
                Category = instn.Category,
                StartDate = instn.StartDate,
                EndDate = instn.EndDate,
                Instn = instn.InstnName,
                Location = instn.Location,
                AwardInstn = awardInst


            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.ResultPath = "";

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddInstnQualfn(InstnQualfnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.ResultPath = "";

            if (ModelState.IsValid)
            {
               
                if (vm.AcademicLevel != vm.DefaultLevel)
                {
                    vm.DefaultLevel = vm.AcademicLevel;
                    if (vm.AcademicLevel == "MD" || vm.AcademicLevel == "PhD")
                    {
                        vm.Award = "Unclassified";
                    }
                    return View(vm);
                }

                if (vm.StartDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The start date is required";
                    return View(vm);
                }
                if (vm.EndDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The end date is required";
                    return View(vm);
                }
                if (vm.AwardInstn == "New Authority")
                {
                    if (vm.NewAuthority != null)//add the new course to the LOV
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Exam Authority",
                            LOVCode = vm.NewAuthority,
                            LOVDescription = vm.NewAuthority,
                            LOVDetail1 = vm.Category,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);
                        
                        try
                        {
                            await db.SaveChangesAsync();
                            vm.AwardInstn = vm.NewAuthority;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The new authority could not be added to the list of values! Error: " + e.Message;
                            Log.Error(e, "The new authority could not be added to the list of values! Error: ");
                            return View(vm);
                        }


                    }

                    return View(vm);
                } else if (vm.Award == "New Award")
                {
                    if (vm.NewAwardType != null)//add the new course to the LOV
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Award Types",
                            LOVCode = vm.NewAwardType,
                            LOVDescription = vm.NewAwardType,
                            LOVDetail1 = vm.AcademicLevel,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.Award = vm.NewAwardType;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The new award could not be added to the list of values! Error: " + e.Message;
                            Log.Error(e, "The new award could not be added to the list of values! Error: ");

                            return View(vm);
                        }
                    }

                    return View(vm);
                } else if (vm.Course == "New Course")
                {
                    if (vm.NewCourse != null)//add the new course to the LOV
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Courses",
                            LOVCode = vm.NewCourse,
                            LOVDescription = vm.NewCourse,
                            LOVDetail1 = vm.Category, 
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]

                        };

                        db.ListOfValues.Add(lv);
                        try
                        {
                            await db.SaveChangesAsync();
                            vm.Course = vm.NewCourse;
                        }
                        catch(Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "New course could not be added to the list of values! Error: " + e.Message;
                            Log.Error(e, "The new course could not be added to the list of values! Error: ");

                            return View(vm);
                        }
                        
                    }

                    return View(vm);
                }

                if (vm.Course == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The course is required";
                    return View(vm);
                }

                if (vm.AwardDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The date of award is required";
                    return View(vm);
                }

                if (vm.AwardInstn == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The awarding authority or institution is required";
                    return View(vm);
                }


                //validate for each level
                switch (vm.AcademicLevel)
                {
                    case "SS":
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The grade is required";
                            return View(vm);
                        }

                        if (vm.Distinctions == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of distinctions is required. Please enter 0 if there is none";
                            return View(vm);
                        }
                        if (vm.Credits == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of credits is required. Please enter 0 if there is none";
                            return View(vm);
                        }
                        break;
                    case "HS":
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The grade is required";
                            return View(vm);
                        }

                        if (vm.PrincipalPasses == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of principal passes is required. Please enter 0 if there is none";
                            return View(vm);
                        }
                        break;
                    case "PPC":
                        break;
                    case "PSC":

                        break;
                    case "Dip":
                        break;
                    case "HDip":
                        break;
                    case "BD":
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The class of degree is required";
                            return View(vm);
                        }
                        if (vm.Location == "Local" && vm.GradingScheme != "CGPA")
                        {
                            vm.GradingScheme = "CGPA";
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "All local universities must use the CGPA grading scheme";
                            return View(vm);
                        }
                        if (vm.GradingScheme == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The grading scheme is required";
                            return View(vm);
                        }
                        if (vm.GradingScheme == "CGPA")
                        {
                            if (vm.Award != "Unclassified")
                            {
                                if (vm.GPA == 0)
                                {
                                    ViewBag.ProcessResult = false;
                                    ViewBag.ErrorMessage = "The CGPA cannot be zero or empty! Please enter a valid CGPA";
                                    return View(vm);
                                }
                            }
                            

                        }
                        else
                        {
                            if (vm.OtherAwardPoints == null)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The final score or assessment is required!";
                                return View(vm);
                            }

                            if (vm.OtherAwardEquivalent == null)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The equivalent Uganda class of degree is required!";
                                return View(vm);
                            }

                        }
                        vm.Instn = vm.AwardInstn;
                        break;
                    case "MD":
                        vm.Instn = vm.AwardInstn;
                        break;
                    case "PhD":
                        vm.Instn = vm.AwardInstn;
                        break;
                    case "PC":
                        vm.Instn = vm.AwardInstn;
                        break;

                }

                //if save is not flagged then return
                if (vm.SaveForm == 0)
                {
                    return View(vm);
                }

                //save the course and class of qualification

                InstnMajor major = new InstnMajor
                {
                    InstnID = vm.InstnID,
                    Course = vm.Course,
                    Major = vm.Major,
                    Credits = vm.Credits,
                    FinalScore = vm.FinalScore,
                    AcademicLevel = vm.AcademicLevel,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate,

                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]

                };

                db.InstnMajors.Add(major);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException e)
                {
                    db.InstnMajors.Remove(major);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                    Log.Error(e, "The changes could not be saved ");

                    return View(vm);
                }
                

                Qualfn qfn = new Qualfn()
                {
                    CandidateID = vm.CandidateID,
                    AcademicLevel = vm.AcademicLevel,
                    Award = vm.Award,
                    Course = vm.Course,
                    GPA = vm.GPA,
                    AwardDate = vm.AwardDate,
                    Instn = vm.Instn,
                    OtherAward = vm.OtherAward,
                    OtherAwardEquivalent = vm.OtherAwardEquivalent,
                    OtherAwardPoints = vm.OtherAwardPoints,
                    AwardInstn = vm.AwardInstn,
                    GradingScheme = vm.GradingScheme,

                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Credits = vm.Credits,
                    Distinctions = vm.Distinctions,
                    Passes = vm.Passes,
                    PrincipalPasses = vm.PrincipalPasses
                    
                };


                db.Qualfns.Add(qfn);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException e)
                {
                    db.Qualfns.Remove(qfn);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                    Log.Error(e, "The changes could not be saved ");
                    return View(vm);
                }

                
                //return RedirectToAction("Edit", new { id = vm.CandidateID });
                //initialize vm and return
                Instn instn = await db.Instns.FindAsync(vm.InstnID);
                string level = "";

                if (vm.Category == "University")
                {
                    level = "BD";
                }
                else if (vm.Category == "Secondary School")
                {
                    level = "SS";
                }
                else if (vm.Category == "Vocational School")
                {
                    level = "Dip";
                }
                InstnQualfnVM vm1 = new InstnQualfnVM()
                {
                    CandidateID = vm.CandidateID,
                    AcademicLevel = level,
                    DefaultLevel = level,
                    AwardDate = instn.EndDate,
                    OtherAwardEquivalent = null,
                    InstnID = instn.InstnID,
                    InstnType = instn.InstnType,
                    Category = instn.Category,
                    StartDate = instn.StartDate,
                    EndDate = instn.EndDate,
                    Instn = instn.InstnName


                };
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "Qualification successfully saved! You can add another qualification or click Candidate Profile to return to profile page";
                ViewBag.ResultPath = "";

                return View(vm1);

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);

        }


        public async Task<ActionResult> EditInstnQualfn(int id)
        {
            //get the qualifn
            Qualfn qfn = await db.Qualfns.FindAsync(id);
            if (qfn == null)
            {
                return HttpNotFound();
            }

            var acLevel = qfn.AcademicLevel;
            var aCourse = qfn.Course;
            var aCandidate = qfn.CandidateID;
            var user = (string)Session["CurrentUser"];

            InstnMajor major = await db.InstnMajors.FirstOrDefaultAsync(it => it.AcademicLevel == acLevel && it.Course == aCourse 
                                && it.CreatedBy == user);
            if (major == null)
            {
                return HttpNotFound();
            }

            id = major.InstnID;
            

            Instn instn = await db.Instns.FindAsync(id);
            if (instn == null)
            {
                return HttpNotFound();
            }

            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != instn.CandidateID)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1,
                            HtmlAttributes = new { }

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }

            ViewBag.InstnID = id;
            ViewBag.CandidateID = instn.CandidateID;
            //string level;
            string awardInst = "";

            if (instn.Category == "University")
            {
                //level = "BD";
                awardInst = instn.InstnName;
            }
            else if (instn.Category == "Secondary School")
            {
                //level = "SS";
                awardInst = "Uganda National Examination Board";
            }
            else if (instn.Category == "Vocational School")
            {
                //level = "Dip";
            }

            InstnQualfnVM vm = new InstnQualfnVM()
            {
                CandidateID = instn.CandidateID,
                AcademicLevel = qfn.AcademicLevel,
                DefaultLevel = qfn.AcademicLevel,
                //ViewPage = strPage,
                //Course = ORSDataProvider.GetCandidateCourse(id, level),
                //AwardDate = ORSDataProvider.GetCandidateCourseDate(id, level),
                //AwardInstn = ORSDataProvider.GetCandidateCourseInstitution(id, level)
                //AwardInstn = instn.InstnName,
                InstnID = instn.InstnID,
                InstnType = instn.InstnType,
                Category = instn.Category,
                StartDate = major.StartDate,
                EndDate = major.EndDate,
                Location = instn.Location,
                Course = qfn.Course,
                Credits = qfn.Credits,
                Distinctions = qfn.Distinctions,
                PrincipalPasses = qfn.PrincipalPasses,
                Award = qfn.Award,
                GPA = qfn.GPA,
                AwardDate = qfn.AwardDate,
                Instn = qfn.Instn,
                OtherAward = qfn.OtherAward,
                OtherAwardPoints = qfn.OtherAwardPoints,
                OtherAwardEquivalent = qfn.OtherAwardEquivalent,
                AwardInstn = qfn.AwardInstn,
                GradingScheme = qfn.GradingScheme,
                MajorID = major.MajorID,
                QualfnID = qfn.QualfnID



            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.ResultPath = "";

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditInstnQualfn(InstnQualfnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.ResultPath = "";

            if (ModelState.IsValid)
            {

                if (vm.AcademicLevel != vm.DefaultLevel)
                {
                    vm.DefaultLevel = vm.AcademicLevel;
                    if (vm.AcademicLevel == "MD" || vm.AcademicLevel == "PhD")
                    {
                        vm.Award = "Unclassified";
                    }
                    return View(vm);
                }

                if (vm.StartDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The start date is required";
                    return View(vm);
                }
                if (vm.EndDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The end date is required";
                    return View(vm);
                }
                if (vm.AwardInstn == "New Authority")
                {
                    if (vm.NewAuthority != null)//add the new course to the LOV
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Exam Authority",
                            LOVCode = vm.NewAuthority,
                            LOVDescription = vm.NewAuthority,
                            LOVDetail1 = vm.Category,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.AwardInstn = vm.NewAuthority;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The new authority could not be added to the list of values! Error: " + e.Message;
                            return View(vm);
                        }


                    }

                    return View(vm);
                }
                else if (vm.Award == "New Award")
                {
                    if (vm.NewAwardType != null)//add the new course to the LOV
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Award Types",
                            LOVCode = vm.NewAwardType,
                            LOVDescription = vm.NewAwardType,
                            LOVDetail1 = vm.AcademicLevel,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]
                        };

                        db.ListOfValues.Add(lv);

                        try
                        {
                            await db.SaveChangesAsync();
                            vm.Award = vm.NewAwardType;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The new award could not be added to the list of values! Error: " + e.Message;
                            return View(vm);
                        }
                    }

                    return View(vm);
                }
                else if (vm.Course == "New Course")
                {
                    if (vm.NewCourse != null)//add the new course to the LOV
                    {
                        ListOfValue lv = new ListOfValue
                        {
                            LOVType = "Courses",
                            LOVCode = vm.NewCourse,
                            LOVDescription = vm.NewCourse,
                            LOVDetail1 = vm.Category,
                            LOVDetail2 = 1,
                            CreateDate = DateTime.Now,
                            CreatedBy = (string)Session["CurrentUser"]

                        };

                        db.ListOfValues.Add(lv);
                        try
                        {
                            await db.SaveChangesAsync();
                            vm.Course = vm.NewCourse;
                        }
                        catch (Exception e)
                        {
                            db.ListOfValues.Remove(lv);
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "New course could not be added to the list of values! Error: " + e.Message;
                            return View(vm);
                        }

                    }

                    return View(vm);
                }

                if (vm.Course == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The course is required";
                    return View(vm);
                }

                if (vm.AwardDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The date of award is required";
                    return View(vm);
                }

                if (vm.AwardInstn == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The awarding authority or institution is required";
                    return View(vm);
                }


                //validate for each level
                switch (vm.AcademicLevel)
                {
                    case "SS":
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The grade is required";
                            return View(vm);
                        }

                        if (vm.Distinctions == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of distinctions is required. Please enter 0 if there is none";
                            return View(vm);
                        }
                        if (vm.Credits == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of credits is required. Please enter 0 if there is none";
                            return View(vm);
                        }
                        break;
                    case "HS":
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The grade is required";
                            return View(vm);
                        }

                        if (vm.PrincipalPasses == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of principal passes is required. Please enter 0 if there is none";
                            return View(vm);
                        }
                        break;
                    case "PPC":
                        break;
                    case "PSC":

                        break;
                    case "Dip":
                        break;
                    case "HDip":
                        break;
                    case "BD":
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The class of degree is required";
                            return View(vm);
                        }
                        if (vm.Location == "Local" && vm.GradingScheme != "CGPA")
                        {
                            vm.GradingScheme = "CGPA";
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "All local universities must use the CGPA grading scheme";
                            return View(vm);
                        }
                        if (vm.GradingScheme == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The grading scheme is required";
                            return View(vm);
                        }
                        if (vm.GradingScheme == "CGPA")
                        {
                            if (vm.GPA == 0)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The CGPA cannot be zero or empty! Please enter a valid CGPA";
                                return View(vm);
                            }

                        }
                        else
                        {
                            if (vm.OtherAwardPoints == null)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The final score or assessment is required!";
                                return View(vm);
                            }

                            if (vm.OtherAwardEquivalent == null)
                            {
                                ViewBag.ProcessResult = false;
                                ViewBag.ErrorMessage = "The equivalent Uganda class of degree is required!";
                                return View(vm);
                            }

                        }
                        vm.Instn = vm.AwardInstn;
                        break;
                    case "MD":
                        vm.Instn = vm.AwardInstn;
                        break;
                    case "PhD":
                        vm.Instn = vm.AwardInstn;
                        break;
                    case "PC":
                        vm.Instn = vm.AwardInstn;
                        break;

                }

                //if save is not flagged then return
                if (vm.SaveForm == 0)
                {
                    return View(vm);
                }

                //save the course and class of qualification

                InstnMajor major = await db.InstnMajors.FindAsync(vm.MajorID);
                if (major == null)
                {
                    return HttpNotFound();
                }

                major.InstnID = vm.InstnID;
                major.Course = vm.Course;
                //major.Major = vm.Major;
                //major.Credits = vm.Credits;
                //major.FinalScore = vm.FinalScore;
                major.AcademicLevel = vm.AcademicLevel;
                major.StartDate = vm.StartDate;
                major.EndDate = vm.EndDate;

                major.LastUpdateDate = DateTime.Now;
                major.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(major).State = EntityState.Modified;

                //db.InstnMajors.Add(major);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                    return View(vm);
                }

                Qualfn qfn = await db.Qualfns.FindAsync(vm.QualfnID);


                qfn.CandidateID = vm.CandidateID;
                qfn.AcademicLevel = vm.AcademicLevel;
                qfn.Award = vm.Award;
                qfn.Course = vm.Course;
                qfn.GPA = vm.GPA;
                qfn.AwardDate = vm.AwardDate;
                qfn.Instn = vm.Instn;
                qfn.OtherAward = vm.OtherAward;
                qfn.OtherAwardEquivalent = vm.OtherAwardEquivalent;
                qfn.OtherAwardPoints = vm.OtherAwardPoints;
                qfn.AwardInstn = vm.AwardInstn;
                qfn.GradingScheme = vm.GradingScheme;

                qfn.Credits = vm.Credits;
                qfn.Distinctions = vm.Distinctions;
                qfn.Passes = vm.Passes;
                qfn.PrincipalPasses = vm.PrincipalPasses;
                qfn.LastUpdateDate = DateTime.Now;
                qfn.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(qfn).State = EntityState.Modified;
                //db.Qualfns.Add(qfn);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                    return View(vm);
                }


                return RedirectToAction("Edit", new { id = vm.CandidateID });
                //initialize vm and return
                /*
                Instn instn = db.Instns.FindAsync(vm.InstnID);
                string level = "";

                if (vm.Category == "University")
                {
                    level = "BD";
                }
                else if (vm.Category == "Secondary School")
                {
                    level = "SS";
                }
                else if (vm.Category == "Vocational School")
                {
                    level = "Dip";
                }
                InstnQualfnVM vm1 = new InstnQualfnVM()
                {
                    CandidateID = vm.CandidateID,
                    AcademicLevel = level,
                    DefaultLevel = level,
                    AwardDate = instn.EndDate,
                    OtherAwardEquivalent = null,
                    InstnID = instn.InstnID,
                    InstnType = instn.InstnType,
                    Category = instn.Category,
                    StartDate = instn.StartDate,
                    EndDate = instn.EndDate,
                    Instn = instn.InstnName


                };
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "Qualification successfully saved! You can add another qualification or click Candidate Profile to return to profile page";
                ViewBag.ResultPath = "";

                return View(vm1);
                */
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);

        }





        [CustomAuthorize("Candidate_AddCandidateQualfn")]
        public async Task<ActionResult> AddCandidateQualfn(int id, string level)
        {

            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != id)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1,
                            HtmlAttributes = new { @class = "navbtn"}

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }

            string strPage = "AddCandidateQualfn";
            //"School Certificate", "Diploma", "High Diploma", "Bachelors Degree", "Masters Degree", "PhD", "Professional Certificate"
            switch (level)
            {
                case "PS":
                    strPage = "AddPSchoolCertificate";
                    break;
                case "SS":
                    strPage = "AddSSchoolCertificate";
                    break;
                case "HS":
                    strPage = "AddHighSchoolCertificate";
                    break;
                case "PPC":
                    strPage = "AddPPSchoolCertificate";
                    break;
                case "PSC":
                    strPage = "AddPSSchoolCertificate";
                    break;
                case "Dip":
                    strPage = "AddDiploma";
                    break;
                case "HDip":
                    strPage = "AddDiploma";
                    break;
                case "BD":
                    strPage = "AddBachelor";
                    break;
                case "MD":
                    strPage = "AddMasters";
                    break;
                case "PhD":
                    strPage = "AddPhD";
                    break;
                case "PC":
                    strPage = "AddProfCertificate";
                    break;

            }

            ViewBag.CandidateID = id;

            QualfnVM vm = new QualfnVM()
            {
                CandidateID = id,
                AcademicLevel = level,
                ViewPage = strPage,
                Course = ORSDataProvider.GetCandidateCourse(id, level),
                AwardDate = ORSDataProvider.GetCandidateCourseDate(id, level),
                Instn = ORSDataProvider.GetCandidateCourseInstitution(id, level)
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.ResultPath = "";

            return View(strPage, vm);
        }

        // POST: Candidate/AddCandidateQualfn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCandidateQualfn(QualfnVM vm)
        {

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.ResultPath = "";

            if (ModelState.IsValid)
            {
                if (vm.Award == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The qualification awarded is required";
                    return View(vm.ViewPage, vm);
                }

                if (vm.AcademicLevel == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The academic level is required";
                    return View(vm.ViewPage, vm);
                }

                if (vm.GPA == 0)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The GPA scored is required";
                    return View(vm.ViewPage, vm);
                }

                if (vm.Course == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The course is required";
                    return View(vm.ViewPage, vm);
                }

                //check GPA

                //"Bachelor Degree", "Masters Degree", "PhD"
                //var inst = "";
                if (vm.AcademicLevel == "BD" || vm.AcademicLevel == "MD"  || vm.AcademicLevel == "PhD")
                {
                    if (vm.Instn == null)
                        vm.Instn = vm.AwardInstn;
                }

                
                Qualfn qfn = new Qualfn()
                {
                    CandidateID = vm.CandidateID,
                    AcademicLevel = vm.AcademicLevel,
                    Award = vm.Award,
                    Course = vm.Course,
                    GPA = vm.GPA,
                    AwardDate = vm.AwardDate,
                    Instn = vm.Instn,
                    OtherAward = vm.OtherAward,
                    OtherAwardEquivalent = vm.OtherAwardEquivalent,
                    OtherAwardPoints = vm.OtherAwardPoints,
                    AwardInstn = vm.AwardInstn,
                    GradingScheme = vm.GradingScheme,

                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],

                    Credits = vm.Credits,
                    PrincipalPasses = vm.PrincipalPasses,
                    Distinctions = vm.Distinctions
                };


                db.Qualfns.Add(qfn);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate qualification added", "Qualification", (string)Session["CurrentUser"]);

                return RedirectToAction("Edit", new { id = vm.CandidateID });
            }

            return View(vm.ViewPage, vm);
        }

        // GETT: Candidate/EditCandidateQualfn/1
        //arg id : QualfnID 

        [CustomAuthorize("Candidate_EditCandidateQualfn")]
        public async Task<ActionResult> EditCandidateQualfn(int id)
        {

            Qualfn qlfn = await db.Qualfns.FindAsync(id);
            if (qlfn == null)
                return HttpNotFound();


            string strPage = "EditCandidateQualfn";
            //"School Certificate", "Diploma", "High Diploma", "Bachelor Degree", "Masters Degree", "PhD", "Professional Certificate"
            switch (qlfn.AcademicLevel)
            {
                case "PS":
                    strPage = "EditPSchoolCertificate";
                    break;
                case "SS":
                    strPage = "EditSSchoolCertificate";
                    break;
                case "HS":
                    strPage = "EditHighSchoolCertificate";
                    break;
                case "PPC":
                    strPage = "EditPPSchoolCertificate";
                    break;
                case "PSC":
                    strPage = "EditPSSchoolCertificate";
                    break;
                case "Dip":
                    strPage = "EditDiploma";
                    break;
                case "HDip":
                    strPage = "EditDiploma";
                    break;
                case "BD":
                    strPage = "EditBachelor";
                    break;
                case "MD":
                    strPage = "EditMasters";
                    break;
                case "PhD":
                    strPage = "EditPhD";
                    break;
                case "PC":
                    strPage = "EditProfCertificate";
                    break;

            }


            ViewBag.CandidateID = qlfn.CandidateID;

            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != qlfn.CandidateID)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }

            QualfnVM vm = new QualfnVM()
            {
                QualfnID = qlfn.QualfnID,
                CandidateID = qlfn.CandidateID,
                AcademicLevel = qlfn.AcademicLevel,
                Award = qlfn.Award,
                AwardDate = qlfn.AwardDate,
                AwardInstn = qlfn.AwardInstn,
                GPA = qlfn.GPA,
                Course = qlfn.Course,
                Instn = qlfn.Instn,
                OtherAward = qlfn.OtherAward,
                OtherAwardEquivalent = qlfn.OtherAwardEquivalent,
                OtherAwardPoints = qlfn.OtherAwardPoints,
                GradingScheme = qlfn.GradingScheme,
                Distinctions = qlfn.Distinctions,
                Credits = qlfn.Credits,
                PrincipalPasses = qlfn.PrincipalPasses,
                ViewPage = strPage
                
                
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(strPage, vm);
        }

        // POST: Candidate/EditCandidateQualfn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCandidateQualfn(QualfnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            string strPage = "EditCandidateQualfn";

            


            if (ModelState.IsValid)
            {
                

                if (vm.AcademicLevel == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The academic level is required";
                    return View(strPage, vm);
                }
                if (vm.AwardDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The award date is required";
                    return View(strPage, vm);
                }


                if (vm.Course == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The course is required";
                    return View(strPage, vm);
                }

                switch (vm.AcademicLevel)
                {
                    case "PS":
                        strPage = "AddPSchoolCertificate";
                        break;
                    case "SS":
                        strPage = "AddSSchoolCertificate";
                        if (vm.Credits == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of credits is required! Enter zero for none";
                            return View(strPage, vm);
                        }
                        if (vm.Distinctions == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of distinctions is required! Enter zero for none";
                            return View(strPage, vm);
                        }
                        break;
                    case "HS":
                        strPage = "AddHighSchoolCertificate";
                        if (vm.PrincipalPasses == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The number of principal passes is required! Enter zero for none";
                            return View(strPage, vm);
                        }
                        break;
                    case "PPC":
                        strPage = "AddPPSchoolCertificate";
                        break;
                    case "PSC":
                        strPage = "AddPSSchoolCertificate";
                        break;
                    case "Dip":
                        strPage = "AddDiploma";
                        break;
                    case "HDip":
                        strPage = "AddDiploma";
                        break;
                    case "BD":
                        strPage = "AddBachelor";
                        if (vm.GradingScheme == "CGPA" && vm.GPA == 0)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The GPA scored is required";
                            return View(strPage, vm);
                        }
                        if (vm.Award == null)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "The class or grade is required";
                            return View(strPage, vm);
                        }
                        break;
                    case "MD":
                        strPage = "AddMasters";
                        break;
                    case "PhD":
                        strPage = "AddPhD";
                        break;
                    case "PC":
                        strPage = "AddProfCertificate";
                        break;

                }

                Qualfn qfn = await db.Qualfns.FindAsync(vm.QualfnID);
                if (qfn != null)
                {
                    
                    qfn.AcademicLevel = vm.AcademicLevel;
                    qfn.Award = vm.Award;
                    qfn.AwardInstn = vm.AwardInstn;
                    
                    qfn.Instn = vm.Instn;
                    qfn.Course = vm.Course;
                    qfn.GPA = vm.GPA;
                    qfn.AwardDate = vm.AwardDate;
                    
                    qfn.OtherAward = vm.OtherAward;
                    qfn.OtherAwardEquivalent = vm.OtherAwardEquivalent;
                    qfn.OtherAwardPoints = vm.OtherAwardPoints;
                    qfn.GradingScheme = vm.GradingScheme;
                    
                    qfn.LastUpdateDate = DateTime.Now;
                    qfn.LastUpdatedBy = (string)Session["CurrentUser"];

                    qfn.PrincipalPasses = vm.PrincipalPasses;
                    qfn.Credits = vm.Credits;
                    qfn.Distinctions = vm.Distinctions;


                    db.Entry(qfn).State = EntityState.Modified;
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch(Exception e)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The changes could not be saved. Error: " + e.Message;
                        return View(strPage, vm);
                    }
                    
                    //log the event
                    SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate qualification modified", "Qualification", (string)Session["CurrentUser"]);

                    return RedirectToAction("Edit", new { id = qfn.CandidateID });
                }

                
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";

            return View(strPage, vm);
        }




        [ValidateInput(false)]
        public ActionResult gvQualfnPartial(int id)
        {
           // var model = db.Qualfns;
            var model = from m in db.Qualfns
                        where m.CandidateID == id
                        select m;
            return PartialView("_gvQualfnPartial", model.ToList());
        }

        
        [HttpPost, ValidateInput(false)]
        public ActionResult gvQualfnPartialUpdate(ORS.Models.Qualfn item)
        {
            var model = db.Qualfns;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefaultAsync(it => it.QualfnID == item.QualfnID);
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

            var model1 = from m in db.Qualfns
                        where m.CandidateID == item.CandidateID
                        select m;
            return PartialView("_gvQualfnPartial", model1.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvQualfnPartialDelete(System.Int32 QualfnID)
        {
            var model = db.Qualfns;
            var candidateID = 0;
            if (QualfnID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.QualfnID == QualfnID);
                    if (item != null)
                    {
                        candidateID = item.CandidateID;
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Qualfns
                        where m.CandidateID == candidateID
                        select m;
            return PartialView("_gvQualfnPartial", model1.ToList());
        }

        #endregion Qualifications

        #region Majors

        /// <summary>
        /// Lists the majors for a selected qualification identified by parameter id
        /// </summary>
        /// <param name="id">InstnID</param>
        /// <returns>InstnMajors view</returns>
        /// 
        [CustomAuthorize("Candidate_InstnMajors")]
        public async Task<ActionResult> InstnMajors(int id)
        {
            var model = from m in db.InstnMajors
                        where m.InstnID == id
                        select m;

            ViewBag.InstnID = id;  //Employment ID

            int candidateID = (await (db.Instns.FirstOrDefaultAsync(it => it.InstnID == id))).CandidateID; //Get candidate ID from Employment record
            ViewBag.CandidateID = candidateID;

            //check if this edit is by a candidate
            //candidates can only edit their own profiles and no other
            if (Session["IsCandidate"] != null)
            {
                if ((bool)Session["IsCandidate"])  //if this is a candidate
                {
                    if (ORSDataProvider.MyProfileID((string)Session["CurrentUser"]) != candidateID)  //if id is not for the candidate
                    {
                        //return an error
                        ErrorVM e = new ErrorVM
                        {

                            ErrorMessage = "You have no permission to edit this record",
                            LinkText1 = "Home",
                            ActionName1 = "Index",
                            ControllerName1 = "Home",
                            ObjectRouteValues1 = new { },
                            LinkText2 = "Back",
                            ActionName2 = "MyProfile",
                            ControllerName2 = "Candidate",
                            ObjectRouteValues2 = new { },
                            Prompt = "The operation is aborted",
                            Title = "Candidate Edit Error",
                            ErrorID = 1

                        };
                        TempData["ErrorObject"] = e;
                        return RedirectToAction("ShowError", "Error", new { });
                    }
                }
            }

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(await model.ToListAsync());
        }


        /// <summary>
        /// Adds a new major to a qualification identified by parameter id
        /// </summary>
        /// <param name="id">InstnID</param>
        /// <returns>AddMajor view</returns>
        // GET: Candidate/AddInstnMajor


        [CustomAuthorize("Candidate_AddInstnMajor")]
        public async Task<ActionResult> AddInstnMajor(int id)
        {
            Instn instn = await db.Instns.FindAsync(id);
            if (instn == null)
            {
                return HttpNotFound();
            }

            ViewBag.CandidateID = instn.CandidateID;
            ViewBag.InstnID = id;
            InstnMajorsVM vm = new InstnMajorsVM
            {
                InstnID = id,
                AddQualificationLine = false,
                StartDate = instn.StartDate,
                AcademicLevel = instn.InstnType == "Tertiary" ? "BD" : "Diploma"
            };
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }


        // POST: Candidate/AddInstnMajor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddInstnMajor(InstnMajorsVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {

                //check for course
                if (vm.Course == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The course is required!";
                    return View(vm);
                }

                //check for course
                if (vm.AcademicLevel == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The academic level is required!";
                    return View(vm);
                }

                Instn instn = await db.Instns.FindAsync(vm.InstnID);

                if (instn == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! Something happened! The institution was not found! Seek help from System Administrator!";
                    return View(vm);
                }

                //check if there is a start date in the institution row. If so then all child nodes cannot have a start date earlier
                if (instn.StartDate != null && vm.StartDate != null)
                {

                    TimeSpan diff = ((DateTime)vm.StartDate).Subtract((DateTime)instn.StartDate);
                    if (diff.TotalSeconds < 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The course start date cannot be earlier than the start date at the selected institution!";
                        return View(vm);
                    }

                }

                InstnMajor model = new InstnMajor();
                model.InstnID = vm.InstnID;
                model.Course = vm.Course;
                model.Major = vm.Major;
                model.Credits = vm.Credits;
                model.FinalScore = vm.FinalScore;
                model.AcademicLevel = vm.AcademicLevel;
                model.StartDate = vm.StartDate;
                model.EndDate = vm.EndDate;

                model.CreateDate = DateTime.Now;
                model.CreatedBy = (string)Session["CurrentUser"];

                db.InstnMajors.Add(model);
                await db.SaveChangesAsync();

                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate institution major added", "Institution Major", (string)Session["CurrentUser"]);

                

                string instType = instn.Category;

                //if course is not existing then add it
                if (!ORSDataProvider.IsExistingLOV("Courses", vm.Course, instType))
                {
                    ListOfValue lv = new ListOfValue
                    {
                        LOVType = "Courses",
                        LOVCode = vm.Course,
                        LOVDescription = vm.Course,
                        LOVDetail1 = instType
                    };

                    db.ListOfValues.Add(lv);
                    await db.SaveChangesAsync();
                }

                //if major is not existing then add it
                if (vm.Major != null)
                {
                    if (!ORSDataProvider.IsExistingLOV("Major", vm.Major))
                    {
                        ListOfValue lv1 = new ListOfValue
                        {
                            LOVType = "Major",
                            LOVCode = vm.Major,
                            LOVDescription = vm.Major,
                            LOVDetail1 = instType
                        };

                        db.ListOfValues.Add(lv1);
                        await db.SaveChangesAsync();
                    }
                }



                //return RedirectToAction("InstnMajors", new { id = vm.InstnID });
                return RedirectToAction("EditCandidateInstn", new { id = vm.InstnID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors. Please correct and try again";
            }

            return View(vm);
        }

        /// <summary>
        /// Edits a major identified by parameter id 
        /// </summary>
        /// <param name="id">MajorID</param>
        /// <returns>EditInstnMajor view</returns>
        // GET: Candidate/EditInstnMajor/1


        [CustomAuthorize("Candidate_EditInstnMajor")]
        public async Task<ActionResult> EditInstnMajor(int id)
        {



            ViewBag.MajorID = id;

            InstnMajor instMajor = await db.InstnMajors.FindAsync(id);

            if (instMajor == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Instn instn = await db.Instns.FindAsync(instMajor.InstnID);
            if (instn == null)
            {
                return HttpNotFound();
            }

            ViewBag.CandidateID = instn.CandidateID;

            InstnMajorsVM vm = new InstnMajorsVM
            {
                MajorID = instMajor.MajorID,
                InstnID = instMajor.InstnID,
                Course = instMajor.Course,
                Major = instMajor.Major,
                Credits = instMajor.Credits,
                FinalScore = instMajor.FinalScore,
                AcademicLevel = instMajor.AcademicLevel,
                StartDate = instMajor.StartDate,
                EndDate = instMajor.EndDate
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }


        // POST: Candidate/EditInstnMajor/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditInstnMajor(InstnMajorsVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {

                //check for course
                if (vm.Course == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessag = "The course is required!";
                    return View(vm);
                }

                //check for course
                if (vm.AcademicLevel == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The academic level is required!";
                    return View(vm);
                }

                Instn instn = await db.Instns.FindAsync(vm.InstnID);

                //check if there is a start date in the institution row. If so then all child nodes cannot have a start date earlier
                if (instn.StartDate != null && vm.StartDate != null)
                {

                    TimeSpan diff = ((DateTime)vm.StartDate).Subtract((DateTime)instn.StartDate);
                    if (diff.TotalSeconds < 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "The course start date cannot be earlier than the start date at the selected institution!";
                        return View(vm);
                    }

                }

                InstnMajor model = await db.InstnMajors.FindAsync(vm.MajorID);
                if (model == null)
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

                model.Course = vm.Course;
                model.Major = vm.Major;
                model.Credits = vm.Credits;
                model.FinalScore= vm.FinalScore;
                model.AcademicLevel = vm.AcademicLevel;
                model.StartDate = vm.StartDate;
                model.EndDate = vm.EndDate;

                model.LastUpdateDate = DateTime.Now;
                model.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate institution major modified", "Institution Major", (string)Session["CurrentUser"]);



                string instType = instn.Category;

                //if course is not existing then add it
                if (!ORSDataProvider.IsExistingLOV("Courses", vm.Course, instType))
                {
                    ListOfValue lv = new ListOfValue
                    {
                        LOVType = "Courses",
                        LOVCode = vm.Course,
                        LOVDescription = vm.Course,
                        LOVDetail1 = instType
                    };

                    db.ListOfValues.Add(lv);
                    await db.SaveChangesAsync();
                }

                //if major is not existing then add it
                if (vm.Major != null)
                {
                    if (!ORSDataProvider.IsExistingLOV("Major", vm.Major))
                    {
                        ListOfValue lv1 = new ListOfValue
                        {
                            LOVType = "Major",
                            LOVCode = vm.Major,
                            LOVDescription = vm.Major,
                            LOVDetail1 = instType
                        };

                        db.ListOfValues.Add(lv1);
                        await db.SaveChangesAsync();
                    }
                }

                return RedirectToAction("InstnMajors", new { id = vm.InstnID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Please correct and try again";
            }

            return View(vm);
        }


        //ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvInstnMajorsPartial(int id)
        {
            var model = from m in db.InstnMajors
                        where m.InstnID == id
                        select m;
            return PartialView("_gvInstnMajorsPartial", model.ToList());
        }

        
        [HttpPost, ValidateInput(false)]
        public ActionResult gvInstnMajorsPartialUpdate(ORS.Models.InstnMajor item)
        {
            
            var model = db.InstnMajors;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.MajorID == item.MajorID);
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

            var model1 = from m in db.InstnMajors
                        where m.InstnID == item.InstnID
                        select m;
            ViewBag.InstnID = item.InstnID;
            return PartialView("_gvInstnMajorsPartial", model1.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvInstnMajorsPartialDelete(System.Int32 MajorID)
        {
            var model = db.InstnMajors;
            var instnID = 0;
            if (MajorID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.MajorID == MajorID);
                    if (item != null)
                    {
                        instnID = item.InstnID;
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.InstnMajors
                         where m.InstnID == instnID
                         select m;
            ViewBag.InstnID = instnID;

            return PartialView("_gvInstnMajorsPartial", model1.ToList());
        }


        #endregion Majors

        #region Referees
        //ORS.Models.BORDBEntities db5 = new ORS.Models.BORDBEntities();

        [CustomAuthorize("Candidate_AddCandidateReferee")]
        public ActionResult AddCandidateReferee(int id)
        {
            ViewBag.CandidateID = id;
            RefereeVM vm = new RefereeVM()
            {
                CandidateID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/AddCandidateReferee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCandidateReferee(RefereeVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.RefereePhone == null)
                {
                    ViewBag.ProcessResult = true;
                    ViewBag.ErrorMessage = "The phone contact is required!";
                    return View(vm);
                }

                Referee model = new Referee();
                model.CandidateID = vm.CandidateID;
                model.Designation = vm.Designation;
                model.Referee1 = vm.Referee1;
                model.RefereeEmail = vm.RefereeEmail;
                model.RefereePhone = vm.RefereePhone;
                model.CreateDate = DateTime.Now;
                model.CreatedBy = (string)Session["CurrentUser"];

                db.Referees.Add(model);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException e)
                {
                    db.Referees.Remove(model);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                    return View(vm);
                }

                
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate referee added", "Referee", (string)Session["CurrentUser"]);
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "Referee successfully added. You can add another referee or go back to profile page";
                vm.Referee1 = null;
                vm.Designation = null;
                vm.RefereeEmail = null;
                vm.RefereePhone = null;
                
                return View(vm);
                //return RedirectToAction("Edit", new { id = vm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvRefereePartial(int? id)
        {

            if (id == null)
            {
                id = (int)Session["CandidateID"];
            }
            var model = from m in db.Referees
                        where m.CandidateID == id
                        select m;
            return PartialView("_gvRefereePartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvRefereePartialUpdate(ORS.Models.Referee item)
        {
            var model = db.Referees;
            int id = (int)Session["CandidateID"];
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.ReferenceID == item.ReferenceID);
                    if (modelItem != null)
                    {
                        id = modelItem.CandidateID;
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

            var model1 = from m in db.Referees
                        where m.CandidateID == id
                        select m;
            return PartialView("_gvRefereePartial", model1.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvRefereePartialDelete(System.Int32 ReferenceID)
        {
            var model = db.Referees;
            var candidateID = 0;

            if (ReferenceID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.ReferenceID == ReferenceID);
                    if (item != null)
                    {
                        candidateID = item.CandidateID;
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Referees
                         where m.CandidateID == candidateID
                         select m;
            return PartialView("_gvRefereePartial", model1.ToList());
        }



        ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public async Task<ActionResult> GridViewRefereePartial()
        {
            var model = db1.Referees;
            return PartialView("~/Views/Candidate/_GridViewRefereePartial.cshtml", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public async Task<ActionResult> GridViewRefereePartialAddNew(ORS.Models.Referee item)
        {
            var model = db1.Referees;
            if (ModelState.IsValid)
            {
                try
                {
                    model.Add(item);
                    db1.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("~/Views/Candidate/_GridViewRefereePartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public async Task<ActionResult> GridViewRefereePartialUpdate(ORS.Models.Referee item)
        {
            var model = db1.Referees;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefaultAsync(it => it.ReferenceID == item.ReferenceID);
                    if (modelItem != null)
                    {
                        this.UpdateModel(modelItem);
                        db1.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("~/Views/Candidate/_GridViewRefereePartial.cshtml", await model .ToListAsync());
        }
        [HttpPost, ValidateInput(false)]
        public async Task<ActionResult> GridViewRefereePartialDelete(System.Int32 ReferenceID)
        {
            var model = db1.Referees;
            if (ReferenceID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.ReferenceID == ReferenceID);
                    if (item != null)
                        model.Remove(item);
                    db1.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/Candidate/_GridViewRefereePartial.cshtml", await model.ToListAsync());
        }

        #endregion Referees

        #region Employment
        //ORS.Models.BORDBEntities db4 = new ORS.Models.BORDBEntities();


        // GET: Candidate/AddCandidateEmplmt
        [CustomAuthorize("Candidate_AddCandidateEmplmt")]
        public ActionResult AddCandidateEmplmt(int id)
        {
            ViewBag.CandidateID = id;
            EmplmtVM vm = new EmplmtVM()
            {
                CandidateID = id
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        // POST: Candidate/AddCandidateEmplmt
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCandidateEmplmt(EmplmtVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";


            if (ModelState.IsValid)
            {
                Emplmt empt = new Emplmt();
                empt.CandidateID = vm.CandidateID;
                empt.Employer = vm.Employer;
                empt.EmployerAddress = vm.EmployerAddress;
                empt.EmployerEmail = vm.EmployerEmail;
                empt.EmployerPhone = vm.EmployerPhone;
                empt.EmployerWebsite = vm.EmployerWebsite;
                empt.EmployerType = vm.EmployerType;

                empt.CreateDate = DateTime.Now;
                empt.CreatedBy = (string)Session["CurrentUser"];

                db.Emplmts.Add(empt);
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate employment added", "Employment", (string)Session["CurrentUser"]);

                await db.SaveChangesAsync();

                return RedirectToAction("AddEmplmtDetail", new { id = empt.EmplmtID });
                //return RedirectToAction("Edit", new { id = vm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        // GET: Candidate/EditCandidateEmplmt/1
        //Arg: EmplmtID

        [CustomAuthorize("Candidate_EditCandidateEmplmt")]
        public async Task<ActionResult> EditCandidateEmplmt(int id)
        {
            Emplmt emp = await db.Emplmts.FindAsync(id);

            if (emp == null)
                return HttpNotFound();

            ViewBag.CandidateID = id;
            EmplmtVM vm = new EmplmtVM()
            {
                EmplmtID = emp.EmplmtID,
                CandidateID = emp.CandidateID,
                EmployerAddress = emp.EmployerAddress,
                EmployerEmail = emp.EmployerEmail,
                EmployerPhone = emp.EmployerPhone,
                EmployerType = emp.EmployerType,
                Employer = emp.Employer,
                EmployerWebsite = emp.EmployerWebsite
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/EditCandidateEmplmt/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCandidateEmplmt(EmplmtVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                Emplmt empt = await db.Emplmts.FindAsync(vm.EmplmtID);
                empt.Employer = vm.Employer;
                empt.EmployerAddress = vm.EmployerAddress;
                empt.EmployerEmail = vm.EmployerEmail;
                empt.EmployerPhone = vm.EmployerPhone;
                empt.EmployerWebsite = vm.EmployerWebsite;
                empt.EmployerType = vm.EmployerType;

                empt.LastUpdateDate = DateTime.Now;
                empt.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(empt).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate employment modified", "Employment", (string)Session["CurrentUser"]);

                return RedirectToAction("Edit", new { id = vm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }


        [ValidateInput(false)]
        public ActionResult gvEmplmtPartial(int id)
        {
            //var model = db.Emplmts;
            var model = from m in db.Emplmts
                        where m.CandidateID == id
                        select m;
            return PartialView("_gvEmplmtPartial", model.ToList());
        }

        
        [HttpPost, ValidateInput(false)]
        public ActionResult gvEmplmtPartialUpdate(ORS.Models.Emplmt item)
        {
            var model = db.Emplmts;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefaultAsync(it => it.EmplmtID == item.EmplmtID);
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

            var model1 = from m in db.Emplmts
                        where m.CandidateID == item.CandidateID
                        select m;
            return PartialView("_gvEmplmtPartial", model1.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvEmplmtPartialDelete(System.Int32 EmplmtID)
        {
            var model = db.Emplmts;
            var candidateID = 0;
            if (EmplmtID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.EmplmtID == EmplmtID);
                    if (item != null)
                    {
                        candidateID = item.CandidateID;
                        model.Remove(item);
                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Emplmts
                        where m.CandidateID == candidateID
                        select m;
            return PartialView("_gvEmplmtPartial", model1.ToList());
        }

        #endregion Employment

        #region Employment Detail
        [CustomAuthorize("Candidate_EmplmtDetail")]
        public async Task<ActionResult> EmplmtDetail(int id)
        {
            /*
            var model = from m in db.EmplmtDetails
                        where m.EmplmtID == id
                        select m;
            */
            ViewBag.EmplmtID = id;  //Employment ID
            ViewBag.CandidateID = (await (db.Emplmts.FirstOrDefaultAsync(it => it.EmplmtID == id))).CandidateID; //Get candidate ID from Employment record

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View();
        }

        //ORS.Models.BORDBEntities db6 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvEmplmtDetailPartial(int id)
        {
            var model = from m in db.EmplmtDetails
                        where m.EmplmtID == id
                        select m;
            return PartialView("_gvEmplmtDetailPartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvEmplmtDetailPartialAddNew(ORS.Models.EmplmtDetail item)
        {
            var model = db.EmplmtDetails;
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
            return PartialView("_gvEmplmtDetailPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvEmplmtDetailPartialUpdate(ORS.Models.EmplmtDetail item)
        {
            var model = db.EmplmtDetails;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.DetailID == item.DetailID);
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
            return PartialView("_gvEmplmtDetailPartial", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvEmplmtDetailPartialDelete(System.Int32 DetailID)
        {
            var model = db.EmplmtDetails;
            var empID = 0;

            if (DetailID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.DetailID == DetailID);
                    if (item != null)
                    {
                        empID = item.EmplmtID;
                        model.Remove(item);
                    }
                        
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.EmplmtDetails
                         where m.EmplmtID == empID
                         select m;
            return PartialView("_gvEmplmtDetailPartial", model1.ToList());
        }

        // GET: Candidate/AddEmplmtDetail
        [CustomAuthorize("Candidate_AddEmplmtDetail")]
        public async Task<ActionResult> AddEmplmtDetail(int id)
        {
            Emplmt emp = await db.Emplmts.FindAsync(id);
            if (emp == null)
            {
                return HttpNotFound();
            }

            ViewBag.CandidateID = emp.CandidateID;
            ViewBag.EmplmtID = id;
            EmplmtDetailVM evm = new EmplmtDetailVM
            {
                EmplmtID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(evm);
        }


        // POST: Candidate/AddEmplmtDetail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddEmplmtDetail(EmplmtDetailVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            Emplmt emp = await db.Emplmts.FindAsync(vm.EmplmtID);
            if (emp == null)
            {
                return HttpNotFound();
            }
            ViewBag.CandidateID = emp.CandidateID;

            if (ModelState.IsValid)
            {
                EmplmtDetail model = new EmplmtDetail();
                model.EmplmtEndDate = vm.EmplmtEndDate;
                model.EmplmtID = vm.EmplmtID;
                model.EmplmtStartDate = vm.EmplmtStartDate;
                model.Job = vm.Job;
                model.Position = vm.Position;
                model.Responsibilities = vm.Responsibilities;
                

                model.CreateDate = DateTime.Now;
                model.CreatedBy = (string)Session["CurrentUser"];

                db.EmplmtDetails.Add(model);
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.INSERT, "Candidate employment added", "Employment Detail", (string)Session["CurrentUser"]);

                return RedirectToAction("EmplmtDetail", new { id = vm.EmplmtID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        /// <summary>
        /// Edits an employment detail 
        /// </summary>
        /// <param name="id">DetailID</param>
        /// <returns>EditEmplmtDetail view</returns>
        // GET: Candidate/EditEmplmtDetail

        [CustomAuthorize("Candidate_EditEmplmtDetail")]
        public async Task<ActionResult> EditEmplmtDetail(int id)
        {
            ViewBag.DetailID = id;

            EmplmtDetail empd = await db.EmplmtDetails.FindAsync(id);

            if (empd == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            EmplmtDetailVM evm = new EmplmtDetailVM
            {
                DetailID = empd.DetailID,
                EmplmtID = empd.EmplmtID,
                EmplmtEndDate = empd.EmplmtEndDate,
                EmplmtStartDate = empd.EmplmtStartDate,
                Job = empd.Job,
                Responsibilities = empd.Responsibilities,
                Position = empd.Position
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(evm);
        }


        /// <summary>
        /// Post edits of employment detail
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>

        // POST: Candidate/EditEmplmtDetail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditEmplmtDetail(EmplmtDetailVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                EmplmtDetail model = await db.EmplmtDetails.FindAsync(vm.DetailID);

                if (model == null)
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

                model.EmplmtEndDate = vm.EmplmtEndDate;
                model.EmplmtStartDate = vm.EmplmtStartDate;
                model.Job = vm.Job;
                model.Position = vm.Position;
                model.Responsibilities = vm.Responsibilities;

                model.LastUpdateDate = DateTime.Now;
                model.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                //log the event
                SecurityDataProvider.CreateDetailedAuditLog((int)AuditEventType.UPDATE, "Candidate employment detail modified", "Employment Detail", (string)Session["CurrentUser"]);

                return RedirectToAction("EmplmtDetail", new { id = vm.EmplmtID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        #endregion Employment Detail

        #region Publications
        // GET: Candidate/AddCandidatePublication
        [CustomAuthorize("Candidate_AddCandidatePublication")]
        public ActionResult AddCandidatePublication(int id)
        {
            ViewBag.CandidateID = id;
            PublicationVM vm = new PublicationVM()
            {
                CandidateID = id
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/AddCandidatePublication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCandidatePublication(PublicationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                Publication pub = new Publication();
                pub.CandidateID = vm.CandidateID;
                pub.Paper = vm.Paper;
                pub.PublicationPlace = vm.PublicationPlace;
                pub.PublicationDate = vm.PublicationDate;


                pub.CreateDate = DateTime.Now;
                pub.CreatedBy = (string)Session["CurrentUser"];

                db.Publications.Add(pub);
                await db.SaveChangesAsync();
                return RedirectToAction("Edit", new { id = vm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Please correct and try again";
            }

            return View(vm);
        }

        [CustomAuthorize("Candidate_EditCandidatePublication")]
        public async Task<ActionResult> EditCandidatePublication(int id)
        {
            ViewBag.CandidateID = id;
            Publication pub = await db.Publications.FindAsync(id);

            if (pub == null) return HttpNotFound();

            PublicationVM vm = new PublicationVM()
            {
                CandidateID = id,
                PublicationID = pub.PublicationID,
                Paper = pub.Paper,
                PublicationDate = pub.PublicationDate,
                PublicationPlace = pub.PublicationPlace
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/AddCandidatePublication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCandidatePublication(PublicationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            ViewBag.PublicationID = vm.PublicationID;

            if (ModelState.IsValid)
            {

                Publication pub = await db.Publications.FindAsync(vm.PublicationID);

                if (pub == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                pub.PublicationDate = vm.PublicationDate;
                pub.Paper = vm.Paper;
                pub.PublicationPlace = vm.PublicationPlace;
                pub.LastUpdateDate = DateTime.Now;
                pub.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(pub).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Edit", new { id = pub.CandidateID });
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
        public ActionResult gvPublicationPartial(int id)
        {

            //var model = db.Publications;
            var model = from m in db.Publications
                        where m.CandidateID == id  
                        select m;
            return PartialView("_gvPublicationPartial", model.ToList());
        }

        
        [HttpPost, ValidateInput(false)]
        public ActionResult gvPublicationPartialUpdate(ORS.Models.Publication item)
        {
            var model = db.Publications;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.PublicationID == item.PublicationID);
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

            var model1 = from m in db.Publications
                        where m.CandidateID == item.CandidateID
                        select m;
            return PartialView("_gvPublicationPartial", model1.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvPublicationPartialDelete(System.Int32 PublicationID)
        {
            var model = db.Publications;
            var candidateID = 0;
            if (PublicationID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.PublicationID == PublicationID);
                    if (item != null)
                    {
                        candidateID = (int)item.CandidateID;
                        model.Remove(item);

                    }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            var model1 = from m in db.Publications
                         where m.CandidateID == candidateID
                         select m;

            return PartialView("_gvPublicationPartial", model1.ToList());
        }

        #endregion Publications

        #region Additional Information
        // GET: Candidate/EditCandidateAddInfo/1
        [CustomAuthorize("Candidate_EditCandidateAddInfo")]
        public async Task<ActionResult> EditCandidateAddInfo(int id)
        {
            ViewBag.CandidateID = id;
            Candidate cand = await db.Candidates.FindAsync(id);
            AddInfoVM vm = new AddInfoVM()
            {
                CandidateID = id,
                AddInfo = cand.AddInfo
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/EditCandidateAddInfo/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCandidateAddInfo(AddInfoVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                Candidate cand = await db.Candidates.FindAsync(vm.CandidateID);
                cand.AddInfo = vm.AddInfo;
                cand.LastUpdateDate = DateTime.Now;
                cand.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(cand).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Edit", new { id = vm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Please correct and try again";
            }

            return View(vm);
        }

        #endregion Additional Information

        #region Competences

        // GETT: Candidate/AddCandidateCompetence
        [CustomAuthorize("Candidate_AddCandidateCompetence")]
        public ActionResult AddCandidateCompetence(int id)
        {
            ViewBag.CandidateID = id;
            CompetenceVM vm = new CompetenceVM()
            {
                CandidateID = id
            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/AddCandidateCompetence
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCandidateCompetence(CompetenceVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                Competence pub = new Competence();
                pub.CandidateID = vm.CandidateID;
                pub.Competence1 = vm.Competence1;
                pub.Proficiency = vm.Proficiency;


                pub.CreateDate = DateTime.Now;
                pub.CreatedBy = (string)Session["CurrentUser"];

                db.Competences.Add(pub);
                await db.SaveChangesAsync();

                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "Saved successfully!";
                //return RedirectToAction("Edit", new { id = vm.CandidateID });
                CompetenceVM vmNew = new CompetenceVM
                {
                    CandidateID = vm.CandidateID
                };
                return View(vmNew);
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors! Please correct and try again";
            }

            return View(vm);
        }

        // GETT: Candidate/EditCandidateCompetence/1
        [CustomAuthorize("Candidate_EditCandidateCompetence")]
        public async Task<ActionResult> EditCandidateCompetence(int id)
        {

            Competence comp = await db.Competences.FindAsync(id);
            if (comp == null)
                return HttpNotFound();


            ViewBag.CandidateID = comp.CandidateID;


            CompetenceVM vm = new CompetenceVM()
            {
                CompetenceID = comp.CompetenceID,
                CandidateID = comp.CandidateID,
                Competence1 = comp.Competence1,
                Proficiency = comp.Proficiency
                
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: Candidate/EditCandidateCompetence/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCandidateCompetence(CompetenceVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {

                Competence pub = await db.Competences.FindAsync(vm.CompetenceID);
                
                pub.Competence1 = vm.Competence1;
                pub.Proficiency = vm.Proficiency;


                pub.LastUpdateDate = DateTime.Now;
                pub.LastUpdatedBy = (string)Session["CurrentUser"];


                db.Entry(pub).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Edit", new { id = vm.CandidateID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors. Please correct and try again";
            }

            return View(vm);
        }


        // ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvCompetencePartial(int? id)
        {
            var model = from m in db.Competences
                        select m;

            if (id == null)
            {
                if (Session["CandidateID"] != null)
                {
                    id = (int)Session["CandidateID"];
                    //var model = db.Competences;
                    model = from m in model
                                where m.CandidateID == id
                                select m;
                }
                else
                {
                    Session["CandidateID"] = 0;
                    //var model = db.Competences;
                    model = from m in db.Competences
                                where m.CandidateID == 0
                                select m;
                }
            }
            else
            {
                //var model = db.Competences;
                model = from m in db.Competences
                            where m.CandidateID == id
                            select m;
            }

            //Session["CandidateID"] = id;
            return PartialView("_gvCompetencePartial", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvCompetencePartialUpdate(ORS.Models.Competence item)
        {
            var model = db.Competences;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.CompetenceID == item.CompetenceID);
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

            var model1 = from m in db.Competences
                        where m.CandidateID == item.CandidateID
                        select m;
            return PartialView("_gvCompetencePartial", model1.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvCompetencePartialDelete(System.Int32 CompetenceID)
        {
            var model = db.Competences;
            var candidateID = 0;
            if (CompetenceID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.CompetenceID == CompetenceID);
                    if (item != null)
                    {
                        candidateID = item.CandidateID;
                         model.Remove(item);
                   }
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }

            var model1 = from m in db.Emplmts
                        where m.CandidateID == candidateID
                        select m;
            return PartialView("_gvCompetencePartial", model1.ToList());
        }

        #endregion Competences

        #region Validate Candidate Profile
        [CustomAuthorize("Candidate_ValidateMyProfile")]
        public ActionResult ValidateMyProfile(int id)
        {
            List<string> validationMessages = new List<string>();
            ViewBag.ProcessResult = ValidateCandidate(id, out validationMessages);
            ViewBag.ErrorMessage = validationMessages;
            ValidateCandidateVM vm = new ValidateCandidateVM
            {
                CandidateID = id,
                ValidationResult = (bool)ViewBag.ProcessResult,
                ValidationWarnings = validationMessages
            };

            
            
            return View(vm);
        }





        #endregion Validate Candidate Profile


        #region Equivalents
        [CustomAuthorize("Candidate_Courses")]
        public ActionResult Courses()
        {
            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvCoursePartial(string id)
        {

            var model = from m in db.ListOfValues
                        where m.LOVType == "Courses" && m.LOVDetail2 != 0
                        select m;

            return PartialView("~/Views/Candidate/_gvCoursePartial.cshtml", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvCoursePartialDelete(System.Int32 Id)
        {
            var model = db.ListOfValues;
            

            if (Id >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.Id == Id);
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

            var model1 = from m in db.ListOfValues
                         where m.LOVType == "Courses" && m.LOVDetail2 != 0
                         select m;
            return PartialView("_gvCoursePartial", model1.ToList());
        }

        [CustomAuthorize("Candidate_CreateCourse")]
        public ActionResult CreateCourse()
        {
            ListOfValueVM vm = new ListOfValueVM
            {
                LOVType = "Courses",
                LOVDetail2 = 1,
                SystemDefined = false
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult> CreateCourse (ListOfValueVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.LOVCode == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The course is required!";
                    return View(vm);
                }

                if (vm.LOVDescription == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The description is required!";
                    return View(vm);
                }
                if (vm.LOVDetail1 == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The academic level is required!";
                    return View(vm);
                }

                ListOfValue lov = new ListOfValue
                {
                    LOVType = vm.LOVType,
                    LOVCode = vm.LOVCode,
                    LOVDescription = vm.LOVDescription,
                    LOVDetail1 = vm.LOVDetail1,
                    LOVDetail2 = vm.LOVDetail2,
                    SystemDefined = vm.SystemDefined,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                db.ListOfValues.Add(lov);

                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There was an error saving the course! " + e.Message;
                    return View(vm);
                }
                return RedirectToAction("Courses");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Candidate_EditCourse")]
        public async Task<ActionResult> EditCourse(int id)
        {
            ListOfValue lov = await db.ListOfValues.FindAsync(id);
            if (lov == null)
            {
                return HttpNotFound();
            }

            ListOfValueVM vm = new ListOfValueVM
            {
                LOVCode = lov.LOVCode,
                LOVDescription = lov.LOVDescription,
                LOVDetail1 = lov.LOVDetail1

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult> EditCourse(ListOfValueVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.LOVCode == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The course is required!";
                    return View(vm);
                }

                if (vm.LOVDescription == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The description is required!";
                    return View(vm);
                }
                if (vm.LOVDetail1 == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The academic level is required!";
                    return View(vm);
                }


                ListOfValue lov = await db.ListOfValues.FindAsync(vm.Id);
                if (lov == null)
                {
                    return HttpNotFound();
                }

                lov.LOVCode = vm.LOVCode;
                lov.LOVDescription = vm.LOVDescription;
                lov.LOVDetail1 = vm.LOVDetail1;
                lov.LastUpdateDate = DateTime.Now;
                lov.LastUpdatedBy = (string)Session["CurrentUser"];

                db.Entry(lov).State = EntityState.Modified;

                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "There was an error saving the course! Error " + e.Message ;
                    return View(vm);
                }
                return RedirectToAction("Courses");

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }

            return View(vm);
        }

        /// <summary>
        /// Listing of course equivalents
        /// </summary>
        /// <param name="id">Major ID</param>
        /// <returns></returns>
        [CustomAuthorize("Candidate_Equivalents")]
        public async Task<ActionResult> Equivalents(int id)
        {
            InstnMajor major = await db.InstnMajors.FindAsync(id);
            if (major == null)
            {
                //return HttpNotFound();

                //return an error
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "Oops! The specified item could not be found!",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    ShowButton1 = true,
                    ShowButton2 = false,
                    Prompt = "",
                    Title = "Data Error",
                    ErrorID = 1,
                    HtmlAttributes = new { @class = "navbtn" }

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error");
            }

            if (major.Course == null)
            {
                return HttpNotFound();
            }
            ViewBag.MajorID = major.MajorID;
            ViewBag.Course = major.Course;
            ViewBag.InstnID = major.InstnID;
            return View();
        }

        [CustomAuthorize("Candidate_QualfnEquivalent")]
        public ActionResult QualfnEquivalent(int id)
        {
            
            int majorID = ORSDataProvider.GetQualfnMajor(id);
            if (majorID > 0)
            {
                return RedirectToAction("ProposeCourseEquivalent", new { id = majorID });
            }


            ViewBag.ProcessResult = false;
            ViewBag.ProcessMessage = "You cannot create an equivalent for this qualification because there is no correspondind defined course under the institution. Please use the Edit link for institutions to create the course first";
            ViewBag.CandidateID = (int)Session["CandidateID"];
            return View();
        }
        /// <summary>
        /// Creates a proposal of a course equivalent
        /// </summary>
        /// <param name="id">Major ID</param>
        /// <returns></returns>
        [CustomAuthorize("Candidate_ProposeCourseEquivalent")]
        public async Task<ActionResult> ProposeCourseEquivalent(int id)
        {
            var model = await (from m in db.InstnMajors
                         from n in db.Instns
                         where m.MajorID == id && m.InstnID == n.InstnID
                         select new
                         {
                             m.AcademicLevel,
                             n.CandidateID,
                             m.Course
                         }).ToListAsync();

            if (model.Count() == 0)
            {
                return HttpNotFound();
            }

            string userID = (string)Session["CurrentUser"];
            int candidateID = model[0].CandidateID;

            EquivalentVM vm = new EquivalentVM(userID, candidateID);
            vm.ItemDescription = model[0].Course;
            vm.AcademicLevel = model[0].AcademicLevel;
            vm.MajorID = id;

            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ProposeCourseEquivalent(EquivalentVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.ItemDescription == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The course is required!";
                    return View(vm);
                }

                if (vm.ItemEquivalent == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please specify the course equivalent!";
                    return View(vm);
                }

                if (ORSDataProvider.CourseEquivalentExists(vm.ItemDescription, vm.ItemEquivalent))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The specified equivalent has already been proposed. Use the filter to search for it!";
                    return View(vm);
                }
                string status = "";
                if (vm.SubmitEquivalent == 0)
                {
                    status = "Incomplete";
                }

                if (vm.SubmitEquivalent == 1)
                {
                    status = "Submitted";
                }

                Equivalent equivalent = new Equivalent
                {
                    ItemType = vm.ItemType,
                    Item = vm.ItemDescription,
                    ItemEquivalent = vm.ItemEquivalent,
                    ProposedBy = vm.ProposedBy,
                    CandidateID = vm.CandidateID,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = status,
                    Approved = false,
                    Justification = vm.Justification,
                    AcademicLevel = vm.AcademicLevel,
                    MajorID = vm.MajorID
                };

                try
                {
                    db.Equivalents.Add(equivalent);
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    return View(vm);
                }

                return RedirectToAction("Equivalents", new { id = vm.MajorID});
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors!";
            }
            return View(vm);
        }

        /// <summary>
        /// Allows the recruiter to create a course equivalent
        /// </summary>
        /// <returns></returns>
        [CustomAuthorize("Candidate_CreateCourseEquivalent")]
        public ActionResult CreateCourseEquivalent()
        {
            EquivalentVM vm = new EquivalentVM();
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCourseEquivalent(EquivalentVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                
                if (vm.SubmitEquivalent == 0)  //for refreshing the form
                {
                    return View(vm);
                }

                if (vm.AcademicLevel == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The academic level is required!";
                    return View(vm);
                }
                if (vm.ItemDescription == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The course is required!";
                    return View(vm);
                }

                if (vm.ItemEquivalent == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please specify the course equivalent!";
                    return View(vm);
                }

                if (ORSDataProvider.CourseEquivalentExists(vm.ItemDescription, vm.ItemEquivalent))
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The specified equivalent has already been proposed. Use the filter to search for it!";
                    return View(vm);
                }
                

                Equivalent equivalent = new Equivalent
                {
                    ItemType = vm.ItemType,
                    Item = vm.ItemDescription,
                    ItemEquivalent = vm.ItemEquivalent,
                    ProposedBy = (string)Session["CurrentUser"],
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Approved",
                    Approved = true,
                    Justification = vm.Justification,
                    AcademicLevel = vm.AcademicLevel
                };

                try
                {
                    db.Equivalents.Add(equivalent);
                    await db.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException e)
                {
                    db.Equivalents.Remove(equivalent);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The changes could not be saved! Error: " + Utils.GetValidatorErrors(e);
                    return View(vm);
                }

                return RedirectToAction("EquivalentList");
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors";
            }

            return View(vm);
        }

        [CustomAuthorize("Candidate_EditCourseEquivalent")]
        public async Task<ActionResult> EditCourseEquivalent(int id)
        {
            Equivalent equivalent = await db.Equivalents.FirstOrDefaultAsync(it => it.Id == id);

            if (equivalent == null)
            {
                return HttpNotFound();
            }


            string candidate = (string)Session["CurrentUser"];
            int candidateID = ORSDataProvider.GetCandidateID(candidate);

            EquivalentVM vm = new EquivalentVM
            {
                EID = equivalent.Id,
                ItemType = equivalent.ItemType,
                ItemDescription = equivalent.Item,
                ItemEquivalent = equivalent.ItemEquivalent,
                CandidateID = candidateID,
                AcademicLevel = equivalent.AcademicLevel,
                MajorID = (int)equivalent.MajorID,
                Justification = equivalent.Justification
            };


            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCourseEquivalent(EquivalentVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.ItemDescription == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The course is required!";
                    return View(vm);
                }

                if (vm.ItemEquivalent == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Please specify the course equivalent!";
                    return View(vm);
                }


                Equivalent equivalent = await db.Equivalents.FirstOrDefaultAsync(it => it.Id == vm.EID);

                if (equivalent == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! The item you want to modify has been deleted by another user!";
                    return View(vm);
                }

                string status = "";
                if (vm.SubmitEquivalent == 0)
                {
                    status = "Incomplete";
                }

                if (vm.SubmitEquivalent == 1)
                {
                    status = "Submitted";
                }

                equivalent.AcademicLevel = vm.AcademicLevel;
                equivalent.ItemEquivalent = vm.ItemEquivalent;
                equivalent.Justification = vm.Justification;
                equivalent.LastUpdateDate = DateTime.Now;
                equivalent.LastUpdatedBy = (string)Session["CurrentUser"];
                equivalent.Status = status;


                try
                {
                    db.Entry(equivalent).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    return View(vm);
                }

                return RedirectToAction("Equivalents", new { id = vm.MajorID });
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors!";
            }
            return View(vm);
        }

        [ValidateInput(false)]
        public ActionResult gvEquivalentPartial(string id)
        {

            var model = from m in db.Equivalents
                        where m.ItemType == "Course" && m.Item == id 
                        select m;

            return PartialView("~/Views/Candidate/_gvEquivalentPartial.cshtml", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvEquivalentPartialDelete(System.Int32 ID)
        {
            var model = db.Equivalents;
            if (ID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.Id == ID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/Candidate/_gvEquivalentPartial.cshtml", model.ToList());
        }


        /// <summary>
        /// Approves a proposed equivalent
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CustomAuthorize("Candidate_ApproveEquivalent")]
        public async Task<ActionResult> ApproveEquivalent(int id)
        {
            Equivalent equivalent = await db.Equivalents.FirstOrDefaultAsync(it => it.Id == id && it.Status != "Incomplete");
            if (equivalent == null)
            {
                return HttpNotFound();
            }

            EquivalentVM vm = new EquivalentVM
            {
                EID = id,
                ItemType = equivalent.ItemType,
                ItemDescription = equivalent.Item,
                ItemEquivalent = equivalent.ItemEquivalent,
                Approved = equivalent.Approved,
                ApprovedBy = equivalent.ApprovedBy,
                Status = equivalent.Status,

                Justification = equivalent.Justification
            };

            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ApproveEquivalent(EquivalentVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.Status == "Incomplete")
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "You cannot approve an equivalent course that is incomplete!";
                    return View(vm);
                }

                Equivalent equivalent = await db.Equivalents.FirstOrDefaultAsync(it => it.Id == vm.EID);
                if (equivalent == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! The equivalent has been deleted by someone!";
                    return View(vm);
                }

                

                equivalent.Approved = vm.Approved;
                if (vm.Approved)
                {
                    equivalent.Status = "Approved";
                }
                else
                {
                    equivalent.Status = "Rejected";
                }

                
                equivalent.ItemEquivalent = vm.ItemEquivalent;
                equivalent.Justification = vm.Justification;
                equivalent.ApprovedBy = (string)Session["CurrentUser"];
                equivalent.LastUpdateDate = DateTime.Now;
                equivalent.LastUpdatedBy = (string)Session["CurrentUser"];


                try
                {
                    db.Entry(equivalent).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    return View(vm);
                }

                if (equivalent.Status == "Approved")
                {
                    //create the reverse equivalent
                    Equivalent eq = new Equivalent
                    {
                        AcademicLevel = equivalent.AcademicLevel,
                        Approved = equivalent.Approved,
                        Status = equivalent.Status,
                        Item = equivalent.ItemEquivalent,
                        ItemEquivalent = equivalent.Item,
                        ItemType = equivalent.ItemType,
                        ApprovedBy = equivalent.ApprovedBy,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        ProposedBy = equivalent.ProposedBy
                    };
                    db.Equivalents.Add(eq);
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (System.Data.Entity.Validation.DbEntityValidationException e)
                    {
                        db.Equivalents.Remove(eq);
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = e.Message;
                        return View(vm);
                    }

                }

                //send notification
                if (equivalent.ProposedBy != (string)Session["CurrentUser"])
                {
                    Notification notfn = new Notification
                    {
                        Username = equivalent.ProposedBy,
                        MessageType = "Notice",
                        Subject = "Approval of proposed course equivalent",
                        Message = "Your proposed course equivalent for " + equivalent.Item + " has been " + equivalent.Status,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"],
                        ReadStatus = false,
                        Status = "Active",
                        NotificationDate = DateTime.Now,
                        UserID = (int)Session["CurrentUserID"]
                        
                    };
                    db.Notifications.Add(notfn);
                    await db.SaveChangesAsync();
                }

                return RedirectToAction("EquivalentList");

            }
            return View(vm);
        }
        [CustomAuthorize("Candidate_EquivalentList")]
        public async Task<ActionResult> EquivalentList()
        {
            return View();
        }

        [ValidateInput(false)]
        public ActionResult gvEquivalentListPartial()
        {

            var model = from m in db.Equivalents
                        where m.ItemType == "Course" && m.Status != "Incomplete"
                        orderby m.Status, m.ItemEquivalent
                        select m;

            return PartialView("~/Views/Candidate/_gvEquivalentListPartial.cshtml", model.ToList());
        }


        #endregion Equivalents

        #region Agreements
        [CustomAuthorize("Candidate_AgreeTAC")]
        public ActionResult AgreeTAC()
        {
            AgreeTACVM vm = new AgreeTACVM
            {
                Email = (string)Session["CurrentUser"],
                Username = (string)Session["CurrentUser"],
                Category = "TAC",
                Agree = false
                
            };
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AgreeTAC(AgreeTACVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            if (ModelState.IsValid)
            {
                if (!vm.Agree)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "You cannot continue without agreeing to the Terms and Conditions";
                    return View(vm);
                }

                Agreement agreement = new Agreement
                {
                    Category = vm.Category,
                    Email = vm.Email,
                    Agree = vm.Agree,
                    AgreementDate = DateTime.Now,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };


                try
                {
                    db.Agreements.Add(agreement);
                    await db.SaveChangesAsync();

                    if (ORSDataProvider.MyProfileExists(vm.Email))
                    {
                        
                        int candidateID = ORSDataProvider.MyProfileID(vm.Email);
                        return RedirectToAction("EditMyProfile", new { id = candidateID });
                    }
                    return RedirectToAction("CreateMyProfile");
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    
                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors!";
            }

            return View(vm);
        }
        
        public async Task<ActionResult> reTACPartial()
        {
             return PartialView("~/Views/Candidate/_reTACPartial.cshtml");
        }
        

        [ValidateInput(false)]
        public async Task<ActionResult> HtmlEditorPartial()
        {
            return PartialView("~/Views/Candidate/_reTACPartial.cshtml");
        }

        #endregion Agreements

        #region Uploads

        [CustomAuthorize("Candidate_AttachTranscript")]
        public async Task<ActionResult> AttachTranscript(int id)
        {
            //3073
            Qualfn qlfn = await db.Qualfns.FindAsync(id);
            if (qlfn == null)
                return HttpNotFound();

            //if (qlfn.TranscriptCopy != null)
            //{
            //    return RedirectToAction("Transcript", "Candidate", new { id = qlfn.QualfnID });               
            //}

            Session["QID"] = id;
            Session["AttachCertificate"] = false;

            ViewBag.CandidateID = qlfn.CandidateID;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            return View();
        }

        [CustomAuthorize("Candidate_AttachCertificate")]
        public async Task<ActionResult> AttachCertificate(int id)
        {
            //3073
            Qualfn qlfn = await db.Qualfns.FindAsync(id);
            if (qlfn == null)
                return HttpNotFound();

            //if (qlfn.QualfnCopy != null)
            //{
            //    return RedirectToAction("Certificate", "Candidate", new { id = qlfn.QualfnID });
            //}

            Session["QID"] = id;
            Session["AttachCertificate"] = true;

            ViewBag.CandidateID = qlfn.CandidateID;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            return View();
        }

        public ActionResult UploadControlUpload()
        {
            string[] errors;
            UploadControlExtension.GetUploadedFiles("UploadControl",
                UploadControlHelper.UploadValidationSettings,
                out errors, UploadControlUpload_FileUploadComplete);
            return null;
        }

        public void UploadControlUpload_FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            //string uploadDirectory = UploadControlHelper.UploadDirectory;
            int qid = (int)Session["QID"];
            bool attachCert = (bool)Session["AttachCertificate"];
            UploadedFile[] files = ((MVCxUploadControl)sender).UploadedFiles;
            if (files.Length > 0)
            {

                if (files[0].IsValid && !string.IsNullOrWhiteSpace(files[0].FileName))
                {

                    string ext = Path.GetExtension(files[0].FileName);
                    Qualfn qfn =  db.Qualfns.Find(qid);
                    if (qfn != null)
                    {
                        if (attachCert)
                        {
                            qfn.QualfnCopy = files[0].FileBytes;
                            qfn.CertificateType = ext;
                        }
                        else
                        {
                            qfn.TranscriptCopy = files[0].FileBytes;
                            qfn.AttachmentType = ext;
                        }
                        
                        

                        db.Entry(qfn).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                }
                
            }

        }

        public async Task<ActionResult> AttachmentUploadUpload()
        {
            UploadControlExtension.GetUploadedFiles("AttachmentUpload", UploadControlHelper.UploadValidationSettings, UploadControlHelper.FileUploadComplete);
            return null;
        }

        #endregion Uploads

        #region Duplicate Profile

        [CustomAuthorize("Candidate_DuplicateProfileOverrides")]
        public async Task<ActionResult> DuplicateProfileOverrides()
        {
            return View();
        }



        ORS.Models.BORDBEntities db2 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvDuplicateOverridePartial()
        {
            var model = db2.DuplicateProfileOverrides;
            return PartialView("~/Views/Candidate/_gvDuplicateOverridePartial.cshtml", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvDuplicateOverridePartialAddNew(ORS.Models.DuplicateProfileOverride item)
        {
            var model = db2.DuplicateProfileOverrides;
            if (ModelState.IsValid)
            {
                try
                {
                    item.CreateDate = DateTime.Now;
                    item.CreatedBy = (string)Session["CurrentUser"];
                    model.Add(item);
                    db2.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("~/Views/Candidate/_gvDuplicateOverridePartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvDuplicateOverridePartialUpdate(ORS.Models.DuplicateProfileOverride item)
        {
            var model = db2.DuplicateProfileOverrides;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.OverrideID == item.OverrideID);
                    if (modelItem != null)
                    {
                        modelItem.LastUpdateDate = DateTime.Now;
                        modelItem.LastUpdatedBy = (string)Session["CurrentUser"];
                        this.UpdateModel(modelItem);
                        db2.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("~/Views/Candidate/_gvDuplicateOverridePartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvDuplicateOverridePartialDelete(System.Int32 OverrideID)
        {
            var model = db2.DuplicateProfileOverrides;
            if (OverrideID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.OverrideID == OverrideID);
                    if (item != null)
                        model.Remove(item);
                    db2.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/Candidate/_gvDuplicateOverridePartial.cshtml", model.ToList());
        }


        #endregion Duplicate Profile

        #region Medical VET


        /// <summary>
        /// Updates the Medical vetting information
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>
        [CustomAuthorize("Candidate_MedicalVet")]
        public async Task<ActionResult> MedicalVet(int id)
        {
            Offer offer = await db.Offers.FindAsync(id);
            if (offer == null)
            {
                return HttpNotFound();
            }

            MedicalVetVM vm = new MedicalVetVM
            {
                OfferID = id,
                MedicalAdmin = offer.MedicalAdmin,
                MedicalComments = offer.MedicalComments,
                MedicalStatus = offer.MedicalStatus,
                MedicalVetDate = offer.MedicalVetDate,
                MedicalVetted = offer.MedicalVetted,
                MedicalVettedBy = offer.MedicalVettedBy,
                Job = offer.Job
                

            };

            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> MedicalVet(MedicalVetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.MedicalVetDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "You cannot approve an equivalent course that is incomplete!";
                    return View(vm);
                }

                Offer offer = await db.Offers.FindAsync(vm.OfferID);
                if (offer == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! The offer has been deleted by someone!";
                    return View(vm);
                }



                offer.MedicalAdmin = vm.MedicalAdmin;
                offer.MedicalComments = vm.MedicalComments;
                offer.MedicalStatus = vm.MedicalStatus;
                offer.MedicalVetted = (bool)vm.MedicalVetted;
                offer.MedicalVetDate = vm.MedicalVetDate;
                offer.MedicalVettedBy = vm.MedicalVettedBy;


                try
                {
                    db.Entry(offer).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    return View(vm);
                }

                

                return RedirectToAction("Index","Home");

            }
            return View(vm);
        }

        #endregion Medical VET


        #region Security VET
        /// <summary>
        /// Updates the security vetting information
        /// </summary>
        /// <param name="id">OfferID</param>
        /// <returns></returns>
        [CustomAuthorize("Candidate_SecurityVet")]
        public async Task<ActionResult> SecurityVet(int id)
        {
            Offer offer = await db.Offers.FindAsync(id);
            if (offer == null)
            {
                return HttpNotFound();
            }

            SecurityVetVM vm = new SecurityVetVM
            {
                OfferID = id,
                SecurityAdmin = offer.SecurityAdmin,
                SecurityComments = offer.SecurityComments,
                SecurityStatus = offer.SecurityStatus,
                SecurityVetDate = offer.SecurityVetDate,
                SecurityVetted = offer.SecurityVetted,
                SecurityVettedBy = offer.SecurityVettedBy,
                Job = offer.Job


            };

            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SecurityVet(SecurityVetVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.SecurityVetDate == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "You cannot approve an equivalent course that is incomplete!";
                    return View(vm);
                }

                Offer offer = await db.Offers.FindAsync(vm.OfferID);
                if (offer == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! The offer has been deleted by someone!";
                    return View(vm);
                }



                offer.SecurityAdmin = vm.SecurityAdmin;
                offer.SecurityComments = vm.SecurityComments;
                offer.SecurityStatus = vm.SecurityStatus;
                offer.SecurityVetted = (bool)vm.SecurityVetted;
                offer.SecurityVetDate = vm.SecurityVetDate;
                offer.SecurityVettedBy = vm.SecurityVettedBy;


                try
                {
                    db.Entry(offer).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = e.Message;
                    return View(vm);
                }



                return RedirectToAction("Index", "Home");

            }
            return View(vm);
        }


        #endregion Security VET

        #region Helpers

        public bool ValidateCandidate(int candidateID, out List<string> searchResults)
        {
            List<string> msg = new List<string>();
            searchResults = msg;

            //search in institutions to ensure there is a primary school, secondary and tertiary
            var count = (from m in db.Instns
                         where m.CandidateID == candidateID && m.InstnType == "Tertiary"
                         select m).ToList().Count();
            if (count == 0)
            {
                msg.Add( "Tertiary institution is missing");
            }

            count = (from m in db.Instns
                         where m.CandidateID == candidateID && m.InstnType == "Secondary"
                         select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("Secondary school is missing");

            }
            /*
            count = (from m in db.Instns
                     where m.CandidateID == candidateID && m.InstnType == "Primary"
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("Primary school is missing");

            }
            */

            count = (from m in db.Instns
                         from n in db.InstnMajors
                         where m.InstnID == n.InstnID && m.CandidateID == candidateID
                         select n).ToList().Count();
            if (count == 0)
            {
                msg.Add("Course names are missing");

            }

            count = (from m in db.Qualfns
                     where  m.CandidateID == candidateID && m.AcademicLevel == "BD"
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("Bachelors degree qualification is missing");

            }

            count = (from m in db.Qualfns
                     where m.CandidateID == candidateID && (m.AcademicLevel == "SS" )
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No second school certificate was found");

            }

            count = (from m in db.Qualfns
                     where m.CandidateID == candidateID && (m.AcademicLevel == "PPC" || m.AcademicLevel == "PSC")
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No vocational school certificate was found");

            }

            count = (from m in db.Qualfns
                     where m.CandidateID == candidateID && (m.AcademicLevel == "Dip" || m.AcademicLevel == "HDip")
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No diploma was found");

            }

            count = (from m in db.Qualfns
                     where m.CandidateID == candidateID && (m.AcademicLevel == "MD" || m.AcademicLevel == "PhD")
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No advanced degree was found");

            }

            count = (from m in db.Qualfns
                     where m.CandidateID == candidateID && (m.AcademicLevel == "PC")
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No professional certificate was found");

            }

            count = (from m in db.Emplmts
                     where m.CandidateID == candidateID 
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No employment records were found");

            }

            count = (from m in db.Emplmts
                     from n in db.EmplmtDetails
                     where m.CandidateID == candidateID && m.EmplmtID == n.EmplmtID
                     select n).ToList().Count();
            if (count == 0)
            {
                msg.Add("No employment details were found");

            }

            count = (from m in db.Referees
                     where m.CandidateID == candidateID
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("Referees are missing");

            }
            else if (count < 3)
            {
                msg.Add("There were less than the required three referees ");
            }

            /*
            count = (from m in db.Competences
                     where m.CandidateID == candidateID 
                     select m).ToList().Count();
            if (count == 0)
            {
                msg.Add("No competences found");

            }
            */
            if (msg.Count() > 0)
            {
                msg.Add("The validator found some missing information. You may not be able to apply for some jobs. Fill in the mmissing information if it is available");                
                searchResults = msg;
                return false;
            }
            else
            {
                msg.Add("Success! The profile seems to have most of the key information!");
                searchResults = msg;
                return true;
            }


        }

        /// <summary>
        /// Searches the candidate database for a specified profile
        /// </summary>
        /// <param name="vm">object</param>
        /// <returns>true if a similar profile exists</returns>
        public bool CandidateProfileExists(CandidateProfileSearchVM vm)
        {
            //if duplicates are allow for the specified email then return False
            if (ORSDataProvider.AllowDuplicateProfile(vm.Email))
            {
                return false;
            }


            var model1 = from m in db.Candidates
                         select m;
            
            if (vm.CandidateID == null)
            {
                //check for existence of key fields: username, email
                model1 = from m in db.Candidates
                             where m.UserName == vm.UserName || m.Email == vm.Email
                             select m;
            }
            else
            {
                //check for existence of key fields: username, email
                model1 = from m in db.Candidates
                             where (m.CandidateID != (int)vm.CandidateID) && ( m.UserName == vm.UserName || m.Email == vm.Email)
                             select m;
            }
            

            var model = model1.ToList();

            if (model.Count > 0)
            {
                return true;
            }
            //check national id if it exists
            if (vm.NationalID != null)
            {
                if (vm.CandidateID == null)
                {
                    model1 = from m in db.Candidates
                             where m.NationalID == vm.NationalID
                             select m;
                }
                else
                {
                    model1 = from m in db.Candidates
                             where m.CandidateID != vm.CandidateID && m.NationalID == vm.NationalID
                             select m;
                }



            }
            model = model1.ToList();

            if (model.Count > 0)
            {
                return true;
            }


            //check passport number if it exists
            if (vm.PassportNo != null)
            {
                if (vm.CandidateID == null)
                {
                    model1 = from m in db.Candidates
                             where m.PassportNo == vm.PassportNo
                             select m;
                }
                else
                {
                    model1 = from m in db.Candidates
                             where m.CandidateID != vm.CandidateID && m.PassportNo == vm.PassportNo
                             select m;
                }
            }

            model = model1.ToList();
            if (model.Count > 0)
            {
                return true;
            }




            //surname is mandatory
            if (vm.CandidateID == null)
            {
                model1 = from m in db.Candidates
                         where m.Surname == vm.Surname
                         select m;
            }
            else
            {
                model1 = from m in db.Candidates
                         where m.CandidateID != vm.CandidateID &&  m.Surname == vm.Surname
                         select m;
            }
            

            //check in others

            if (vm.Gender != null)
            {
                model1 = from m in model1
                         where m.Gender.Equals(vm.Gender)
                         select m;
            }



            if (vm.FirstName != null)
            {
                model1 = from m in model1
                         where m.FirstName == vm.FirstName
                         select m;
            }

            if (vm.MiddleName != null)
            {
                model1 = from m in model1
                         where m.MiddleName == vm.MiddleName
                         select m;
            }

            //model = model1.ToList();

            //if (model.Count() > 0)
            //{
            //    return true;
            //}

            if (vm.DOB != null)
            {
                model1 = from m in model1
                         where m.BirthDate == vm.DOB
                         select m;
            }

            model = model1.ToList();
            
            if (model.Count() > 0)
            {
                //for the apparent duplication perform another check on both NID and Passport

                for (int i = 0; i < model.Count(); i++)
                {
                    if (model[i].NationalID == vm.NationalID || model[i].PassportNo == vm.PassportNo)
                    {
                        return true;
                    }
                }

            }

            return false;


        }

        #endregion Helpers

    }

    public partial class UploadControlHelper
    {
        public const string UploadDirectory = "~/Content/UploadControl/UploadFolder/";
        public static DevExpress.Web.UploadControlValidationSettings UploadValidationSettings = new DevExpress.Web.UploadControlValidationSettings()
        {
            AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".pdf" },
            MaxFileSize = 4194304
        };

        public static string GetCallbackData(UploadedFile uploadedFile, string fileUrl)
        {

            
            long sizeInkilobytes = uploadedFile.ContentLength / 1024;
            string sizeText = sizeInkilobytes.ToString() + " KB";
            return fileUrl + "|" + sizeText;
        }

        public static void FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.UploadedFile.IsValid)
            {
                // Save uploaded file to some location
            }
        }
    }
}

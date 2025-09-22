using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DevExpress.Web.Internal;
using ORS.Models;

namespace ORS.Controllers
{
    public class GenAppnController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        // GET: GenAppn
        public ActionResult Index()
        {
            return View(db.GenAppns.ToList());
        }

        // GET: GenAppn/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }
            return View(genAppn);
        }

        // GET: GenAppn/ApplyForInternship
        public ActionResult ApplyForInternship()
        {

            GenAppnVM vm = new GenAppnVM
            {
                CandidateID = ORSDataProvider.GetCandidateID((string)Session["CurrentUser"]),
                Category = "Internship"
            
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            
            return View(vm);
        }

        // POST: GenAppn/ApplyForInternship
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyForInternship(GenAppnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                GenAppn genAppn = new GenAppn
                {
                    BusinessArea = vm.BusinessArea,
                    CandidateID = (int)vm.CandidateID,
                    Category = vm.Category,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    EndDate = vm.EndDate,
                    StartDate = vm.StartDate,
                    InstnID = vm.InstnID,
                    Intro = vm.Intro,
                    Status = "Incomplete",
                    FSelected = false,
                    StageStatus = "Submitted"
                    
                };

                try
                {
                    db.GenAppns.Add(genAppn);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ErrorMessage = e.Message;
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }
                
                return RedirectToAction("MyGenAppn");
            }
            else
            {
                ViewBag.ErrorMessage = "There were validation errors. Correct the submitted values and try again!";
                ViewBag.ProcessResult = false;
                
            }

            return View(vm);
        }

        // GET: GenAppn/ApplyForLocum
        public ActionResult ApplyForLocum()
        {

            GenAppnVM vm = new GenAppnVM
            {
                CandidateID = ORSDataProvider.GetCandidateID((string)Session["CurrentUser"]),
                Category = "Locum"

            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            return View(vm);
        }

        // POST: GenAppn/ApplyForLocum
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyForLocum(GenAppnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                GenAppn genAppn = new GenAppn
                {
                    BusinessArea = vm.BusinessArea,
                    CandidateID = (int)vm.CandidateID,
                    Category = vm.Category,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Intro = vm.Intro,
                    Status = "Incomplete",
                    FSelected = false,
                    StageStatus = "Submitted"
                };

                try
                {
                    db.GenAppns.Add(genAppn);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ErrorMessage = e.Message;
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                return RedirectToAction("MyGenAppn");
            }
            else
            {
                ViewBag.ErrorMessage = "There were validation errors. Correct the submitted values and try again!";
                ViewBag.ProcessResult = false;

            }

            return View(vm);
        }

        public ActionResult EditAppn(int id)
        {
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }
            if (genAppn.Category == "Intership")
            {
                return RedirectToAction("EditAppnForInternship", new { id });
            }
            else if  (genAppn.Category == "Locum"){
                return RedirectToAction("EditAppnForLocum", new { id });
            }
            return View();
        }

        // GET: GenAppn/EditAppnForInternship/5
        public ActionResult EditAppnForInternship(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }

            GenAppnVM vm = new GenAppnVM
            {
                BusinessArea = genAppn.BusinessArea,
                CandidateID = genAppn.CandidateID,
                GenAppnID = genAppn.GenAppnID,
                Category = genAppn.Category,
                EndDate = genAppn.EndDate,
                StartDate = genAppn.StartDate,
                InstnID = (int)genAppn.InstnID,
                Intro = genAppn.Intro

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: GenAppn/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAppnForInternship(GenAppnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                GenAppn genAppn = db.GenAppns.Find(vm.GenAppnID);
                if (genAppn == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! The selected record was not found!";
                    return View(vm);
                }
                genAppn.BusinessArea = vm.BusinessArea;
                genAppn.StartDate = vm.StartDate;
                genAppn.EndDate = vm.EndDate;
                genAppn.InstnID = vm.InstnID;
                genAppn.Intro = vm.Intro;
                genAppn.LastUpdateDate = DateTime.Now;
                genAppn.LastUpdatedBy = (string)Session["CurrentUser"];
                try
                {
                    db.Entry(genAppn).State = EntityState.Modified;
                    db.SaveChanges();
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                }
                
                return RedirectToAction("MyGenAppn");
            }
            else
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "There were validation errors. Correct the submitted values and try again!";
            }
            return View(vm);
        }

        // GET: GenAppn/EditAppnForInternship/5
        public ActionResult EditAppnForLocum(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }

            GenAppnVM vm = new GenAppnVM
            {
                BusinessArea = genAppn.BusinessArea,
                CandidateID = genAppn.CandidateID,
                GenAppnID = genAppn.GenAppnID,
                Category = genAppn.Category,
                EndDate = genAppn.EndDate,
                StartDate = genAppn.StartDate,
                InstnID = (int)genAppn.InstnID,
                Intro = genAppn.Intro

            };

            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        // POST: GenAppn/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAppnForLocum(GenAppnVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                GenAppn genAppn = db.GenAppns.Find(vm.GenAppnID);
                if (genAppn == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Oops! The selected record was not found!";
                    return View(vm);
                }
                genAppn.BusinessArea = vm.BusinessArea;
                genAppn.Intro = vm.Intro;
                genAppn.LastUpdateDate = DateTime.Now;
                genAppn.LastUpdatedBy = (string)Session["CurrentUser"];
                try
                {
                    db.Entry(genAppn).State = EntityState.Modified;
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = e.Message;
                }

                return RedirectToAction("MyGenAppn");
            }
            else
            {
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = "There were validation errors. Correct the submitted values and try again!";
            }
            return View(vm);
        }

        public ActionResult CancelAppn(int id)
        {
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }

            if (genAppn.Status == "Incomplete")
            {
                return RedirectToAction("Delete", new { id });
            }
            else if (genAppn.Status == "In Process")
            {
                return RedirectToAction("Cancel", new { id });
            }

            return View();
        }

        // GET: GenAppn/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }
            return View(genAppn);
        }

        // POST: GenAppn/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            GenAppn genAppn = db.GenAppns.Find(id);
            db.GenAppns.Remove(genAppn);
            db.SaveChanges();
            return RedirectToAction("MyGenAppn");
        }

        // GET: GenAppn/Cancel/5
        public ActionResult Cancel(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }
            return View(genAppn);
        }

        // POST: GenAppn/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public ActionResult CancelConfirmed(int id)
        {
            GenAppn genAppn = db.GenAppns.Find(id);
            genAppn.Status = "Cancelled";
            db.Entry(genAppn).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("MyGenAppn");
        }

        // GET: GenAppn/SubmitAppn/5
        public ActionResult SubmitAppn(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GenAppn genAppn = db.GenAppns.Find(id);
            if (genAppn == null)
            {
                return HttpNotFound();
            }
            return View(genAppn);
        }

        // POST: GenAppn/Cancel/5
        [HttpPost, ActionName("SubmitAppn")]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitAppnConfirmed(int id)
        {
            GenAppn genAppn = db.GenAppns.Find(id);
            genAppn.Status = "In Process";
            db.Entry(genAppn).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("MyGenAppn");
        }

        public ActionResult MyGenAppn()
        {
            string userName = (string)Session["CurrentUser"];
            int candidateID = ORSDataProvider.GetCandidateID((string)Session["CurrentUser"]);
            var model = from m in db.GenAppns
                        where m.CandidateID == candidateID && m.Status == "Received"
                        select m;
            ViewBag.CandidateID = candidateID;
            return View(model.ToList());
        }

        [ValidateInput(false)]
        public ActionResult gvMyGenAppnPartial(int id)
        {
            //int candidateID = ORSDataProvider.GetCandidateID((string)Session["CurrentUser"]);
            var model = from m in db.GenAppns
                        where m.CandidateID == id
                        select m;

            return PartialView("_gvMyGenAppnPartial", model.ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

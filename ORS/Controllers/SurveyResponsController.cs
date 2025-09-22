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
    public class SurveyResponsController : Controller
    {
        private static BORDBEntities db = new BORDBEntities();

        #region Responses

        // GET: SurveyRespons
        [CustomAuthorize("SurveyRespons_Index")]
        public ActionResult Index()
        {

            int questionIndex = 1;
            string userID = "anamboze@bou.or.ug";
            var model = ( from m in db.SurveyResponses
                                  where m.Respondent == userID
                                  orderby m.QuestionID
                                  select m).ToList();
            
            

            List<SurveyResponsVM> surveyResponses = new List<SurveyResponsVM>();
            for (int i = 0; i<model.Count(); i++)
            {
                var m = model[i];
                SurveyResponsVM vm = new SurveyResponsVM
                {
                    ResponseID = m.ResponseID,
                    SurveyID = m.SurveyID,
                    QuestionID = m.QuestionID,
                    Question = m.Question,
                    AnswerOption = m.AnswerOption,
                    AnswerText = m.AnswerText,
                    CommentText = m.CommentText,
                    Respondent = m.Respondent,
                    Status = m.Status,
                    QuestionLabel = questionIndex + ". " + m.Question,
                    CommentLabel = ORSDataProvider.GetCommentLabel(m.QuestionID),
                    AnswerOptionList = GetOptionList(m.QuestionID),
                    OptionNumber = GetOptionList(m.QuestionID).Count(),
                    DisplayType = ORSDataProvider.GetDisplayType(m.QuestionID),
                    Alignment = ORSDataProvider.GetButtonAlignment(m.QuestionID)

                };
                questionIndex = questionIndex + 1;
                surveyResponses.Add(vm);
            }

            return View(surveyResponses.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(FormCollection collection)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            int completed = 0;
            bool isComplete = true;
            string userID = "anamboze@bou.or.ug";
            int surveyID = 0;
            int questionID = 0;

            BORDBEntities mydb = new BORDBEntities();
            var model = (from m in mydb.SurveyResponses
                         where m.Respondent == userID
                         orderby m.QuestionID
                         select m).ToList();
            for (int i=0; i<model.Count(); i++)
            {
                surveyID = model[i].SurveyID;
                questionID = model[i].QuestionID;
                string answerOptionName = "txtAnswerOption" + model[i].ResponseID.ToString();
                string commentTextName = "txtCommentText" + model[i].ResponseID.ToString();
                string answerTextName = "txtAnswerText" + model[i].ResponseID.ToString();

                string answerOption = collection[answerOptionName];
                string commentText = collection[commentTextName];
                string answerText = collection[answerTextName];

                //string a = collection.GetValue(answerOptionName).AttemptedValue;
                //string b = collection.GetValue(commentTextName).AttemptedValue;

                //va;idations
                if (ORSDataProvider.GetAnswerType(model[i].QuestionID) != null)
                {
                    if (answerOption == null || answerOption == "-1")
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "There is no answer for question " + i.ToString();
                        isComplete = false;
                    }
                }
                else
                {
                    if (answerText == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "There is no answer for question " + i.ToString();
                        isComplete = false;
                    }
                }

                SurveyRespons sr = mydb.SurveyResponses.Find(model[i].ResponseID);
                if (answerOption == null || answerOption == "-1")
                {
                    sr.AnswerOption = null;
                }
                else
                {
                    sr.AnswerOption = ORSDataProvider.GetAnswerOptionFromIndex(questionID, Convert.ToInt32( answerOption));
                }
                    
                sr.CommentText = commentText;
                sr.AnswerText = answerText;

                mydb.Entry(sr).State = EntityState.Modified;
                try
                {
                    mydb.SaveChanges();
                    isComplete = true;
                }
                catch(Exception e)
                {
                    ViewBag.ProcessResult = false;
                    isComplete = false;
                    if (((string)ViewBag.ProcessMessage).Length == 0)
                    {
                        ViewBag.ProcessMessage = "Question: " + model[i].ToString() + " Error: " + e.Message;
                    }
                    else
                    {
                        ViewBag.ProcessMessage = ViewBag.ProcessMessage + "; " + "Question: " + model[i].ToString() + " Error: " + e.Message;
                    }
                    
                }

                if (isComplete)
                {
                    completed = completed + 1;
                }
                isComplete = false;
                
            }

            ResponseSummaryVM rs = new ResponseSummaryVM
            {
                Respondent = userID,
                SurveyID = surveyID,
                SubmitDate = DateTime.Now,
                TotalQuestions = model.Count(),
                TotalResponses = completed,
                ErrorMessage = ViewBag.ProcessMessage
            };
            TempData["ProcessResult"] = ViewBag.ProcessResult;
            TempData["ProcessMessage"] = ViewBag.ProcessMessage;
            TempData["Summary"] = rs;
            return RedirectToAction("ResponseSummary");
        }


        [CustomAuthorize("SurveyRespons_ResponseSummary")]
        public ActionResult ResponseSummary()
        {
            ViewBag.ProcessResult = (bool)TempData["ProcessResult"];
            ViewBag.ProcessMessage = (string)TempData["ProcessMessage"];

            return View((ResponseSummaryVM)TempData["Summary"]);
        }

        [CustomAuthorize("SurveyRespons_ResponseListing")]
        public ActionResult ResponseListing(int id)
        {
           // BORDBEntities db = new BORDBEntities();
           // var model = (from m in db.SurveyResponses
           //             where m.SurveyID == id
           //             select m).ToList();
            ViewBag.SurveyID = id;
            return View();
        }



        private static List<string> GetOptionList(int questionID)
        {
            
            string answerType = ORSDataProvider.GetAnswerType(questionID);
            var model = (from m in db.ListOfValues
                         where m.LOVDetail1 == "Answer" && m.LOVType == answerType
                         orderby m.LOVCode
                         select new
                         {
                             Code = m.LOVCode,
                             Description = m.LOVDescription
                         }).ToList();


            List<string> lst = new List<string>();

            for (int i = 0; i < model.Count(); i++)
            {
                string imageurl = @"~/Contents/Images/" + answerType + "_" + model[i].Description.Replace(" ", "") + ".png";
                lst.Add(model[i].Code + ";" + model[i].Description + ";" + imageurl);
            }

            return lst;
        }

        // GET: SurveyRespons/Details/5
        [CustomAuthorize("SurveyRespons_Details")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SurveyRespons surveyRespons = db.SurveyResponses.Find(id);
            if (surveyRespons == null)
            {
                return HttpNotFound();
            }
            return View(surveyRespons);
        }

        // GET: SurveyRespons/Create
        [CustomAuthorize("SurveyRespons_Create")]
        public ActionResult Create()
        {
            ViewBag.QuestionID = new SelectList(db.SurveyQuestions, "QuestionID", "Template");
            ViewBag.SurveyID = new SelectList(db.Surveys, "SurveyID", "Template");
            return View();
        }

        // POST: SurveyRespons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ResponseID,Respondent,SurveyID,QuestionID,Question,AnswerOption,CommentText,AnswerText,Status,CreateDate,CreatedBy,LastUpdateDate,LastUpdatedBy")] SurveyRespons surveyRespons)
        {
            if (ModelState.IsValid)
            {
                db.SurveyResponses.Add(surveyRespons);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.QuestionID = new SelectList(db.SurveyQuestions, "QuestionID", "Template", surveyRespons.QuestionID);
            ViewBag.SurveyID = new SelectList(db.Surveys, "SurveyID", "Template", surveyRespons.SurveyID);
            return View(surveyRespons);
        }

        // GET: SurveyRespons/Edit/5
        [CustomAuthorize("SurveyRespons_Edit")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SurveyRespons surveyRespons = db.SurveyResponses.Find(id);
            if (surveyRespons == null)
            {
                return HttpNotFound();
            }
            ViewBag.QuestionID = new SelectList(db.SurveyQuestions, "QuestionID", "Template", surveyRespons.QuestionID);
            ViewBag.SurveyID = new SelectList(db.Surveys, "SurveyID", "Template", surveyRespons.SurveyID);
            return View(surveyRespons);
        }

        // POST: SurveyRespons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ResponseID,Respondent,SurveyID,QuestionID,Question,AnswerOption,CommentText,AnswerText,Status,CreateDate,CreatedBy,LastUpdateDate,LastUpdatedBy")] SurveyRespons surveyRespons)
        {
            if (ModelState.IsValid)
            {
                db.Entry(surveyRespons).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.QuestionID = new SelectList(db.SurveyQuestions, "QuestionID", "Template", surveyRespons.QuestionID);
            ViewBag.SurveyID = new SelectList(db.Surveys, "SurveyID", "Template", surveyRespons.SurveyID);
            return View(surveyRespons);
        }

        // GET: SurveyRespons/Delete/5
        [CustomAuthorize("SurveyRespons_Delete")]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SurveyRespons surveyRespons = db.SurveyResponses.Find(id);
            if (surveyRespons == null)
            {
                return HttpNotFound();
            }
            return View(surveyRespons);
        }

        // POST: SurveyRespons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SurveyRespons surveyRespons = db.SurveyResponses.Find(id);
            db.SurveyResponses.Remove(surveyRespons);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

#endregion Responses

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Partials

        [ValidateInput(false)]
        public ActionResult gvResponsePartial(int id)
        {
            /*
            var ans = from m in db.SurveyResponses
                        from n in db.SurveyQuestions
                        where m.SurveyID == id && m.QuestionID == n.QuestionID
                        select new {
                        m.ResponseID,
                        m.Respondent,
                        m.QuestionID,
                        m.Question,
                        m.AnswerOption,
                        m.CommentText,
                        m.AnswerText,
                        n.AnswerType
                        };
            var model = from x in db.ListOfValues
                        from n in ans
                        where n.AnswerType == x.LOVType && x.LOVCode == n.AnswerOption
                        select x.LOVDescription;
            */
            var model = from m in db.vResponses
                        where m.SurveyID == id
                        select m;
            return PartialView("~/Views/SurveyRespons/_gvResponsePartial.cshtml", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult gvResponsePartialAddNew(ORS.Models.SurveyRespons item)
        {
            var model = db.SurveyResponses;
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
            return PartialView("~/Views/SurveyRespons/_gvResponsePartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvResponsePartialUpdate(ORS.Models.SurveyRespons item)
        {
            var model = db.SurveyResponses;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.ResponseID == item.ResponseID);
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
            return PartialView("~/Views/SurveyRespons/_gvResponsePartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult gvResponsePartialDelete(System.Int32 ResponseID)
        {
            var model = db.SurveyResponses;
            if (ResponseID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.ResponseID == ResponseID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/SurveyRespons/_gvResponsePartial.cshtml", model.ToList());
        }

#endregion Partials


    }
}

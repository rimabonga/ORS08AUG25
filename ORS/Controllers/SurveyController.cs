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
using DevExpress.Utils;
using DevExpress.Web;
using System.Web.UI.WebControls;
using ORS.Attributes;

namespace ORS.Controllers
{
    public class SurveyController : Controller
    {
        private BORDBEntities db = new BORDBEntities();

        #region Surveys

        // GET: Survey
        [CustomAuthorize("Survey_Index")]
        public ActionResult Index()
        {
            SecurityDataProvider.UpdateUserLogin((string)Session["CurrentUser"]);
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Survey_Index", (string)Session["CurrentUser"]);


            return View(db.Surveys.ToList());
        }

        //GET: Survey/Create
        [CustomAuthorize("Survey_Create")]
        public ActionResult Create()
        {
            SurveyVM vm = new SurveyVM();
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Survey_Create", (string)Session["CurrentUser"]);

            return View(vm);
        }

        //POST: Survey/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SurveyVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.Template == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The question template is required";
                    return View(vm);
                }


                Survey survey = new Survey
                {
                    Template = vm.Template,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate,
                    Status = "Created",
                    TargetGroup = vm.TargetGroup,
                    VacID = vm.VacID,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"]
                };

                try
                {
                    db.Surveys.Add(survey);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Error occured while saving the record! Error (" + e.Message + ")";
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors. Please correct the values and resubmit";
            }

            return View(vm);
        }

        //GET: Survey/Edit/5
        [CustomAuthorize("Survey_Edit")]
        public ActionResult Edit(int id)
        {
            SecurityDataProvider.CreateAuditLog((int)AuditEventType.BROWSE, "Page access", "Survey_Edit", (string)Session["CurrentUser"]);

            Survey survey = db.Surveys.Find(id);
            if (survey == null)
            {
                return HttpNotFound();
            }

            SurveyVM vm = new SurveyVM
            {
                SurveyID = survey.SurveyID,
                Template = survey.Template,
                StartDate = survey.StartDate,
                EndDate = survey.EndDate,
                TargetGroup = survey.TargetGroup,
                VacID = (int)survey.VacID
            };
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        //POST: Survey/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SurveyVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            if (ModelState.IsValid)
            {
                if (vm.Template == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The question template is required";
                    return View(vm);
                }

                Survey survey = db.Surveys.Find(vm.SurveyID);

                if (survey == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "n template is required";
                    return View(vm);
                }


                survey.Template = vm.Template;
                survey.StartDate = vm.StartDate;
                survey.EndDate = vm.EndDate;
                survey.Status = "Created";
                survey.TargetGroup = vm.TargetGroup;
                survey.VacID = vm.VacID;
                survey.LastUpdateDate = DateTime.Now;
                survey.LastUpdatedBy = (string)Session["CurrentUser"];


                try
                {
                    db.Entry(survey).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Error occured while saving the record! Error (" + e.Message + ")";
                }
            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors. Please correct the values and resubmit";
            }

            return View(vm);
        }


        // GET: SurveyQuestion/Delete/5
        [CustomAuthorize("Survey_Delete")]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SurveyQuestion surveyQuestion = db.SurveyQuestions.Find(id);
            if (surveyQuestion == null)
            {
                return HttpNotFound();
            }
            return View(surveyQuestion);
        }

        // POST: SurveyQuestion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SurveyQuestion surveyQuestion = db.SurveyQuestions.Find(id);
            db.SurveyQuestions.Remove(surveyQuestion);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: SurveyQuestion/Details/5
        [CustomAuthorize("Survey_Details")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SurveyQuestion surveyQuestion = db.SurveyQuestions.Find(id);
            if (surveyQuestion == null)
            {
                return HttpNotFound();
            }
            return View(surveyQuestion);
        }


        #endregion Surveys

        #region Questions

        //GET: Questions
        [CustomAuthorize("Survey_SurveyQuestions")]
        public ActionResult SurveyQuestions()
        {
            return View();
        }

        // GET: Survey/CreateQuestion
        [CustomAuthorize("Survey_CreateQuestion")]
        public ActionResult CreateQuestion()
        {
            SurveyQuestionVM vm = new SurveyQuestionVM();
            if ((string)Session["SurveyQuestionTemplate"] != null)
            {
                vm.Template = (string)Session["SurveyQuestionTemplate"];
            };
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        // POST: Survey/CreateQuestion
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateQuestion(SurveyQuestionVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.Template == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The template name is required!";
                    return View(vm);
                }

                if (vm.Question == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The survey question is required!";
                    return View(vm);
                }

                if (vm.AnswerType != null)
                {
                    if (vm.IncludeComment && vm.CommentLeadText == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The comment lead text is required!";
                        return View(vm);
                    }
                }
                else
                {
                    vm.IncludeComment = false;
                }


                Session["SurveyQuestionTemplate"] = vm.Template;

                SurveyQuestion surveyQuestion = new SurveyQuestion
                {
                    Template = vm.Template,
                    Question = vm.Question,
                    AnswerType = vm.AnswerType,
                    IncludeComment = vm.IncludeComment,
                    CommentLeadText = vm.CommentLeadText,
                    MaxLength = vm.MaxLength,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    DisplayType = vm.DisplayType,
                    Alignment = vm.Alignment
                };

                try
                {
                    db.SurveyQuestions.Add(surveyQuestion);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "There was an error saving the record! (Error: " + e.Message + ")";
                }

                return RedirectToAction("SurveyQuestions");
            }

            return View(vm);
        }

        // GET: Survey/EditQuestion/5
        [CustomAuthorize("Survey_EditQuestion")]
        public ActionResult EditQuestion(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SurveyQuestion surveyQuestion = db.SurveyQuestions.Find(id);
            if (surveyQuestion == null)
            {
                return RedirectToAction("CreateQuestion");
            }

            SurveyQuestionVM vm = new SurveyQuestionVM
            {
                QuestionID = surveyQuestion.QuestionID,
                Question = surveyQuestion.Question,
                AnswerType = surveyQuestion.AnswerType,
                IncludeComment = surveyQuestion.IncludeComment,
                CommentLeadText = surveyQuestion.CommentLeadText,
                MaxLength = surveyQuestion.MaxLength,
                Template = surveyQuestion.Template,
                DisplayType = surveyQuestion.DisplayType,
                Alignment = surveyQuestion.Alignment

            };

            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }

        // POST: Survey/EditQuestion/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditQuestion(SurveyQuestionVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.Template == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The template name is required!";
                    return View(vm);
                }

                if (vm.Question == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "The survey question is required!";
                    return View(vm);
                }

                if (vm.AnswerType != null)
                {
                    if (vm.IncludeComment && vm.CommentLeadText == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ProcessMessage = "The comment lead text is required!";
                        return View(vm);
                    }
                }
                else
                {
                    vm.IncludeComment = false;
                }

                SurveyQuestion surveyQuestion = db.SurveyQuestions.Find(vm.QuestionID);

                if (surveyQuestion == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "Oops! The question to be modified was not found! It might have been deleted by another user";
                    return View(vm);
                }

                surveyQuestion.Question = vm.Question;
                surveyQuestion.AnswerType = vm.AnswerType;
                surveyQuestion.IncludeComment = vm.IncludeComment;
                surveyQuestion.CommentLeadText = vm.CommentLeadText;
                surveyQuestion.Template = vm.Template;
                surveyQuestion.LastUpdateDate = DateTime.Now;
                surveyQuestion.LastUpdatedBy = (string)Session["CurrentUser"];
                surveyQuestion.DisplayType = vm.DisplayType;
                surveyQuestion.Alignment = vm.Alignment;

                try
                {
                    db.Entry(surveyQuestion).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("SurveyQuestions");
                }
                catch (Exception e)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ProcessMessage = "There was an error saving the record! (Error: " + e.Message + ")";
                }


            }
            return View(vm);
        }




        #endregion Questions

        #region Invitations
        [CustomAuthorize("Survey_SurveyInvitations")]
        public ActionResult SurveyInvitations(int id)
        {
            ViewBag.SurveyID = id;
            return View();
        }

        #endregion Invitations



        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Partials

        ORS.Models.BORDBEntities db1 = new ORS.Models.BORDBEntities();

        [ValidateInput(false)]
        public ActionResult gvSurveyQuestionPartial()
        {
            var model = db1.SurveyQuestions;
            return PartialView("~/Views/Survey/_gvSurveyQuestionPartial.cshtml", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvSurveyQuestionPartialDelete(System.Int32 QuestionID)
        {
            var model = db1.SurveyQuestions;
            if (QuestionID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.QuestionID == QuestionID);
                    if (item != null)
                        model.Remove(item);
                    db1.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/Survey/_gvSurveyQuestionPartial.cshtml", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvSurveyPartial()
        {
            var model = db.Surveys;
            return PartialView("~/Views/Survey/_gvSurveyPartial.cshtml", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvSurveyPartialDelete(System.Int32 SurveyID)
        {
            var model = db.Surveys;
            if (SurveyID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.SurveyID == SurveyID);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/Survey/_gvSurveyPartial.cshtml", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvSurveyInvitationPartial(int? id)
        {
            if (id == null)
            {
                id = 0;
            }

            var model = from m in db.SurveyInvitations
                        where m.SurveyID == id
                        select m;
            return PartialView("~/Views/Survey/_gvSurveyInvitationPartial.cshtml", model.ToList());
        }


        [HttpPost, ValidateInput(false)]
        public ActionResult gvSurveyInvitationPartialDelete(System.Int32 InvitationID)
        {
            int surveyID = 0;
            var model = db.SurveyInvitations;
            var model1 = from m in db.SurveyInvitations
                         select m;


            if (InvitationID >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.InvitationID == InvitationID);
                    if (item != null)
                    {
                        surveyID = item.SurveyID;
                        model.Remove(item);
                        db.SaveChanges();

                        model1 = from m in db.SurveyInvitations
                                 where m.SurveyID == surveyID
                                 select m;

                    }

                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/Survey/_gvSurveyPartial.cshtml", model1.ToList());
        }


        #endregion Partials


        #region Survey Responses

        /// <summary>
        /// Opens a view to select survey recipients and initiate to send
        /// </summary>
        /// <param name="surveyID"></param>
        /// <returns></returns>
        [CustomAuthorize("Survey_SendSurveyInvitations")]
        public ActionResult SendSurveyInvitations(int id)
        {
            Survey survey = db.Surveys.Find(id);
            if (survey == null)
            {
                return HttpNotFound();
            }


            RespondentInvitationVM vm = new RespondentInvitationVM(id);

            if (survey.VacID != null)
            {
                vm.ShowVacancyApplicants = true;
                vm.VacID = (int)survey.VacID;
            }

            if (survey.TargetGroup == "Shortlisted Applicants")
            {
                vm.ShowApplicants = true;
            }

            if (survey.TargetGroup == "Shortlisted Applicants and Users")
            {
                vm.ShowApplicants = true;
                vm.ShowUsers = true;
            }

            if (survey.TargetGroup == "Users")
            {
                vm.ShowUsers = true;
            }

            ViewBag.BulkProcessResult = false;
            ViewBag.SurveyID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendSurveyInvitations(RespondentInvitationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";
            ViewBag.BulkProcessResult = false;


            if (ModelState.IsValid)
            {
                if (vm.Respondents == null)
                {
                    ViewBag.ProcessMessage = "No recipients selected";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                if (vm.SurveyID == 0 )
                {
                    ViewBag.ProcessMessage = "No survey was specified";
                    ViewBag.ProcessResult = false;
                    return View(vm);
                }

                string[] lst = vm.Respondents.Split(';');

                int saved = 0;

                for (int i = 0; i < lst.Length; i++)
                {
                    if (!String.IsNullOrEmpty(lst[i]) && lst[i] != null && lst[i].Length != 0)
                    {
                        SurveyInvitation sl = new SurveyInvitation();
                        string myemail = lst[i].Substring(2);
                        sl.Respondent = myemail;
                        sl.SurveyID = vm.SurveyID;
                        sl.Notified = true;
                        sl.Responded = false;
                        sl.NotificationDate = DateTime.Now;
                        sl.CreateDate = DateTime.Now;
                        sl.CreatedBy = (string)Session["CurrentUser"];
                        int notificationID = 0;
                        try
                        {
                            //create a notification for the invitation
                            notificationID = CreateNotification(sl);
                            if (notificationID > 0)
                            {
                                db.SurveyInvitations.Add(sl);
                                db.SaveChanges();
                                saved = saved + 1;
                            }
                            

                        }
                        catch (Exception e)
                        {
                            //to avoid subsequent errors rmove the offending item from the collection
                            db.SurveyInvitations.Remove(sl);
                            

                            ViewBag.ProcessResult = true;

                            if (ViewBag.ProcessMessage == null)
                            {
                                ViewBag.ProcessMessage = lst[i] + ": " + e.Message + @"<br />";
                            }
                            else
                            {
                                ViewBag.ProcessMessage = ViewBag.ProcessMessage + "; " + lst[i] + ": " + e.Message + @"<br />";
                            }

                            //if there is already a notification, delete it
                            if (notificationID > 0)
                                DeleteNotification(notificationID);

                        }
                    }


                }
                if (saved > 0)
                {
                    //return RedirectToAction("SurveyInvitations", new { id = vm.SurveyID });
                    string msg = "";
                    //msg = msg + @"Layout = '~/ Views / Shared / _lightLayout.cshtml';";
                    //msg = msg + @"@{ViewBag.Title = 'Survey Respondents';}";
                    
                    msg = msg + String.Format("<p><a href='{0}'>Home</a> | ", Url.Action("Index", "Home", new { }));
                    msg = msg + String.Format("<a href='{0}'>Suvey Invitations</a> </p> <br />", Url.Action("SurveyInvitations", "Survey", new { id = vm.SurveyID }));

                    msg = msg + @"<h2>Bulk Process Results</h2> <hr />";
                    msg = msg + String.Format("<p>A total of {0} out of {1} respondents were notified.</p>", saved, lst.Length);
                    if (saved < lst.Length)
                    {
                        msg = msg + String.Format("<p>Notifications to {0} respondents were not successfull due to various reasons. See details in the error messages.</p> <hr /> <p><b>Error Listing</b></p>", lst.Length - saved);
                        msg = msg + (string)ViewBag.ProcessMessage;
                    }
                    
                    
                    ViewBag.BulkProcessResult = true;

                    //generate response rows
                    var model = (from m in db.SurveyInvitations
                                 where m.SurveyID == vm.SurveyID
                                 select m).ToList();
                    var questionList = (from m in db.Surveys
                                        from n in db.SurveyQuestions
                                        where n.Template == m.Template && m.SurveyID == vm.SurveyID
                                        select n).ToList();

                    for (int i=0; i<model.Count(); i++)
                    {
                        for (int j=0; j<questionList.Count(); j++)
                        {
                            SurveyRespons sr = new SurveyRespons
                            {
                                SurveyID = model[i].SurveyID,
                                Respondent = model[i].Respondent,
                                QuestionID = questionList[j].QuestionID,
                                Question = questionList[j].Question,
                                CreateDate = DateTime.Now,
                                CreatedBy = (string)Session["CurrentUser"]

                            };

                            db.SurveyResponses.Add(sr);
                            try
                            {
                                db.SaveChanges();
                            }
                            catch
                            {
                                break;
                            }

                        }

                    }
                    
                    return Content(msg, "text/html", System.Text.Encoding.UTF8);
                }


            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ProcessMessage = "There were validation errors!";
            }

            return View(vm);
        }

        [CustomAuthorize("Survey_Generate")]
        public ActionResult Generate(int id)
        {
            ViewBag.SurveyID = id;
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            //generate response rows
            var model = (from m in db.SurveyInvitations
                         where m.SurveyID == id
                         select m).ToList();
            var questionList = (from m in db.Surveys
                                from n in db.SurveyQuestions
                                where n.Template == m.Template && m.SurveyID == id
                                select n).ToList();

            for (int i = 0; i < model.Count(); i++)
            {
                for (int j = 0; j < questionList.Count(); j++)
                {
                    SurveyRespons sr = new SurveyRespons
                    {
                        SurveyID = model[i].SurveyID,
                        Respondent = model[i].Respondent,
                        QuestionID = questionList[j].QuestionID,
                        Question = questionList[j].Question,
                        CreateDate = DateTime.Now,
                        CreatedBy = (string)Session["CurrentUser"]

                    };

                    db.SurveyResponses.Add(sr);
                    try
                    {
                        db.SaveChanges();
                    }
                    catch (DbEntityValidationException e)
                    {
                        string msg = ORSDataProvider.EnumerateErrors(e);
                        ViewBag.ProcessMessage = ViewBag.ProcessMessage + "; " + msg;
                    }

                }

            }

            return View();
        }

        public static int CreateNotification(SurveyInvitation si)
        {
            if (si == null)
            {
                return 0;
            }

            Notification notification = new Notification
            {
                Username = si.Respondent,
                MessageType = "Survey",
                Message = "Message",
                Subject = "Feedback",
                ReadStatus = false,
                NotificationDate = DateTime.Now,
                CreateDate = DateTime.Now,
                CreatedBy = si.CreatedBy,
                Status = "Active"

            };

            BORDBEntities db = new BORDBEntities();
            try
            {
                db.Notifications.Add(notification);
                db.SaveChanges();
                return notification.Id;
            }
            catch
            {
                db.Notifications.Remove(notification);
                return 0;
            }
            
        }

        public static void DeleteNotification(int id)
        {
            BORDBEntities db = new BORDBEntities();
            Notification notification = db.Notifications.Find(id);

            if (notification != null)
            {
                db.Notifications.Remove(notification);
                db.SaveChanges();
            }


        }

        #endregion Survey Responses

        #region AJAX
        public JsonResult SaveAJAX(string invitationID, int questionID, string userID, string answerOption, string commentText, string answerText )
        {
            BORDBEntities db = new BORDBEntities();
            //string[] s = id.Split('_');
            //int invitationID = Convert.ToInt32(s[0]);
            //int questionID = Convert.ToInt32(s[1]);

            SurveyInvitation si = db.SurveyInvitations.Find(invitationID);
            if (si == null)
            {
                return Json("Error");
            }

            string respondent = si.Respondent;
            if (userID != respondent) 
                return Json("Error");

            int surveyID = si.SurveyID;

            SurveyRespons sr = new SurveyRespons
            {
                SurveyID = surveyID,
                Respondent = respondent,
                QuestionID = questionID,
                AnswerOption = answerOption,
                AnswerText = answerText,
                CommentText = commentText,
                CreateDate = DateTime.Now,
                CreatedBy = (string)Session["CurrentUser"]
            };

            try
            {
                db.SurveyResponses.Add(sr);
                db.SaveChanges();
                return Json("Record saved successfully!");
            }
            catch(Exception e)
            {
                return Json("The record could not be saved. Error: (" + e.Message + ")");
            }
        }

        /// <summary>
        /// Gets all the responses for the current user for the selected survey.Then divides the rows into grooups of a given number specified in the survey definition
        /// Each group is contained in a list of objects which is in turn stored in an array of lists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        public ActionResult Respond(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ProcessMessage = "";

            int questionIndex = 1;
            string userID = "anamboze@bou.or.ug";
            var model = (from m in db.SurveyResponses
                         where m.Respondent == userID
                         orderby m.QuestionID
                         select m).ToList();



            List<SurveyResponsVM> surveyResponses = new List<SurveyResponsVM>();
            for (int i = 0; i < model.Count(); i++)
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
        public ActionResult Respond(FormCollection collection)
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
            for (int i = 0; i < model.Count(); i++)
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
                    sr.AnswerOption = ORSDataProvider.GetAnswerOptionFromIndex(questionID, Convert.ToInt32(answerOption));
                }

                sr.CommentText = commentText;
                sr.AnswerText = answerText;

                mydb.Entry(sr).State = EntityState.Modified;
                try
                {
                    mydb.SaveChanges();
                    isComplete = true;
                }
                catch (Exception e)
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

        public ActionResult SignaturePad()
        {
            UserPicVM vm = new UserPicVM();
            vm.Username = "jkansiime";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignaturePad(UserPicVM vm)
        {
            if (ModelState.IsValid)
            {
                wzUser user = db.wzUsers.FirstOrDefault(it => it.UserName == vm.Username);
                if (user != null)
                {
                    user.SignaturePic = vm.SignaturePic;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }

            return View(vm);
        }


        public ActionResult ResponseSummary()
        {
            ViewBag.ProcessResult = (bool)TempData["ProcessResult"];
            ViewBag.ProcessMessage = (string)TempData["ProcessMessage"];

            return View((ResponseSummaryVM)TempData["Summary"]);
        }




        public ActionResult ResponseListing(int id)
        {
            BORDBEntities db = new BORDBEntities();
            var model = (from m in db.SurveyResponses
                         where m.SurveyID == id
                         select m).ToList();

            return View(model);
        }
        private static List<string> GetOptionList(int questionID)
        {
            BORDBEntities db = new BORDBEntities();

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

        #endregion AJAX

    }

    public static class FormLayoutHelper
    {
        private static FormLayoutSettings<SurveyResponsVM> exportMainSettings;

        
        public static FormLayoutSettings<SurveyResponsVM> ExportMainSettings
        {
            get
            {
                if (exportMainSettings == null)
                    exportMainSettings = CreateExportMainSettings();
                return exportMainSettings;
            }
        }
        public static FormLayoutSettings<SurveyResponsVM> CreateExportMainSettings()
        {
            int surveyID = (int)HttpContext.Current.Session["SurveyID"];
            int questionID = 0;
            string alignment = "";
            string displayType = "";

            FormLayoutSettings<SurveyResponsVM> settings = new FormLayoutSettings<SurveyResponsVM>();
            settings.Name = "flCreateSurvey";
            settings.Styles.LayoutItem.Caption.ForeColor = System.Drawing.Color.Maroon;
            settings.Styles.LayoutItem.Caption.Font.Name = "Calibri";
            settings.Width = System.Web.UI.WebControls.Unit.Percentage(100);
            var groupItem = settings.Items.AddGroupItem(groupSettings =>
            {
                groupSettings.Caption = "Group1";
                groupSettings.ShowCaption = DefaultBoolean.False;
                groupSettings.GroupBoxDecoration = GroupBoxDecoration.HeadingLine;
                groupSettings.ColumnCount = 4;
            });

            groupItem.SettingsItems.ShowCaption = DefaultBoolean.True;
            groupItem.SettingsItemCaptions.Location = LayoutItemCaptionLocation.Left;
            groupItem.SettingsItemHelpTexts.Position = HelpTextPosition.Auto;


            groupItem.Items.Add(m => m.QuestionLabel, s =>
            {
                s.Caption = "Question";
                s.ColumnSpan = 3;
                s.Width = Unit.Percentage(100);
                s.ShowCaption = DefaultBoolean.False;
                s.NestedExtensionType = FormLayoutNestedExtensionItemType.Label;

            });
            groupItem.Items.Add(m => m.QuestionID).ClientVisible = false;

            if (ORS.Models.ORSDataProvider.GetAnswerType(questionID) != null)
            {
                
                var col1 = groupItem.Items.Add(m => m.AnswerOption, s =>
                {
                    s.ShowCaption = DefaultBoolean.False;
                    s.ColumnSpan = 4;
                    s.Width = Unit.Percentage(100);
                    s.NestedExtensionType = FormLayoutNestedExtensionItemType.RadioButtonList;

                    if (alignment == "Horizontal")
                    {
                        ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.RepeatDirection = RepeatDirection.Horizontal;
                        ((RadioButtonListSettings)s.NestedExtensionSettings).Width = Unit.Percentage(100);
                        ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.ItemSpacing = Unit.Pixel(130);
                    }
                    else
                    {
                        ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.RepeatDirection = RepeatDirection.Vertical;
                    }

                    ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.DataSource = ORS.Models.ORSDataProvider.GetAnswerOptions(ORS.Models.ORSDataProvider.GetAnswerType(questionID));
                    ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.ValueField = "Code";
                    ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.TextField = "Description";

                    if (displayType == "Text and Image")
                    {
                        ((RadioButtonListSettings)s.NestedExtensionSettings).Properties.ImageUrlField = "ImageUrl";
                    }

                });

                if (ORS.Models.ORSDataProvider.GetIncludeComment(questionID))
                {
                    groupItem.Items.Add(m => m.CommentLabel, s =>
                    {
                        s.ShowCaption = DefaultBoolean.False;
                        s.ColumnSpan = 3;
                        s.Width = Unit.Percentage(100);
                        s.NestedExtensionType = FormLayoutNestedExtensionItemType.Label;

                    });
                    groupItem.Items.AddEmptyItem();

                    groupItem.Items.Add(m => m.CommentText, s =>
                    {
                        s.Caption = "Comment";
                        s.ColumnSpan = 3;
                        s.Width = Unit.Percentage(100);
                        s.ShowCaption = DefaultBoolean.False;

                        s.NestedExtensionType = FormLayoutNestedExtensionItemType.Memo;
                        ((MemoSettings)s.NestedExtensionSettings).Properties.MaxLength = ORS.Models.ORSDataProvider.GetCommentMaxLength(questionID);
                        ((MemoSettings)s.NestedExtensionSettings).Properties.Columns = 110;
                        ((MemoSettings)s.NestedExtensionSettings).Properties.Height = Unit.Pixel(300);


                    });
                    groupItem.Items.AddEmptyItem();
                }

            }
            else
            {
                groupItem.Items.Add(m => m.AnswerText, s =>
                {
                    s.Caption = "Response";
                    s.ColumnSpan = 4;
                    s.Width = Unit.Percentage(100);
                    s.NestedExtensionType = FormLayoutNestedExtensionItemType.Memo;
                    ((MemoSettings)s.NestedExtensionSettings).Properties.MaxLength = ORS.Models.ORSDataProvider.GetCommentMaxLength(questionID);

                });
            }

            return settings;

        }

        
    }
}

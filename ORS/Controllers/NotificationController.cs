using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ORS.Models;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.Owin;
using System.Data.Entity;
using ORS.Attributes;

namespace ORS.Controllers
{
    public class NotificationController : Controller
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

        BORDBEntities db = new BORDBEntities();
        
        // GET: Notification
        public ActionResult Index()
        {
            var strUser = (string)Session["CurrentUser"];

            var model = from m in db.Notifications
                        where m.Username == strUser
                        select m;

            return View(model.ToList());
        }


        #region Partials

        [ValidateInput(false)]
        public ActionResult gvSentNoticePartial(int id)
        {
            //string user = (string)Session["CurrentUser"];
            var model = from m in db.Notifications
                        where m.LinkID == id
                        select m;
            return PartialView("_gvSentNoticePartial", model.ToList());
        }


        [ValidateInput(false)]
        public ActionResult gvNotificationPartial()
        {
            string user = (string)Session["CurrentUser"];
            var model = from m in db.Notifications
                        where m.Username == user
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

        public ActionResult gvSentNoticePartialDelete(System.Int32 Id)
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
            return PartialView("_gvSentNoticePartial", model.ToList());
        }
        #endregion Partials

        #region Details


        [CustomAuthorize("Notification_Details")]
        public ActionResult Details(int id)
        {
            string username = (string)Session["CurrentUser"];
            Notification notfn = db.Notifications.Find(id );
            if (notfn == null)
            {
                ErrorVM e = new ErrorVM
                {

                    ErrorMessage = "You have no permission to view this notification",
                    LinkText1 = "Home",
                    ActionName1 = "Index",
                    ControllerName1 = "Home",
                    ObjectRouteValues1 = new { },
                    LinkText2 = "Back",
                    ActionName2 = "Index",
                    ControllerName2 = "Home",
                    ObjectRouteValues2 = new { },
                    Prompt = "The operation is aborted",
                    Title = "Notification Error",
                    ErrorID = 1,
                    ShowButton1 = true,
                    ShowButton2 = false

                };
                TempData["ErrorObject"] = e;
                return RedirectToAction("ShowError", "Error", new { });
            }
            //ensure the notification is for the current user

            NotificationDetailVM vm = new NotificationDetailVM
            {
                Id = id,
                Message = notfn.Message,
                MessageType = notfn.MessageType,
                Subject = notfn.Subject,
                NotificationDate = notfn.NotificationDate,
                Username = notfn.Username,
                Status = notfn.Status,
                ReadStatus = notfn.ReadStatus,
                //Sender = ORSDataProvider.GetUserName(notfn.CreatedBy),
                //Receiver = ORSDataProvider.GetUserName(notfn.Username)
                Sender = notfn.CreatedBy,
                Receiver = notfn.Username
            };
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);


        }

        [CustomAuthorize("Notification_Create")]
        public ActionResult Create()
        {
            NotificationVM vm = new NotificationVM();
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult Create(NotificationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {
                if (vm.Username == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "The recipient is required";
                    return View(vm);
                }

                if (vm.Message == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "You cannot send out an empty message";
                    return View(vm);
                }

                Notification n = new Notification
                {
                    Message = vm.Message,
                    MessageType = vm.MessageType,
                    NotificationDate = DateTime.Now,
                    ReadStatus = false,
                    Subject = vm.Subject,
                    Username = vm.Username,
                    CreateDate = DateTime.Now,
                    CreatedBy = (string)Session["CurrentUser"],
                    Status = "Active"
                };

                try
                {
                    db.Notifications.Add(n);
                    db.SaveChanges();
                }
                catch(Exception e)
                {
                    db.Notifications.Remove(n);
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "Failed to save notification. " + e.Message;
                    return View(vm);
                }

                //send email notification
                SendNotifications(vm);


            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        [CustomAuthorize("Notification_Archive")]
        public ActionResult Archive(int id)
        {
            Notification notfn = db.Notifications.Find(id);
            if (notfn != null)
            {
                //if (notfn.Username == (string)Session["CurrentUser"])
                //{
                    notfn.Status = "Archive";

                    db.Entry(notfn).State = EntityState.Modified;
                    try
                    {
                        db.SaveChanges();
                    }
                    catch
                    {
                        return RedirectToAction("Index", "Home");
                    }
                //}
            }

            return RedirectToAction("Index", "Home");
        }


        [CustomAuthorize("Notification_Recall")]
        public ActionResult Recall(int id)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            Notification notfn = db.Notifications.Find(id);
            if (notfn == null)
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "Oops! The notification was not found! Abort the operation";
                NotificationVM vm1 = new NotificationVM();
                vm1.Id = 0;
                return View(vm1);
            }

            

            NotificationVM vm = new NotificationVM
            {
                Id = id,
                Status = notfn.Status,
                MessageType = notfn.MessageType,
                Message = notfn.Message,
                Username = notfn.Username,
                NotificationDate = notfn.NotificationDate

            };

            //check if current user is the sender
            if (notfn.CreatedBy != (string)Session["CurrentUser"])
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "You cannot recall this notification. Only the sender can recall a notification! Abort the operation";
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Recall(NotificationVM vm)
        {
            if (ModelState.IsValid)
            {
                if (vm.ConfirmAction)
                {
                    Notification notfn = db.Notifications.Find(vm.Id);
                    if (notfn == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Oops! The notification was not found! Abort the operation";
                        return View(vm);
                    }



                    if (notfn.CreatedBy == (string)Session["CurrentUser"])
                    {
                        notfn.Status = "Recalled";
                        notfn.Username = (string)Session["CurrentUser"];

                        db.Entry(notfn).State = EntityState.Modified;
                        try
                        {
                            db.SaveChanges();
                            return RedirectToAction("Index", "Home");
                        }
                        catch (Exception e)
                        {
                            ViewBag.ProcessResult = false;
                            ViewBag.ErrorMessage = "Changes could not be saved " + e.Message;
                            return View(vm);
                        }
                    }
                    else
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "You cannot recall this notification. Only the sender can recall a notification! Abort the operation";
                        return View(vm);
                    }
                }
                else
                {
                    return RedirectToAction("Index", "Home");

                }

            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";

            }
            return View(vm);
        }

        [CustomAuthorize("Notification_BulkCreate")]
        public ActionResult BulkCreate(string source)
        {

            NotificationVM vm = new NotificationVM();

            if (source == "Applicants")
            {
                List<int> listCommon = (List<int>)Session["Applicantlist"];
                vm.LimitToList = listCommon.Count() > 0;
                vm.Recipients = listCommon.Count();
                var model = (from m in db.Appns
                             from n in listCommon
                             where m.AppnID == n
                             select m.Email).ToList();

                string lst = "";
                for (int i = 0; i < model.Count(); i++)
                {
                    if (i == 0)
                    {
                        lst = model[i];
                    }
                    else
                    {
                        lst = lst + ";" + model[i];
                    }
                }
                vm.ListSource = source;
                vm.VacID = (int)Session["VacID"];
                vm.SelectedUsernames = lst;
            }
            
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]

        public ActionResult BulkCreate(NotificationVM vm)
        {
            ViewBag.ProcessResult = true;
            ViewBag.ErrorMessage = "";

            if (ModelState.IsValid)
            {

                if (vm.ListSource == "Applicants")
                {
                    //check for vacancy ID
                    if (vm.VacID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Select the vacancy and the applicants to send notifications";
                        return View(vm);
                    }

                    if (vm.SelectedUsernames == null)
                    {
                        //ViewBag.ProcessResult = false;
                        //ViewBag.ErrorMessage = "No selected applicants to send notifications were found. Please select applicants to continue";
                        return View(vm);
                    }
                }

                if (vm.ListSource == "Interviewees")
                {
                    //check for vacancy ID
                    if (vm.InterviewID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Select the interview and the scheduled interviewees to send notifications";
                        return View(vm);
                    }

                    if (vm.SelectedUsernames == null)
                    {
                        //ViewBag.ProcessResult = false;
                        //ViewBag.ErrorMessage = "No selected applicants to send notifications were found. Please select applicants to continue";
                        return View(vm);
                    }
                }

                if (vm.ListSource == "Interviewers")
                {
                    //check for vacancy ID
                    if (vm.InterviewID == 0)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "Select the interview and the selected interviewers to send notifications";
                        return View(vm);
                    }

                    if (vm.SelectedUsernames == null)
                    {
                        //ViewBag.ProcessResult = false;
                        //ViewBag.ErrorMessage = "No selected applicants to send notifications were found. Please select applicants to continue";
                        return View(vm);
                    }
                }


                if (vm.ListSource == "Internal Users")
                {

                    if (vm.SelectedUsernames == null)
                    {
                        ViewBag.ProcessResult = false;
                        ViewBag.ErrorMessage = "No selected users to send notifications were found!";
                        return View(vm);
                    }
                }


                if (vm.Message == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "You cannot send notifications without a message. Please add a message to continue";
                    return View(vm);
                }

                int sentNotices = 0;
                if (vm.ListSource == "Applicants")
                {
                    sentNotices = CreateNotification(vm.MessageType, vm.Message, vm.SelectedUsernames, vm.Subject, vm.VacID);
                }
                else if (vm.ListSource == "Interviewees" || vm.ListSource == "Interviewers")
                {
                    sentNotices = CreateNotification(vm.MessageType, vm.Message, vm.SelectedUsernames, vm.Subject, vm.InterviewID);
                }
                else if (vm.ListSource == "Internal Users")
                {
                    sentNotices = CreateNotification(vm.MessageType, vm.Message, vm.SelectedUsernames, vm.Subject);
                }
                
                ViewBag.ProcessResult = true;
                ViewBag.ErrorMessage = sentNotices.ToString() + " notifications were created";

                
                /*
                if (vm.SelectedCandidateID == null)
                {
                    ViewBag.ProcessResult = false;
                    ViewBag.ErrorMessage = "No selected candidates found";
                    return View(vm);
                }

                //Get list of candidates
                List<int> slist = ORSDataProvider.StringToIntList(vm.SelectedCandidateID, ',');

                for (int i = 0; i < slist.Count(); i++)
                {
                    var userName = ORSDataProvider.GetCandidateUserName(slist[i]);
                    Notification n = new Notification
                    {
                        LinkID = vm.LinkID,
                        Message = vm.Message,
                        MessageType = vm.MessageType,
                        NotificationDate = vm.NotificationDate,
                        ReadStatus = vm.ReadStatus,
                        Subject = vm.Subject,
                        Username = userName,
                        CreateDate = DateTime.Now,
                        CreatedBy = SecurityDataProvider.GetCurrentUserName(),
                        Status = "Active"
                    };

                    db.Notifications.Add(n);
                    db.SaveChanges();
                }

                */


            }
            else
            {
                ViewBag.ProcessResult = false;
                ViewBag.ErrorMessage = "There were validation errors";
            }
            return View(vm);
        }

        /// <summary>
        /// for sending out notifications by email
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>



        #endregion Details


        #region Helper Functions

        public void SendNotifications(NotificationVM vm)
        {
            if ((bool)SecurityDataProvider.EmailOn())
            {
                string email = vm.Email;
                var user = UserManager.FindByEmailAsync(email);
                string messageBody = String.Format("TYPE:NOTIFYMSG1:{0}HREF:<a href=#></a>MSG2:{1}URL:{2}", vm.MessageType, vm.Message, vm.Url);
                //"TYPE:RESETMSG1:Please reset your password by clicking the following link HREF: <a href=" + @"\" + callbackUrl + @"\" + ">Reset Password Link</a>MSG2:Or copy and paste the link in your browser URL:" + callbackUrl
                UserManager.SendEmailAsync((user.Id).ToString(), vm.Subject, messageBody);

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
        public static int CreateNotification(string messageType, string message, string userList, int linkID = 0)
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
                    db.SaveChanges();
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

                    
                }
            }

            return sentNotices;
        }

        public static int CreateNotification(string messageType, string message, string userList, string subject, int linkID = 0)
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
                    db.SaveChanges();
                    sentNotices++;
                }
                catch
                {
                    continue;
                }
            }

            return sentNotices;   
        }

        public static int CreateNotification(string messageType, string message, string userList, string subject, string url, int linkID = 0)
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
                    db.SaveChanges();
                    sentNotices++;
                }
                catch
                {
                    continue;
                }
            }
            return sentNotices;
        }

        /*
        public static int CreateNotification(string messageType, string message, string userList, string subject, string url, int linkID)
        {
            BORDBEntities db = new BORDBEntities();
            int sentNotices = 0;

            List<string> ulist = ORSDataProvider.StringToStringList(userList, ';');
            for (int i = 0; i < ulist.Count(); i++)
            {
                var username = ulist[i];
                Notification n = new Notification
                {
                    UserID = ORSDataProvider.GetUserID(username),
                    Message = message,
                    MessageType = messageType,
                    NotificationDate = DateTime.Now,
                    ReadStatus = false,
                    Subject = subject,
                    Username = username,
                    CreateDate = DateTime.Now,
                    CreatedBy = SecurityDataProvider.GetCurrentUserName(),
                    Url = url,
                    LinkID = linkID
                };

                try
                {
                    db.Notifications.Add(n);
                    db.SaveChanges();
                    sentNotices++;
                }
                catch
                {
                    continue;
                }
            }
            return sentNotices;
        }
        */
        #endregion Helper Functions

    }
}
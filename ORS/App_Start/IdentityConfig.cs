using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using ORS.Models;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;


namespace ORS
{
    public class EmailService : IIdentityMessageService
    {
        /*
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your email service here to send an email.
            return Task.FromResult(0);
        }
        */

        public Task SendAsync(IdentityMessage message)
        {
            return SendMail(message);
        }

        /*
        private Task configSendGridasync(IdentityMessage message)
        {
            var myMessage = new SendGridMessage();
            myMessage.AddTo(message.Destination);
            myMessage.From = new System.Net.Mail.MailAddress(
                                "Joe@contoso.com", "Joe S.");
            myMessage.Subject = message.Subject;
            myMessage.Text = message.Body;
            myMessage.Html = message.Body;

            var credentials = new NetworkCredential(
                       ConfigurationManager.AppSettings["MailerAddress"],
                       ConfigurationManager.AppSettings["MailerPwd"]
                       );

            // Create a Web transport for sending email.
            var transportWeb = new Web(credentials);

            // Send the email.
            if (transportWeb != null)
            {
                return transportWeb.DeliverAsync(myMessage);
            }
            else
            {
                return Task.FromResult(0);
            }
        }
        */
        private Task SendMail(IdentityMessage message)
        {

            string msg1, href1, msg2, url2;
            string text = "", html = "";
            String str = message.Body;

            String[] separator = { "TYPE:", "MSG1:", "HREF:", "MSG2:", "URL:" };
            Int32 count = 10;
            String[] strlist = str.Split(separator, count, StringSplitOptions.None);
            //the first key-value pair denotes the type of message
            if (strlist[1] == "RESET") //if the message is for resetting password
            {
                msg1 = strlist[2];
                href1 = strlist[3];
                msg2 = strlist[4];
                url2 = strlist[5];



                #region formatter
                text = string.Format("{0}: {1}", message.Subject, msg1 + href1 + msg2);

                html = message.Subject + ": " + msg1 + href1 + "<br/>" + msg2;
                html += HttpUtility.HtmlEncode(url2);
                #endregion
            }

            if (strlist[1] == "NOTIFY") //if the message is for resetting password
            {
                msg1 = strlist[2];
                href1 = strlist[3];
                msg2 = strlist[4];
                url2 = strlist[5];



                #region formatter
                text = string.Format("{0}: {1}", message.Subject, msg1 + msg2);

                html = message.Subject + ": " + msg1 + "<br/>" + msg2;
                //html += HttpUtility.HtmlEncode(url2);
                #endregion
            }



            using (MailMessage msg = new MailMessage())
            {
                msg.From = new MailAddress(ConfigurationManager.AppSettings["MailerAddress"]);
                msg.To.Add(new MailAddress(message.Destination));
                msg.Subject = message.Subject;
                msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(text, null, MediaTypeNames.Text.Plain));
                msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(html, null, MediaTypeNames.Text.Html));

                SmtpClient smtpClient = new SmtpClient(ConfigurationManager.AppSettings["SMTPHost"], Convert.ToInt32(25));
                NetworkCredential credentials = new NetworkCredential(ConfigurationManager.AppSettings["MailerAddress"], ConfigurationManager.AppSettings["MailerPwd"]);
                smtpClient.Credentials = credentials;
                smtpClient.EnableSsl = false;
                smtpClient.Send(msg);
            }

            return Task.FromResult(0);
        }

       

    }


    public class SmsService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your SMS service here to send a text message.
            return Task.FromResult(0);
        }
    }

    // Configure the application user manager used in this application. UserManager is defined in ASP.NET Identity and is used by the application.
    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
        {
            var manager = new ApplicationUserManager(new UserStore<ApplicationUser>(context.Get<ApplicationDbContext>()));
            // Configure validation logic for usernames
            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            // Configure validation logic for passwords
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = ORS.Models.SecurityDataProvider.GetPwdMinLength(),
                RequireNonLetterOrDigit = true,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
            };

            // Register two factor authentication providers. This application uses Phone and Emails as a step of receiving a code for verifying the user
            // You can write your own provider and plug it in here.
            manager.RegisterTwoFactorProvider("Phone Code", new PhoneNumberTokenProvider<ApplicationUser>
            {
                MessageFormat = "Your security code is {0}"
            });
            manager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is {0}"
            });

            // Configure user lockout defaults
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = ORS.Models.SecurityDataProvider.GetPwdMaxLoginAttempts();

            manager.EmailService = new EmailService();
            manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }
            return manager;
        }
    }

    public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
    {
        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager) :
            base(userManager, authenticationManager) { }

        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
        {
            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
        {
            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
        }
    }
}
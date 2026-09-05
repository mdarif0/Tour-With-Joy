using System;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using TourWithJoy.Models;
using TourWithJoy.Models.ViewModels;

namespace TourWithJoy.Controllers
{
    public class AccountController : Controller
    {
        TourWithJoyContext db = new TourWithJoyContext();

        // GET: Register
        public ActionResult Register()
        {
            return View(new User());         
        }


        // POST: Register
        [HttpPost]
        public ActionResult Register(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var existingUser = db.Users.FirstOrDefault(u => u.Email == user.Email);

            if (existingUser != null)
            {
                ViewBag.Error = "Email already registered!";
                return View(user);
            }

            user.Password = HashPassword(user.Password);

            user.Role = "User";
            db.Users.Add(user);
            db.SaveChanges();

            return RedirectToAction("Index","Account");
        }


        // GET: Login (empty for now)
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Index(string email, string password, bool RememberMe = false)
        {
            // Hash entered password
            string hashedPassword = HashPassword(password);

            // Check user in database
            var user = db.Users.FirstOrDefault(u =>
                u.Email == email && u.Password == hashedPassword);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            // Create session
            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["UserEmail"] = user.Email;
            Session["UserRole"] = user.Role;

            // here remember me is added 
            if (RememberMe)
            {
                HttpCookie cookie = new HttpCookie("TourWithJoyAuth");
                cookie["UserId"] = user.UserId.ToString();
                cookie["UserName"] = user.FullName;
                cookie["UserEmail"] = user.Email;
                cookie["UserRole"] = user.Role;
                cookie.Expires = DateTime.Now.AddDays(7);

                Response.Cookies.Add(cookie);
            }

            // Redirect to Home
            if (user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }

        // LOGOUT
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            if (Request.Cookies["TourWithJoyAuth"] != null)
            {
                HttpCookie cookie = new HttpCookie("TourWithJoyAuth");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

            return RedirectToAction("Index", "Account");
        }

        // here the code is addedd for forget password 
        // GET: Forgot Password
        public ActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        // POST: Forgot Password
        [HttpPost]
        public ActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = db.Users.FirstOrDefault(u => u.Email == model.Email);

            // Always show the same message, whether or not the email exists
            // (prevents attackers from checking which emails are registered)
            if (user != null)
            {
                string token = Guid.NewGuid().ToString("N");
                user.ResetToken = token;
                user.ResetTokenExpiry = DateTime.Now.AddHours(1);
                db.SaveChanges();

                string resetLink = ConfigurationManager.AppSettings["SiteBaseUrl"]
                    + Url.Action("ResetPassword", "Account", new { token = token });

                string subject = "Reset your Tour With Joy password";
                string body = "<p>Hello " + user.FullName + ",</p>"
                    + "<p>Click the link below to reset your password. This link expires in 1 hour.</p>"
                    + "<p><a href='" + resetLink + "'>Reset Password</a></p>"
                    + "<p>If you didn't request this, you can ignore this email.</p>";

                SendEmail(user.Email, subject, body);
            }

            ViewBag.Message = "If that email exists in our system, a reset link has been sent.";
            return View("ForgotPasswordConfirmation");
        }

        // GET: Reset Password
        public ActionResult ResetPassword(string token)
        {
            var user = db.Users.FirstOrDefault(u => u.ResetToken == token
                && u.ResetTokenExpiry > DateTime.Now);

            if (user == null)
            {
                TempData["Error"] = "This reset link is invalid or has expired.";
                return RedirectToAction("Index");
            }

            var model = new ResetPasswordViewModel { Token = token };
            return View(model);
        }

        // POST: Reset Password
        [HttpPost]
        public ActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = db.Users.FirstOrDefault(u => u.ResetToken == model.Token
                && u.ResetTokenExpiry > DateTime.Now);

            if (user == null)
            {
                TempData["Error"] = "This reset link is invalid or has expired.";
                return RedirectToAction("Index");
            }

            user.Password = HashPassword(model.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;
            db.SaveChanges();

            TempData["Success"] = "Password reset successful! Please log in.";
            return RedirectToAction("Index");
        }

        // Helper: send email via Gmail SMTP
        private void SendEmail(string toEmail, string subject, string body)
        {
            string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
            string smtpPass = ConfigurationManager.AppSettings["SmtpPass"];
            string fromEmail = ConfigurationManager.AppSettings["SmtpFrom"];

            using (var client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587))
            {
                client.EnableSsl = true;
                client.Credentials = new System.Net.NetworkCredential(smtpUser, smtpPass);

                var mail = new System.Net.Mail.MailMessage();
                mail.From = new System.Net.Mail.MailAddress(fromEmail, "Tour With Joy");
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                client.Send(mail);
            }
        }

        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                var builder = new System.Text.StringBuilder();

                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }


    }

}

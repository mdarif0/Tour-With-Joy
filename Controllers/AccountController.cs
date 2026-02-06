using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using TourWithJoy.Models;
using System.Web;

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

            // this is line is to distroy the session and cookies both so i commented it 
            //if (Request.Cookies["TourWithJoyAuth"] != null)
            //{
            //    HttpCookie cookie = new HttpCookie("TourWithJoyAuth");
            //    cookie.Expires = DateTime.Now.AddDays(-1);
            //    Response.Cookies.Add(cookie);
            //}

            return RedirectToAction("Index", "Account");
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

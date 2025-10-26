using Microsoft.AspNetCore.Mvc;
using MediCare.Models;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;

namespace MediCare.Controllers
{
    public class AccountController : Controller
    {
        private readonly MediCareContext _context;

        public AccountController(MediCareContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User model, string ConfirmPassword)
        {
            if (ModelState.IsValid)
            {
                // 1️⃣ Check if username already exists
                if (_context.Users.Any(u => u.Username.ToUpper() == model.Username.ToUpper()))
                {
                    ModelState.AddModelError("Username", "Username already exists.");
                    return View(model);
                }

                // 2️⃣ Check if passwords match
                if (model.Passwordhash != ConfirmPassword)
                {
                    ModelState.AddModelError("Passwordhash", "Passwords do not match.");
                    return View(model);
                }

                // 3️⃣ Hash and save user
                model.Passwordhash = ComputeSha256Hash(model.Passwordhash);
                model.Createdat = DateTime.Now;
                model.Role = "Patient"; // default role

                _context.Users.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Registration successful! Please log in.";
                return RedirectToAction("Login");
            }

            // If validation fails, return view with errors
            return View(model);
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }
        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both username and password.";
                return View();
            }

            string hash = ComputeSha256Hash(password);

            var user = _context.Users
                .FirstOrDefault(u => u.Username.ToUpper() == username.ToUpper()
                                  && u.Passwordhash == hash);

            if (user != null)
            {
                //Save the logged-in user ID in session
                HttpContext.Session.SetInt32("Userid", user.Userid);
                HttpContext.Session.SetString("UserRole", user.Role);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim(ClaimTypes.NameIdentifier, user.Userid.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Role-based redirection
                return user.Role switch
                {
                    "Admin" => RedirectToAction("Index", "Admin"),
                    "Doctor" => RedirectToAction("Index", "Doctors"),
                    "Patient" => RedirectToAction("Index", "Patients"),
                    _ => RedirectToAction("Index", "Home")
                };
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        // GET: /Account/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // GET: /Account/EditAccount
        [HttpGet]
        public IActionResult EditAccount()
        {
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null)
            {
                TempData["Error"] = "User not logged in.";
                return RedirectToAction("Login");
            }

            var user = _context.Users.Find(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Login");
            }

            ViewBag.UserRole = user.Role;

            // Do not pass password hash to the view
            return View(user);
        }

        // POST: /Account/EditAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAccount(
             int userid,
             string email,
             string? phone,
             string? oldPassword,
             string? newPassword,
             string? confirmPassword
         )
        {
            var user = _context.Users.Find(userid);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Login");
            }

            bool isChanged = false;

            // Update password if provided
            if (!string.IsNullOrEmpty(newPassword) || !string.IsNullOrEmpty(confirmPassword))
            {
                // Check old password
                if (string.IsNullOrEmpty(oldPassword) || ComputeSha256Hash(oldPassword) != user.Passwordhash)
                {
                    ModelState.AddModelError("oldPassword", "Old password is incorrect.");
                    return View(user);
                }

                // Check new password confirmation
                if (newPassword != confirmPassword)
                {
                    ModelState.AddModelError("confirmPassword", "New password and confirmation do not match.");
                    return View(user);
                }

                // Check if new password is same as old password
                if (ComputeSha256Hash(newPassword) == user.Passwordhash)
                {
                    ModelState.AddModelError("newPassword", "New password cannot be the same as the old password.");
                    return View(user);
                }

                // Password is changed
                user.Passwordhash = ComputeSha256Hash(newPassword);
                isChanged = true;
            }
            // Update other fields
            if (user.Email != email)
            {
                user.Email = email;
                isChanged = true;
            }

            if (user.Phone != phone)
            {
                user.Phone = phone;
                isChanged = true;
            }

            if (isChanged)
            {
                _context.SaveChanges();
                TempData["Success"] = "Account updated successfully!";
            }
            else
            {
                TempData["Info"] = "No changes have been made.";
            }

            return RedirectToAction("EditAccount");
        }

    }
}

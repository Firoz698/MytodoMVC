using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Models;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUserApiService _userApi;

        public AuthController(IUserApiService userApi)
        {
            _userApi = userApi;
        }

        // ======================
        // REGISTER
        // ======================
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var success = await _userApi.RegisterAsync(dto);

            if (!success)
            {
                ModelState.AddModelError("", "Registration failed");
                return View(dto);
            }

            return RedirectToAction("Login");
        }

        // ======================
        // LOGIN
        // ======================
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            //if (!ModelState.IsValid)
            //    return View(dto);

            var result = await _userApi.LoginAsync(dto);

            if (result == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(dto);
            }

            HttpContext.Session.SetString("JWT", result.Token);
            HttpContext.Session.SetString("UserName", result.FullName);

            return RedirectToAction("Index", "Home");
        }

        // ======================
        // FORGOT PASSWORD
        // ======================
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var success = await _userApi.ForgotPasswordAsync(dto);

            //if (!success)
            //{
            //    ModelState.AddModelError("", "Email not found");
            //    return View(dto);
            //}

            ViewBag.Message = "Password reset link has been sent to your email.";
            return View();
        }

        // ======================
        // RESET PASSWORD (GET)
        // ======================
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return BadRequest("Invalid password reset token");

            return View(new ResetPasswordDto
            {
                ResetToken = token
            });
        }

        // ======================
        // RESET PASSWORD (POST)
        // ======================
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var success = await _userApi.ResetPasswordAsync(dto);

            if (!success)
            {
                ModelState.AddModelError("", "Password reset failed");
                return View(dto);
            }

            TempData["Success"] = "Password reset successful. Please login.";
            return RedirectToAction("Login");
        }

        // ======================
        // LOGOUT
        // ======================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

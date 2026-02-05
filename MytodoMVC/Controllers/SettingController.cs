using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Models;
using MytodoMVC.Models.DTO;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class SettingController : Controller
    {
        private readonly IUserApiService _userService;

        public SettingController(IUserApiService userService)
        {
            _userService = userService;
        }

        // GET: Setting/Index
        public IActionResult Index()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Setting/ChangePassword
        public IActionResult ChangePassword()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // POST: Setting/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var result = await _userService.ChangePasswordAsync(dto, token);
            if (result)
            {
                TempData["Success"] = "Password changed successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Failed to change password!";
            return View(dto);
        }
    }
}

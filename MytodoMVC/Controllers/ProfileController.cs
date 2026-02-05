using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Models;
using MytodoMVC.Models.DTO;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IUserApiService _userService;

        public ProfileController(IUserApiService userService)
        {
            _userService = userService;
        }

        // GET: Profile/Index
        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = await _userService.GetCurrentUserAsync(token);
            if (user == null)
            {
                TempData["Error"] = "User not found!";
                return RedirectToAction("Login", "Auth");
            }

            return View(user);
        }

        // GET: Profile/Edit
        public async Task<IActionResult> Edit()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = await _userService.GetCurrentUserAsync(token);
            if (user == null)
            {
                TempData["Error"] = "User not found!";
                return RedirectToAction("Login", "Auth");
            }

            var model = new UpdateProfileDto
            {
                FullName = user.FullName,
                Email = user.Email
            };

            return View(model);
        }

        // POST: Profile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProfileDto dto)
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

            var result = await _userService.UpdateProfileAsync(dto, token);
            if (result)
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Failed to update profile!";
            return View(dto);
        }
    }
}

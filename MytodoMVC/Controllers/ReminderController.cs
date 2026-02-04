using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class ReminderController : Controller
    {
        private readonly IreminderApiServices _userApi;

        public ReminderController(IreminderApiServices userApi)
        {
            _userApi = userApi;
        }

        // Pending Reminders
        public async Task<IActionResult> Index()
        {
            var reminders = await _userApi.GetPendingRemindersAsync();
            return View(reminders);
        }

        // Create Reminder (Form)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int todoId, DateTime reminderTime)
        {
            var reminder = await _userApi.CreateReminderAsync(todoId, reminderTime);

            if (reminder == null)
            {
                ModelState.AddModelError("", "Failed to create reminder");
                return View();
            }

            TempData["Success"] = "Reminder created successfully";
            return RedirectToAction("Index");
        }

        // Mark Sent
        [HttpPost]
        public async Task<IActionResult> MarkSent(int id)
        {
            var success = await _userApi.MarkReminderSentAsync(id);
            if (!success)
            {
                TempData["Error"] = "Failed to mark reminder as sent";
            }

            return RedirectToAction("Index");
        }
    }
}

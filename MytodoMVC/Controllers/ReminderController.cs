using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class ReminderController : Controller
    {
        private readonly IreminderApiServices _reminderService;

        public ReminderController(IreminderApiServices reminderService)
        {
            _reminderService = reminderService;
        }

        // GET: Reminder/Index
        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var reminders = await _reminderService.GetPendingRemindersAsync();
            return View(reminders);
        }

        // POST: Reminder/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int todoId, DateTime reminderTime)
        {
            var result = await _reminderService.CreateReminderAsync(todoId, reminderTime);

            if (result != null)
            {
                TempData["Success"] = "Reminder created successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to create reminder.";
            }

            return RedirectToAction("Index", "Todo");
        }

        // POST: Reminder/MarkSent/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkSent(int id)
        {
            var result = await _reminderService.MarkReminderSentAsync(id);

            if (result)
            {
                TempData["Success"] = "Reminder marked as sent!";
            }
            else
            {
                TempData["Error"] = "Failed to update reminder.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
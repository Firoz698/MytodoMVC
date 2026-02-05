using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Models;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class TodoController : Controller
    {
        private readonly ItodoApiServices _todoService;
        private readonly IreminderApiServices _reminderService;

        public TodoController(ItodoApiServices todoService, IreminderApiServices reminderService)
        {
            _todoService = todoService;
            _reminderService = reminderService;
        }

        // GET: Todo/Index (Dashboard)
        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var todos = await _todoService.GetTodosAsync();
            return View(todos);
        }

        // GET: Todo/Create
        public IActionResult Create()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // POST: Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTodoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var result = await _todoService.CreateTodoAsync(dto);
            if (result != null)
            {
                TempData["Success"] = "Task created successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Failed to create task.";
            return View(dto);
        }

        // GET: Todo/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            var updateDto = new UpdateTodoDto
            {
                //Title = todo.Title,
                //Description = todo.Description,
                //IsCompleted = todo.IsCompleted,
                //DueDate = todo.DueDate
            };

            return View(updateDto);
        }

        // POST: Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateTodoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var result = await _todoService.UpdateTodoAsync(id, dto);
            if (result)
            {
                TempData["Success"] = "Task updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Failed to update task.";
            return View(dto);
        }

        // POST: Todo/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _todoService.DeleteTodoAsync(id);
            if (result)
            {
                TempData["Success"] = "Task deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete task.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Todo/MyTasks
        public async Task<IActionResult> MyTasks()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var todos = await _todoService.GetTodosAsync();
            return View(todos);
        }
    }
}
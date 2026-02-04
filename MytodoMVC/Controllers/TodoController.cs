using Microsoft.AspNetCore.Mvc;
using MytodoMVC.Models;
using MytodoMVC.Service.Interface;

namespace MytodoMVC.Controllers
{
    public class TodoController : Controller
    {
        private readonly ItodoApiServices _userApi;

        public TodoController(ItodoApiServices userApi)
        {
            _userApi = userApi;
        }

        // ======================
        // LIST ALL TODOS
        // ======================
        public async Task<IActionResult> Index()
        {
            var todos = await _userApi.GetTodosAsync();
            return View(todos);
        }

        // ======================
        // CREATE TODO
        // ======================
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var todo = await _userApi.CreateTodoAsync(dto);
            if (todo == null)
            {
                ModelState.AddModelError("", "Failed to create Todo");
                return View(dto);
            }

            TempData["Success"] = "Todo created successfully";
            return RedirectToAction("Index");
        }

        // ======================
        // EDIT TODO
        // ======================
        public async Task<IActionResult> Edit(int id)
        {
            var todo = await _userApi.GetTodoByIdAsync(id);
            if (todo == null) return NotFound();

            var dto = new UpdateTodoDto
            {
                Title = todo.Title,
                Description = todo.Description
            };

            ViewBag.TodoId = todo.Id;
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateTodoDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var success = await _userApi.UpdateTodoAsync(id, dto);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to update Todo");
                return View(dto);
            }

            TempData["Success"] = "Todo updated successfully";
            return RedirectToAction("Index");
        }

        // ======================
        // DELETE TODO
        // ======================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _userApi.DeleteTodoAsync(id);
            if (!success) TempData["Error"] = "Failed to delete Todo";

            return RedirectToAction("Index");
        }
    }
}

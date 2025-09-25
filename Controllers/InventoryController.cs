using InventoryManagement.Dto;
using InventoryManagement.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        private bool IsLoggedIn() => HttpContext.Session.GetString("User") != null;

        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            try
            {
                var items = await _service.GetAllAsync();
                return View(items);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Index: {ex.Message}");
                TempData["ErrorMessage"] = "Unable to load inventory at this time.";
                return View(Enumerable.Empty<InventoryItemDto>());
            }
        }

        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(InventoryItemDto dto)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields correctly.";
                return View(dto);
            }

            try
            {
                await _service.AddAsync(dto);
                TempData["SuccessMessage"] = "Inventory item added successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to add inventory item.";
                return View(dto);
            }
        }


        public async Task<IActionResult> Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            try
            {
                var dto = await _service.GetByIdAsync(id);
                return dto == null ? NotFound() : View(dto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Edit GET: {ex.Message}");
                TempData["ErrorMessage"] = "Unable to load item for editing.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(InventoryItemDto dto)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _service.UpdateAsync(dto);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Edit POST: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to update inventory item.";
                return View(dto);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            try
            {
                var dto = await _service.GetByIdAsync(id);
                return dto == null ? NotFound() : View(dto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Delete GET: {ex.Message}");
                TempData["ErrorMessage"] = "Unable to load item for deletion.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            try
            {
                await _service.DeleteAsync(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteConfirmed: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to delete inventory item.";
                return RedirectToAction("Index");
            }
        }
    }
}

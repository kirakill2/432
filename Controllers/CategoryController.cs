using Exam5.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;


namespace Exam5.Controllers;

public class CategoryController : Controller
{
    private readonly AppDbContext _context;

    private readonly CategoryService _service;

    public CategoryController(AppDbContext context, CategoryService service)
    {
        _context = context;
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int number = 1)
    {
        // Показуємо по дві категорії на сторінці
        var result = await _service.GetPage(number < 1 || number > int.MaxValue / 2 ? 1 : number, 2);
        if (result.Page > Math.Max(1, result.TotalPages))
            return RedirectToAction(nameof(Index), new { number = Math.Max(1, result.TotalPages) });

        return View(result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CategoryEntity>>> GetPage(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 2)
    {
        // Перевіряємо номер сторінки та кількість записів
        if (!ModelState.IsValid || page < 1 || pageSize < 1 || pageSize > 100
            || (long)(page - 1) * pageSize > int.MaxValue)
            return BadRequest("Вкажіть сторінку від 1 і розмір від 1 до 100. Перевірте діапазон записів.");

        return Ok(await _service.GetPage(page, pageSize));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? name)
    {
        // Перевіряємо назву перед додаванням
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 255)
        {
            TempData["Message"] = "Введіть назву від 1 до 255 символів.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Add(new CategoryEntity { Name = name.Trim() });
        await _context.SaveChangesAsync();
        TempData["Message"] = "Категорію додано.";
        var count = await _context.Categories.CountAsync();
        return RedirectToAction(nameof(Index), new { number = (int)Math.Ceiling(count / 2.0) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int number = 1)
    {
        // Шукаємо категорію за її номером
        var category = await _context.Categories.FindAsync(id);

        // Можливо, її вже видалили
        if (category == null)
        {
            TempData["Message"] = "Категорію не знайдено.";
            return RedirectToAction(nameof(Index), new { number });
        }

        // Видаляємо категорію і зберігаємо зміни
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Категорію видалено.";
        return RedirectToAction(nameof(Index), new { number });
    }
}

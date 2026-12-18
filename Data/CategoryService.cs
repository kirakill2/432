using Microsoft.EntityFrameworkCore;

namespace Exam5.Data;

public class CategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CategoryEntity>> GetPage(int page, int pageSize)
    {
        // Рахуємо всі категорії
        var count = await _context.Categories.CountAsync();

        // Пропускаємо попередні записи і беремо потрібну кількість
        var items = await _context.Categories
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<CategoryEntity>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = count
        };
    }
}

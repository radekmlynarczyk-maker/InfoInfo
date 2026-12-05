
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfoInfo.Models;
using InfoInfo.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "admin, author")]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CATEGORIES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Categories
            .AsNoTracking()
            .ToListAsync());
    }

    // GET: CATEGORIES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CategoryId == id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // GET: CATEGORIES/Create
    [Authorize(Roles = "admin")]
    public IActionResult Create()
    {
        return View(new Category());
    }

    // POST: CATEGORIES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize(Roles = "admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Icon,Active,Display")] Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        category.Name = category.Name.Trim();

        if (await CategoryNameExistsAsync(category.Name))
        {
            ModelState.AddModelError(
                nameof(Category.Name),
                "Kategoria o takiej nazwie już istnieje.");
            return View(category);
        }

        _context.Add(category);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: CATEGORIES/Edit/5
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }
        return View(category);
    }

    // POST: CATEGORIES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize(Roles = "admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("CategoryId,Name,Description,Icon,Active,Display")] Category category)
    {
        if (id != category.CategoryId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        category.Name = category.Name.Trim();

        if (await CategoryNameExistsAsync(
            category.Name,
            category.CategoryId))
        {
            ModelState.AddModelError(
                nameof(Category.Name),
                "Kategoria o takiej nazwie już istnieje.");
            return View(category);
        }

        try
        {
            _context.Update(category);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await CategoryExistsAsync(category.CategoryId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: CATEGORIES/Delete/5
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CategoryId == id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: CATEGORIES/Delete/5
    [Authorize(Roles = "admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        try
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty,
                "Nie można usunąć kategorii, ponieważ są do niej przypisane teksty.");
            return View("Delete", category);
        }
    }

    private async Task<bool> CategoryExistsAsync(int id)
    {
        return await _context.Categories.AnyAsync(c => c.CategoryId == id);
    }

    private async Task<bool> CategoryNameExistsAsync(
        string name,
        int? excludedId = null)
    {
        return await _context.Categories.AnyAsync(c => c.Name == name &&
            (!excludedId.HasValue || c.CategoryId != excludedId.Value));
    }
}

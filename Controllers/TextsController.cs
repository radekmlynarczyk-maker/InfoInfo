
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfoInfo.Models;
using InfoInfo.Data;
using InfoInfo.Models.ViewModels;

public class TextsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TextsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TEXTS
    public async Task<IActionResult> Index(int PageNumber = 1)
    {
        // numer strony mniejszy niż 1 (np. ?PageNumber=0) dałby ujemne Skip
        if (PageNumber < 1)
        {
            PageNumber = 1;
        }

        TextIndexViewModel textIndexViewModel = new()
        {
            TextList = new()
        };

        textIndexViewModel.TextList.TextCount = _context.Texts
            .Where(t => t.Active == true)
            .Count();

        textIndexViewModel.TextList.PageNumber = PageNumber;

        textIndexViewModel.Texts = await _context.Texts
            .Include(t => t.Category)
            .Include(t => t.Author)
            .Where(t => t.Active == true)
            .OrderByDescending(t => t.AddedDate)
            .Skip((PageNumber - 1) * textIndexViewModel.TextList.PageSize)
            .Take(textIndexViewModel.TextList.PageSize)
            .ToListAsync();

        return View(textIndexViewModel);
    }

    // GET: TEXTS/List
    public async Task<IActionResult> List()
    {
        var applicationDbContext = _context.Texts
            .Include(t => t.Category)
            .Include(t => t.Author);
        return View(await applicationDbContext.ToListAsync());
    }

    // GET: TEXTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var text = await _context.Texts
            .Include(t => t.Category)
            .Include(t => t.Author)
            .FirstOrDefaultAsync(m => m.TextId == id);
        if (text == null)
        {
            return NotFound();
        }

        return View(text);
    }

    // GET: TEXTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TEXTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Summary,Keywords,Content,Graphic,Active,AddedDate,CategoryId,UserId")] Text text)
    {
        if (ModelState.IsValid)
        {
            _context.Add(text);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(text);
    }

    // GET: TEXTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var text = await _context.Texts.FindAsync(id);
        if (text == null)
        {
            return NotFound();
        }
        return View(text);
    }

    // POST: TEXTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("TextId,Title,Summary,Keywords,Content,Graphic,Active,AddedDate,CategoryId,UserId")] Text text)
    {
        if (id != text.TextId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(text);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TextExists(text.TextId))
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
        return View(text);
    }

    // GET: TEXTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var text = await _context.Texts
            .Include(t => t.Category)
            .Include(t => t.Author)
            .FirstOrDefaultAsync(m => m.TextId == id);
        if (text == null)
        {
            return NotFound();
        }

        return View(text);
    }

    // POST: TEXTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var text = await _context.Texts.FindAsync(id);
        if (text != null)
        {
            _context.Texts.Remove(text);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TextExists(int? id)
    {
        return _context.Texts.Any(e => e.TextId == id);
    }
}

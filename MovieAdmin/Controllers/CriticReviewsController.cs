using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieAdmin.Models;

[Authorize(Roles = "Administrator, Critic")]
public class CriticReviewsController : Controller
{
    private readonly MovieAdminContext _context;

    public CriticReviewsController(MovieAdminContext context)
    {
        _context = context;
    }

    // GET: CriticReviews/Index
    public async Task<IActionResult> Index()
    {
        return View(await _context.CriticReview
            .Include(r => r.Movie)
            .Include(r => r.Creator)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync());
    }

    // GET: CriticReviews/Create
    [Authorize(Roles = "Critic")]
    public IActionResult Create()
    {
        ViewData["MovieId"] = new SelectList(_context.Movie.OrderBy(m => m.Title), "Id", "Title");
        return View();
    }

    // POST: CriticReviews/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Critic")]
    public async Task<IActionResult> Create([Bind("MovieId,Description,Rating,IsPublished")] CriticReview criticReview)
    {
        if (ModelState.IsValid)
        {
            // the logged in user is the creator
            criticReview.CreatedBy = GetUserId();
            criticReview.CreatedDate = DateTime.Now;

            _context.Add(criticReview);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["MovieId"] = new SelectList(_context.Movie.OrderBy(m => m.Title), "Id", "Title", criticReview.MovieId);
        return View(criticReview);
    }

    // GET: CriticReviews/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var criticReview = await _context.CriticReview.FindAsync(id);
        if (criticReview == null)
        {
            return NotFound();
        }

        // critics can only edit their own reviews
        if (!CanChange(criticReview))
        {
            return Forbid();
        }

        ViewData["MovieId"] = new SelectList(_context.Movie.OrderBy(m => m.Title), "Id", "Title", criticReview.MovieId);
        return View(criticReview);
    }

    // POST: CriticReviews/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MovieId,Description,Rating,IsPublished")] CriticReview criticReview)
    {
        if (id != criticReview.Id)
        {
            return NotFound();
        }

        var existing = await _context.CriticReview.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!CanChange(existing))
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            // only copy the fields the form is allowed to change
            existing.MovieId = criticReview.MovieId;
            existing.Description = criticReview.Description;
            existing.Rating = criticReview.Rating;
            existing.IsPublished = criticReview.IsPublished;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["MovieId"] = new SelectList(_context.Movie.OrderBy(m => m.Title), "Id", "Title", criticReview.MovieId);
        return View(criticReview);
    }

    // GET: CriticReviews/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var criticReview = await _context.CriticReview
            .Include(r => r.Movie)
            .Include(r => r.Creator)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (criticReview == null)
        {
            return NotFound();
        }

        if (!CanChange(criticReview))
        {
            return Forbid();
        }

        return View(criticReview);
    }

    // POST: CriticReviews/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var criticReview = await _context.CriticReview.FindAsync(id);
        if (criticReview != null)
        {
            if (!CanChange(criticReview))
            {
                return Forbid();
            }
            _context.CriticReview.Remove(criticReview);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // same id that UserSnapshotService saves on login
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue("sub")
               ?? string.Empty;
    }

    // admins can change any review, critics only their own
    private bool CanChange(CriticReview criticReview)
    {
        return User.IsInRole("Administrator") || criticReview.CreatedBy == GetUserId();
    }
}

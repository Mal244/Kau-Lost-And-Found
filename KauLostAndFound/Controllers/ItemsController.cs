using KauLostAndFound.Data;
using KauLostAndFound.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KauLostAndFound.Controllers;

public class ItemsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Items.OrderByDescending(item => item.DateFound).ToListAsync());

    public IActionResult SearchForm() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ShowSearchFormResult(string? SearchBook)
    {
        var term = SearchBook?.Trim() ?? "";
        var results = await db.Items.Where(item => item.Name.Contains(term) || item.Location.Contains(term))
            .OrderByDescending(item => item.DateFound).ToListAsync();
        return View("Index", results);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Location,DateFound")] Item item)
    {
        if (!ModelState.IsValid) return View(item);
        db.Items.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id) => await ShowItem(id);
    public async Task<IActionResult> Edit(int id) => await ShowItem(id);
    public async Task<IActionResult> Delete(int id) => await ShowItem(id);

    private async Task<IActionResult> ShowItem(int id)
    {
        var item = await db.Items.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Location,DateFound")] Item changes)
    {
        var item = await db.Items.FindAsync(id);
        if (item is null) return NotFound();
        if (!ModelState.IsValid)
        {
            changes.Id = id;
            return View(changes);
        }
        item.Name = changes.Name;
        item.Location = changes.Location;
        item.DateFound = changes.DateFound;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Items.FindAsync(id);
        if (item is null) return NotFound();
        db.Items.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

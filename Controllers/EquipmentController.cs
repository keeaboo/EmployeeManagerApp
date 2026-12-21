using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController : Controller
{
    private readonly ApplicationDbContext _context;

    // ApplicationDbContext is injected by the built-in DI container
    // (registered with AddDbContext in Program.cs).
    public EquipmentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Equipment
    public async Task<IActionResult> Index()
    {
        var items = await _context.Equipment
            .AsNoTracking()
            .OrderBy(e => e.ItemName)
            .ToListAsync();

        return View(items);
    }

    // GET: /Equipment/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Equipment/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (!ModelState.IsValid)
        {
            return View(equipment);
        }

        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{equipment.ItemName}\" was added.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Equipment/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment is null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    // POST: /Equipment/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
    {
        if (id != equipment.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(equipment);
        }

        try
        {
            _context.Update(equipment);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // The row was deleted by someone else while this form was open.
            if (!await _context.Equipment.AnyAsync(e => e.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        TempData["SuccessMessage"] = $"\"{equipment.ItemName}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Equipment/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var equipment = await _context.Equipment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment is null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    // POST: /Equipment/Delete/5
    // A different C# method name is needed because Delete(int) already exists
    // with the same signature; ActionName keeps the URL as /Equipment/Delete/5.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // Only the id is bound here, so this fails when it is missing or not a number.
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment is not null)
        {
            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"\"{equipment.ItemName}\" was deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}

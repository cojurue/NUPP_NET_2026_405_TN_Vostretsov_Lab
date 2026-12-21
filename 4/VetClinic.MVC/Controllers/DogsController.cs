using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure;
using VetClinic.Infrastructure.Models;

namespace VetClinic.MVC.Controllers;

public class DogsController : Controller
{
    private readonly VetClinicContext _context;

    public DogsController(VetClinicContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Dogs.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var dog = await _context.Dogs.FirstOrDefaultAsync(m => m.Id == id);
        if (dog is null)
            return NotFound();

        return View(dog);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Age,WeightKg,Breed,IsVaccinated,TrainingLevel")] DogModel dog)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dog);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var dog = await _context.Dogs.FindAsync(id);
        if (dog is null)
            return NotFound();

        return View(dog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ExternalId,Name,Age,WeightKg,Breed,IsVaccinated,TrainingLevel")] DogModel dog)
    {
        if (id != dog.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(dog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dog);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var dog = await _context.Dogs.FirstOrDefaultAsync(m => m.Id == id);
        if (dog is null)
            return NotFound();

        return View(dog);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dog = await _context.Dogs.FindAsync(id);
        if (dog is not null)
        {
            _context.Dogs.Remove(dog);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

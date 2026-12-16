using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LagoonZonesController : Controller
    {
        private readonly AppDbContext _context;

        public LagoonZonesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: LagoonZones
        public async Task<IActionResult> Index()
        {
            return View(await _context.LagoonZones.ToListAsync());
        }

        // GET: LagoonZones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lagoonZone = await _context.LagoonZones
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lagoonZone == null)
            {
                return NotFound();
            }

            return View(lagoonZone);
        }

        // GET: LagoonZones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LagoonZones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description")] LagoonZone lagoonZone)
        {
            if (await _context.LagoonZones.AnyAsync(z => z.Name == lagoonZone.Name && z.Id != lagoonZone.Id))
            {
                ModelState.AddModelError("Name", "That zone already exists.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(lagoonZone);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(lagoonZone);
        }

        // GET: LagoonZones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lagoonZone = await _context.LagoonZones.FindAsync(id);
            if (lagoonZone == null)
            {
                return NotFound();
            }
            return View(lagoonZone);
        }

        // POST: LagoonZones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] LagoonZone lagoonZone)
        {
            if (id != lagoonZone.Id)
            {
                return NotFound();
            }

            if (await _context.LagoonZones.AnyAsync(z => z.Name == lagoonZone.Name && z.Id != lagoonZone.Id))
            {
                ModelState.AddModelError("Name", "That zone already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lagoonZone);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LagoonZoneExists(lagoonZone.Id))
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
            return View(lagoonZone);
        }

        // GET: LagoonZones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lagoonZone = await _context.LagoonZones
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lagoonZone == null)
            {
                return NotFound();
            }

            return View(lagoonZone);
        }

        // POST: LagoonZones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lagoonZone = await _context.LagoonZones.FindAsync(id);
            if (lagoonZone != null)
            {
                _context.LagoonZones.Remove(lagoonZone);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LagoonZoneExists(int id)
        {
            return _context.LagoonZones.Any(e => e.Id == id);
        }
    }
}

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
    public class MeetupLocationsController : Controller
    {
        private readonly AppDbContext _context;

        public MeetupLocationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: MeetupLocations
        public async Task<IActionResult> Index()
        {
            return View(await _context.MeetupLocations.ToListAsync());
        }

        // GET: MeetupLocations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meetupLocation = await _context.MeetupLocations
                .FirstOrDefaultAsync(m => m.Id == id);
            if (meetupLocation == null)
            {
                return NotFound();
            }

            return View(meetupLocation);
        }

        // GET: MeetupLocations/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MeetupLocations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] MeetupLocation meetupLocation)
        {
            if (await _context.MeetupLocations.AnyAsync(m => m.Name == meetupLocation.Name && m.Id != meetupLocation.Id))
            {
                ModelState.AddModelError("Name", "That meetup location already exists.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(meetupLocation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(meetupLocation);
        }

        // GET: MeetupLocations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meetupLocation = await _context.MeetupLocations.FindAsync(id);
            if (meetupLocation == null)
            {
                return NotFound();
            }
            return View(meetupLocation);
        }

        // POST: MeetupLocations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] MeetupLocation meetupLocation)
        {
            if (id != meetupLocation.Id)
            {
                return NotFound();
            }

            if (await _context.MeetupLocations.AnyAsync(m => m.Name == meetupLocation.Name && m.Id != meetupLocation.Id))
            {
                ModelState.AddModelError("Name", "That meetup location already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(meetupLocation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MeetupLocationExists(meetupLocation.Id))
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
            return View(meetupLocation);
        }

        // GET: MeetupLocations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meetupLocation = await _context.MeetupLocations
                .FirstOrDefaultAsync(m => m.Id == id);
            if (meetupLocation == null)
            {
                return NotFound();
            }

            return View(meetupLocation);
        }

        // POST: MeetupLocations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var meetupLocation = await _context.MeetupLocations.FindAsync(id);
            if (meetupLocation != null)
            {
                _context.MeetupLocations.Remove(meetupLocation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MeetupLocationExists(int id)
        {
            return _context.MeetupLocations.Any(e => e.Id == id);
        }
    }
}

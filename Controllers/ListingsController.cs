using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class ListingsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env; //gives the _env.Webrootpath

        // (FR-LM-5) only these image types, at most 5 MB each, at most 5 photos
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxPhotoBytes = 5 * 1024 * 1024;
        private const int MaxPhotos = 5;

        public ListingsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Listings
        // GET: Listings
        public async Task<IActionResult> Index()
        {
            var now = DateTime.UtcNow;
            var query = _context.Listings.Include(l => l.Category).Include(l => l.Photos).AsQueryable();

            // Buyers and sellers only see active listings here
            if (!User.IsInRole("Admin"))
            {
                query = query.Where(l => l.ExpiresAt == null || l.ExpiresAt > now);
            }

            return View(await query.OrderByDescending(l => l.PostedAt).ToListAsync());
        }

        // GET: Listings/Mine
        // Only the listings that the logged-in user posted
        [Authorize]
        public async Task<IActionResult> Mine()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var myListings = await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.Photos)
                .Where(l => l.SellerId == userId)
                .OrderByDescending(l => l.PostedAt) // newest first
                .ToListAsync();

            ViewData["Heading"] = "My listings";
            return View("Index", myListings); // reuse the Index page
        }

        // GET: Listings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listing = await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.MeetupLocation)
                .Include(l => l.Photos)
                .Include(l => l.Seller)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (listing == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewData["IsSaved"] = userId != null && await _context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ListingId == listing.Id);

            var offers = new List<Offer>();
            if (userId != null)
            {
                var query = _context.Offers.Where(o => o.ListingId == listing.Id);

                // Buyers only get their own offers; the seller and admins get all
                if (!User.IsInRole("Admin") && listing.SellerId != userId)
                {
                    var name = await _context.Users.Where(u => u.Id == userId)
                        .Select(u => u.FullName).FirstOrDefaultAsync() ?? "";
                    if (name.Length > 50) name = name[..50];
                    query = query.Where(o => o.BuyerName == name);
                }

                offers = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
            }
            ViewData["Offers"] = offers;

            return View(listing);
        }

        // GET: Listings/Create
        [Authorize(Roles = "Seller,Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            ViewData["MeetupLocationId"] = new SelectList(_context.MeetupLocations, "Id", "Name");
            return View();
        }

        // POST: Listings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Price,Condition,ItemType,Status,CategoryId,MeetupLocationId,CourseSubject")] Listing listing, List<IFormFile>? photos)
        {
            ValidatePhotos(photos); //checks the photos if they are valid
            if (ModelState.IsValid)
            {
                _context.Add(listing);
                listing.PostedAt = DateTime.UtcNow;
                listing.SellerId = User.FindFirstValue(ClaimTypes.NameIdentifier); // the logged-in user is the seller
                listing.ExpiresAt = listing.PostedAt.AddDays(Listing.ActiveDays(listing.ItemType)); // 3 or 60 days
                await SavePhotosAsync(listing, photos); //savs and adds the photo before the SaveChangesAsync so it can be saved in the database
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", listing.CategoryId);
            ViewData["MeetupLocationId"] = new SelectList(_context.MeetupLocations, "Id", "Name", listing.MeetupLocationId);
            return View(listing);
        }

        // GET: Listings/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listing = await _context.Listings
                .Include(l => l.Photos)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (listing == null)
            {
                return NotFound();
            }
            if (!CanManage(listing))
            {
                return Forbid(); // forbid, not your listing - access denied
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", listing.CategoryId);
            ViewData["MeetupLocationId"] = new SelectList(_context.MeetupLocations, "Id", "Name", listing.MeetupLocationId);
            return View(listing);
        }

        // POST: Listings/Edit/5
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Price,Condition,ItemType,Status,CategoryId,MeetupLocationId,CourseSubject")] Listing listing, List<IFormFile>? photos)
        {
            if (id != listing.Id)
            {
                return NotFound();
            }
            // Get the real owner and posted date from the database 
            var original = await _context.Listings
                .Where(l => l.Id == id)
                .Select(l => new { l.SellerId, l.PostedAt, l.ExpiresAt })
                .FirstOrDefaultAsync();
            if (original == null)
            {
                return NotFound();
            }
            listing.SellerId = original.SellerId;
            listing.PostedAt = original.PostedAt;
            listing.ExpiresAt = original.ExpiresAt;

            if (!CanManage(listing))
            {
                return Forbid(); // not your listing again, access denied
            }

            var existingPhotos = await _context.ListingPhotos.CountAsync(p => p.ListingId == id);
            ValidatePhotos(photos, existingPhotos);

            if (ModelState.IsValid)
            {
                try
                {
                    await SavePhotosAsync(listing, photos);
                    _context.Update(listing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ListingExists(listing.Id))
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", listing.CategoryId);
            ViewData["MeetupLocationId"] = new SelectList(_context.MeetupLocations, "Id", "Name", listing.MeetupLocationId);
            return View(listing);
        }

        // GET: Listings/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listing = await _context.Listings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (listing == null)
            {
                return NotFound();
            }
            if (!CanManage(listing))
            {
                return Forbid();
            }

            return View(listing);
        }

        // POST: Listings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var listing = await _context.Listings
                .Include(l => l.Photos)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (listing != null)
            {
                if (!CanManage(listing))
                {
                    return Forbid();
                }
                // Delete the photo files too, not just the database rows
                foreach (var photo in listing.Photos)
                {
                    DeletePhotoFile(photo.FilePath);
                }
                _context.Listings.Remove(listing);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: Listings/DeletePhoto/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var photo = await _context.ListingPhotos
                .Include(p => p.Listing) // load the listing too, to check the owner
                .FirstOrDefaultAsync(p => p.Id == id);
            if (photo == null)
            {
                return NotFound();
            }

            if (photo.Listing == null || !CanManage(photo.Listing))
            {
                return Forbid();
            }

            DeletePhotoFile(photo.FilePath);
            _context.ListingPhotos.Remove(photo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Edit), new { id = photo.ListingId });
        }

        // POST: Listings/Renew/5
        // Starts a new active period: 3 or 60 days from now
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Renew(int id)
        {
            var listing = await _context.Listings.FindAsync(id);
            if (listing == null)
            {
                return NotFound();
            }

            if (!CanManage(listing))
            {
                return Forbid(); // only the owner or an admin can renew
            }

            listing.ExpiresAt = DateTime.UtcNow.AddDays(Listing.ActiveDays(listing.ItemType));
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Mine));
        }

        // True if the logged-in user posted this listing, or is an admin
        private bool CanManage(Listing listing)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return User.IsInRole("Admin") || (userId != null && listing.SellerId == userId);
        }


        // Deletes the image file from wwwroot/uploads, if it is there
        private void DeletePhotoFile(string filePath)
        {
            var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        // FR-LM-5: check each photo's type and size before saving anything
        private void ValidatePhotos(List<IFormFile>? photos, int existingCount = 0) //iformfile includes filename, length and content
        {
            if (photos == null) return;

            if (existingCount + photos.Count > MaxPhotos)
                ModelState.AddModelError("photos", $"You can upload up to {MaxPhotos} photos.");

            foreach (var photo in photos)
            {
                var extension = Path.GetExtension(photo.FileName).ToLowerInvariant(); //lowercase the type of file ".JPG" -> ".jpg"
                if (!AllowedExtensions.Contains(extension))
                    ModelState.AddModelError("photos", $"{photo.FileName} is not a JPG, PNG or WEBP image.");
                else if (photo.Length > MaxPhotoBytes)
                    ModelState.AddModelError("photos", $"{photo.FileName} is bigger than 5 MB.");
            }
        }

        // save each photo in wwwroot/uploads with a new random name (FR-LM-1)
        private async Task SavePhotosAsync(Listing listing, List<IFormFile>? photos) 
        {
            if (photos == null) return; // no img, return

            var folder = Path.Combine(_env.WebRootPath, "uploads"); //connects folder
            Directory.CreateDirectory(folder);

            foreach (var photo in photos)
            {
                var extension = Path.GetExtension(photo.FileName).ToLowerInvariant(); //lowercase the type of file ".JPG" -> ".jpg"
                var fileName = $"{Guid.NewGuid()}{extension}"; // makes a random name for the imgs

                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await photo.CopyToAsync(stream);

                listing.Photos.Add(new ListingPhoto { FilePath = $"/uploads/{fileName}" });
            }
        }

        private bool ListingExists(int id)
        {
            return _context.Listings.Any(e => e.Id == id);
        }
    }
}

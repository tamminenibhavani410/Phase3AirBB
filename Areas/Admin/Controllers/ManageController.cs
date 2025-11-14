using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AirBB.Models;

namespace AirBB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ManageController : Controller
    {
        private readonly ResidenceContext _context;
        public ManageController(ResidenceContext context) => _context = context;

        public IActionResult Index() => RedirectToAction(nameof(Residence));

        // -----------------------
        // LOCATION (Add + List + Edit + Delete)
        // -----------------------
        [HttpGet]
        public IActionResult Location()
        {
            ViewBag.Locations = _context.Locations.OrderBy(l => l.Name).ToList();
            return View("Location", new Location());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LocationCreate(Location model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please fix the error");
                ViewBag.Locations = _context.Locations.OrderBy(l => l.Name).ToList();
                return View("Location", model);
            }

            _context.Locations.Add(model);
            _context.SaveChanges();
            TempData["Message"] = "Location added";
            return RedirectToAction(nameof(Location));
        }

        // GET kept for backwards compatibility if you want a separate edit page
        [HttpGet]
        public IActionResult LocationEdit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Location));
            var loc = _context.Locations.Find(id);
            if (loc == null) return NotFound();
            return View("LocationEdit", loc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LocationEdit(Location model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please fix the error");
                ViewBag.Locations = _context.Locations.OrderBy(l => l.Name).ToList();
                return View("Location", model); // return to tabbed page with errors
            }

            _context.Locations.Update(model);
            _context.SaveChanges();
            TempData["Message"] = "Location updated";
            return RedirectToAction(nameof(Location));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LocationDelete(string id)
        {
            var loc = _context.Locations.Find(id);
            if (loc != null)
            {
                _context.Locations.Remove(loc);
                _context.SaveChanges();
                TempData["Message"] = "Location deleted";
            }
            return RedirectToAction(nameof(Location));
        }

        // JSON endpoint for inline edit (returns camelCase keys for JS)
        [HttpGet]
        public IActionResult GetLocation(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var loc = _context.Locations.AsNoTracking().FirstOrDefault(l => l.LocationID.ToString() == id);
            if (loc == null) return NotFound();
            return Json(new { locationID = loc.LocationID, name = loc.Name });
        }

        // -----------------------
        // RESIDENCE (Add + List + Edit + Delete)
        // -----------------------
        [HttpGet]
        public IActionResult Residence()
        {
            ViewBag.Residences = _context.Residences.Include(r => r.Location).OrderBy(r => r.Name).ToList();
            ViewBag.Locations = _context.Locations.OrderBy(l => l.Name).ToList();
            ViewBag.Owners = _context.Clients.Where(c => c.UserType.ToLower() == "owner").OrderBy(c => c.Name).ToList();
            return View("Residence", new Residence());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResidenceCreate(Residence model)
        {
            PopulateResidenceSelectLists();

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please fix the error");
                return View("Residence", model);
            }

            _context.Residences.Add(model);
            _context.SaveChanges();
            TempData["Message"] = "Residence added";
            return RedirectToAction(nameof(Residence));
        }

        [HttpGet]
        public IActionResult ResidenceEdit(string id)
        {
            var res = _context.Residences.Include(r => r.Location).FirstOrDefault(r => r.ResidenceID.ToString() == id);
            if (res == null) return NotFound();
            PopulateResidenceSelectLists();
            return View("ResidenceEdit", res);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResidenceEdit(Residence model)
        {
            PopulateResidenceSelectLists();
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please fix the error");
                return View("Residence", model);
            }

            _context.Residences.Update(model);
            _context.SaveChanges();
            TempData["Message"] = "Residence updated";
            return RedirectToAction(nameof(Residence));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResidenceDelete(int id)
        {
            var res = _context.Residences.Find(id);
            if (res != null)
            {
                _context.Residences.Remove(res);
                _context.SaveChanges();
                TempData["Message"] = "Residence deleted";
            }
            return RedirectToAction(nameof(Residence));
        }

        // -----------------------
        // USERS / CLIENTS (Add + List + Edit + Delete)
        // -----------------------
        [HttpGet]
        public IActionResult User()
        {
            ViewBag.Users = _context.Clients.OrderBy(c => c.Name).ToList();
            return View("User", new Client());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserCreate(Client model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please fix the error");
                ViewBag.Users = _context.Clients.OrderBy(c => c.Name).ToList();
                return View("User", model);
            }

            _context.Clients.Add(model);
            _context.SaveChanges();
            TempData["Message"] = "User added";
            return RedirectToAction(nameof(User));
        }

        [HttpGet]
        public IActionResult UserEdit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(User));
            var user = _context.Clients.Find(id);
            if (user == null) return NotFound();
            return View("UserEdit", user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserEdit(Client model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please fix the error");
                return View("User", model);
            }

            _context.Clients.Update(model);
            _context.SaveChanges();
            TempData["Message"] = "User updated";
            return RedirectToAction(nameof(User));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserDelete(string id)
        {
            var user = _context.Clients.Find(id);
            if (user != null)
            {
                _context.Clients.Remove(user);
                _context.SaveChanges();
                TempData["Message"] = "User deleted";
            }
            return RedirectToAction(nameof(User));
        }

        // Remote validation endpoint for OwnerId (used by [Remote] on model)
        [AcceptVerbs("Get", "Post")]
        public IActionResult VerifyOwner(string ownerID)
        {
            if (string.IsNullOrWhiteSpace(ownerID)) return Json(false);

            var ok = _context.Clients.Any(c => c.ClientID.ToString() == ownerID && (c.UserType ?? "").ToLower() == "owner");
            return Json(ok);
        }

        // -----------------------
        // helpers
        // -----------------------
        private void PopulateResidenceSelectLists()
        {
            ViewBag.Locations = _context.Locations.OrderBy(l => l.Name).ToList();
            ViewBag.Owners = _context.Clients.Where(c => c.UserType.ToLower() == "owner").OrderBy(c => c.Name).ToList();
        }
    }
}
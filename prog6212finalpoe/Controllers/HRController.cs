using Microsoft.AspNetCore.Mvc;
using prog6212finalpoe.Models;
using prog6212finalpoe.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace prog6212finalpoe.Controllers
{
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HRController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HR/ClaimReport
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> ClaimReport()
        {
            // Get all approved claims for reporting purposes
            var approvedClaims = await _context.Claims
                .Where(c => c.ApprovalStatus == "Approved")
                .ToListAsync();

            // Calculate total amount for each claim
            foreach (var claim in approvedClaims)
            {
                claim.TotalAmount = claim.GetTotalAmount();
            }

            return View(approvedClaims);
        }

        // POST: HR/GenerateInvoice/5
        [Authorize(Roles = "HR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateInvoice(int id)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.Id == id);

            if (claim == null)
            {
                return NotFound();
            }

            // For now, just display the claim details as a mock invoice
            return View("Invoice", claim); // Redirect to an Invoice view
        }

        // GET: HR/ManageLecturerData
        [Authorize(Roles = "HR")]
        public IActionResult ManageLecturerData()
        {
            // HR can view/edit lecturer data based on the Claims model
            var lecturers = _context.Claims
                .GroupBy(c => new { c.LecturerID, c.FirstName, c.LastName })
                .Select(g => new
                {
                    g.Key.LecturerID,
                    g.Key.FirstName,
                    g.Key.LastName
                })
                .ToList();

            return View(lecturers);
        }

        // POST: HR/UpdateLecturerData
        [Authorize(Roles = "HR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLecturerData(string lecturerId, string firstName, string lastName)
        {
            // Update the lecturer details based on the given input
            var lecturerClaims = await _context.Claims
                .Where(c => c.LecturerID == lecturerId)
                .ToListAsync();

            if (lecturerClaims.Any())
            {
                foreach (var claim in lecturerClaims)
                {
                    claim.FirstName = firstName;
                    claim.LastName = lastName;
                    _context.Claims.Update(claim);
                }

                await _context.SaveChangesAsync();
                TempData["Message"] = "Lecturer data updated successfully.";
            }
            else
            {
                TempData["Message"] = "Lecturer not found.";
            }

            return RedirectToAction(nameof(ManageLecturerData));
        }
    }
}

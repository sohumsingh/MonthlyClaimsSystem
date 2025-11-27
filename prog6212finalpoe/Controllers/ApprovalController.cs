using Microsoft.AspNetCore.Mvc;
using prog6212finalpoe.Models;
using prog6212finalpoe.Data;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace prog6212finalpoe.Controllers
{
    public class ApprovalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprovalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Approval/Review/5
        public async Task<IActionResult> Review(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                return NotFound(); // Return NotFound if claim does not exist
            }

            // Allow viewing approved/rejected claims but prevent editing
            if (claim.ApprovalStatus == "Approved" || claim.ApprovalStatus == "Rejected")
            {
                TempData["Message"] = "This claim has already been processed.";
                ViewBag.CanEdit = false;  // Optionally, flag for controlling button visibility in the view
            }
            else
            {
                ViewBag.CanEdit = true; // Flag to allow editing if not approved/rejected
            }

            return View(claim);
        }

        // POST: Approval/ApproveConfirmed/5
        [Authorize(Roles = "Programme Coordinator,Academic Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveConfirmed(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                return NotFound(); // Return NotFound if claim does not exist
            }

            // Validate claim data before approval
            if (claim.HoursWorked <= 0 || claim.RatePerHour <= 0)
            {
                ModelState.AddModelError("", "Invalid claim data. Hours worked or rate per hour cannot be negative or zero.");
                return View("Review", claim); // Return to the review page with error message
            }

            claim.ApprovalStatus = "Approved"; // Change status to Approved
            claim.ApprovedBy = User.Identity.Name; // Set the approver
            await _context.SaveChangesAsync(); // Save changes

            TempData["Message"] = "Claim approved successfully.";
            return RedirectToAction("Index", "Claims"); // Redirect to Claims index
        }

        // POST: Approval/RejectConfirmed/5
        [Authorize(Roles = "Programme Coordinator,Academic Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectConfirmed(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                return NotFound(); // Return NotFound if claim does not exist
            }

            // Reject the claim and record the approver's identity
            claim.ApprovalStatus = "Rejected"; // Change status to Rejected
            claim.ApprovedBy = User.Identity.Name; // Set the approver
            await _context.SaveChangesAsync(); // Save changes

            TempData["Message"] = "Claim rejected successfully.";
            return RedirectToAction("Index", "Claims"); // Redirect to Claims index
        }
    }
}

using prog6212finalpoe.Data;
using prog6212finalpoe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

public class ClaimsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ClaimsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // GET: Claims
    [Authorize(Roles = "Programme Coordinator,Academic Manager")]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Claims.ToListAsync());
    }

    // GET: Claims/Create
    [Authorize(Roles = "Lecturer")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Claims/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Lecturer")]
    public async Task<IActionResult> Create(Claims claims, IFormFile? documentFile)
    {
        if (ModelState.IsValid)
        {
            if (documentFile != null)
            {
                var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
                var maxFileSize = 5 * 1024 * 1024; // 5 MB limit

                var extension = Path.GetExtension(documentFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension) || documentFile.Length > maxFileSize)
                {
                    ModelState.AddModelError("DocumentPath", "File type not supported or file size exceeds 5 MB.");
                    return View(claims);
                }

                var uploads = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                {
                    Directory.CreateDirectory(uploads);
                }

                var filePath = Path.Combine(uploads, documentFile.FileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await documentFile.CopyToAsync(fileStream);
                }

                claims.DocumentPath = filePath; // Save full file path in DB
            }
            else
            {
                claims.DocumentPath = null; // No file uploaded
            }

            claims.TotalAmount = claims.GetTotalAmount(); // Auto-calculate total amount

            _context.Add(claims);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Claim successfully submitted.";
            return RedirectToAction(nameof(Index));
        }
        return View(claims);
    }

    // GET: Claims/StatusOverview
    [Authorize(Roles = "Lecturer,Programme Coordinator,Academic Manager,HR")]
    public async Task<IActionResult> StatusOverview()
    {
        var claims = await _context.Claims.ToListAsync();
        return View(claims);
    }
}

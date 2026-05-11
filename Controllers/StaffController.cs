using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    [Authorize(Roles = "Staff")]
    public class StaffController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public StaffController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Counts for dashboard cards
            ViewBag.CourseCount = await _context.Courses.CountAsync();
            ViewBag.BatchCount = await _context.Batches.CountAsync();
            ViewBag.CandidateCount = await _context.Candidates.CountAsync();
            ViewBag.FacultyCount = await _context.Faculties.CountAsync();

            // Recent candidates (last 5)
            var recentCandidates = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .OrderByDescending(c => c.Id)
                .Take(5)
                .ToListAsync();
            ViewBag.RecentCandidates = recentCandidates;

            return View();
        }

        // View all candidates
        public async Task<IActionResult> Candidates()
        {
            var candidates = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .ToListAsync();
            return View(candidates);
        }

        // View candidate details
        public async Task<IActionResult> CandidateDetails(int? id)
        {
            if (id == null) return NotFound();

            var candidate = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (candidate == null) return NotFound();

            return View(candidate);
        }
    }
}
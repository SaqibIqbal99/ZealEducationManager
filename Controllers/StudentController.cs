using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentController(ZealEducationManagerIdentityDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Student/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var candidate = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .FirstOrDefaultAsync(c => c.Email == user.Email);

            if (candidate == null)
            {
                return View(new StudentDashboardViewModel
                {
                    Candidate = null,
                    Results = new List<ExamResult>(),
                    Attendances = new List<Attendance>(),
                    Payments = new List<Payment>(),
                    Fines = new List<Fine>()
                });
            }

            var results = await _context.ExamResults
                .Include(r => r.Exam)
                .ThenInclude(e => e.Course)
                .Where(r => r.CandidateId == candidate.Id)
                .OrderByDescending(r => r.ResultDate)
                .ToListAsync();

            var attendances = await _context.Attendances
                .Where(a => a.CandidateId == candidate.Id)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            var payments = await _context.Payments
                .Where(p => p.CandidateId == candidate.Id)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            var fines = await _context.Fines
                .Where(f => f.CandidateId == candidate.Id)
                .OrderByDescending(f => f.FineDate)
                .ToListAsync();

            var viewModel = new StudentDashboardViewModel
            {
                Candidate = candidate,
                Results = results,
                Attendances = attendances,
                Payments = payments,
                Fines = fines
            };

            return View(viewModel);
        }
    }

    // ViewModel for Student Dashboard
    public class StudentDashboardViewModel
    {
        public Candidate? Candidate { get; set; }
        public List<ExamResult> Results { get; set; } = new();
        public List<Attendance> Attendances { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
        public List<Fine> Fines { get; set; } = new();

        // Statistics
        public decimal TotalPaid => Payments.Sum(p => p.NetPaidAmount);
        public int TotalPresent => Attendances.Count(a => a.Status == "Present");
        public int TotalAbsent => Attendances.Count(a => a.Status == "Absent");
        public int AttendancePercentage => Attendances.Any() ? (TotalPresent * 100) / Attendances.Count() : 0;
        public int TotalPassed => Results.Count(r => r.Status == "Pass");
        public int TotalFailed => Results.Count(r => r.Status == "Fail");
    }
}
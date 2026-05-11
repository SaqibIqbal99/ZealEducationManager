using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;  
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public AdminController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Counts
            ViewBag.CourseCount = await _context.Courses.CountAsync();
            ViewBag.BatchCount = await _context.Batches.CountAsync();
            ViewBag.CandidateCount = await _context.Candidates.CountAsync();
            ViewBag.FacultyCount = await _context.Faculties.CountAsync();
            ViewBag.PaymentCount = await _context.Payments.CountAsync();
            ViewBag.EnquiryCount = await _context.Enquiries.CountAsync();
            ViewBag.ExamCount = await _context.Exams.CountAsync();

            // Total Revenue
            var allPayments = await _context.Payments.ToListAsync();
            ViewBag.TotalRevenue = allPayments.Sum(p => p.NetPaidAmount);

            // Recent Enquiries
            var recentEnquiries = await _context.Enquiries
                .OrderByDescending(e => e.EnquiryDate)
                .Take(5)
                .ToListAsync();
            ViewBag.RecentEnquiries = recentEnquiries;

            // Recent Payments
            var recentPayments = await _context.Payments
                .Include(p => p.Candidate)
                .OrderByDescending(p => p.PaymentDate)
                .Take(5)
                .ToListAsync();
            ViewBag.RecentPayments = recentPayments;

            ViewBag.PendingEnquiries = await _context.Enquiries.CountAsync();

            return View();
        }
    }
}
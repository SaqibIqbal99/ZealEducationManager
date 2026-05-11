using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    [Authorize(Roles = "Admin, Staff")]
    public class ReportsController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public ReportsController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        // Dashboard / Home
        public IActionResult Index()
        {
            ViewBag.CourseCount = _context.Courses.Count();
            ViewBag.BatchCount = _context.Batches.Count();
            ViewBag.CandidateCount = _context.Candidates.Count();
            ViewBag.FacultyCount = _context.Faculties.Count();
            ViewBag.EnquiryCount = _context.Enquiries.Count();
            ViewBag.ExamCount = _context.Exams.Count();
            return View();
        }

        // Candidates by Batch
        public async Task<IActionResult> CandidatesByBatch()
        {
            var candidates = await _context.Candidates
                .Include(c => c.Batch)
                .Include(c => c.Course)
                .OrderBy(c => c.Batch.BatchName)
                .ToListAsync();
            return View(candidates);
        }

        // Candidates by Course
        public async Task<IActionResult> CandidatesByCourse()
        {
            var candidates = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .OrderBy(c => c.Course.CourseName)
                .ToListAsync();
            return View(candidates);
        }

        // Batch wise summary
        public async Task<IActionResult> BatchSummary()
        {
            var batches = await _context.Batches
                .Include(b => b.Course)
                .Select(b => new
                {
                    Batch = b,
                    CandidateCount = _context.Candidates.Count(c => c.BatchId == b.Id)
                })
                .ToListAsync();

            return View(batches);
        }

        // GET: Reports/FeeSummary
        public async Task<IActionResult> FeeSummary()
        {
            var candidates = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .ToListAsync();

            var payments = await _context.Payments.ToListAsync();

            var feeSummaries = candidates.Select(c => new FeeSummary
            {
                CandidateId = c.Id,
                CandidateName = c.Name,
                CourseName = c.Course?.CourseName ?? "-",
                BatchName = c.Batch?.BatchName ?? "-",
                TotalFees = c.Course?.Fees ?? 0,
                TotalPaid = payments.Where(p => p.CandidateId == c.Id).Sum(p => p.NetPaidAmount),
                TotalDiscountGiven = payments.Where(p => p.CandidateId == c.Id).Sum(p => p.DiscountAmount),
                Outstanding = (c.Course?.Fees ?? 0) - payments.Where(p => p.CandidateId == c.Id).Sum(p => p.NetPaidAmount)
            }).ToList();

            return View(feeSummaries);
        }

        // GET: Reports/FineSummary
        public async Task<IActionResult> FineSummary()
        {
            var fines = await _context.Fines
                .Include(f => f.Candidate)
                .ThenInclude(c => c.Course)
                .OrderByDescending(f => f.FineDate)
                .ToListAsync();

            return View(fines);
        }

        // GET: Reports/AttendanceSummary
        public async Task<IActionResult> AttendanceSummary()
        {
            var attendances = await _context.Attendances
                .Include(a => a.Candidate)
                .ThenInclude(c => c.Course)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return View(attendances);
        }

        // GET: Reports/CandidateAttendanceList
        public async Task<IActionResult> CandidateAttendanceList()
        {
            var candidates = await _context.Candidates
                .Include(c => c.Course)
                .Include(c => c.Batch)
                .ToListAsync();
            return View(candidates);
        }

        // GET: Reports/CandidateAttendanceDetails/5
        public async Task<IActionResult> CandidateAttendanceDetails(int id)
        {
            var attendances = await _context.Attendances
                .Include(a => a.Candidate)
                .Where(a => a.CandidateId == id)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            var candidate = await _context.Candidates.FindAsync(id);
            ViewBag.CandidateName = candidate?.Name ?? "Unknown";
            return View(attendances);
        }

        // GET: Reports/ExamResultSummary
        public async Task<IActionResult> ExamResultSummary()
        {
            var examResults = await _context.ExamResults
                .Include(er => er.Exam)
                .ThenInclude(e => e.Course)
                .Include(er => er.Candidate)
                .OrderByDescending(er => er.ResultDate)
                .ToListAsync();

            return View(examResults);
        }

        // GET: Reports/ExamResultByCandidate/5
        public async Task<IActionResult> ExamResultByCandidate(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null)
            {
                return NotFound();
            }

            var examResults = await _context.ExamResults
                .Include(er => er.Exam)
                .ThenInclude(e => e.Course)
                .Where(er => er.CandidateId == id)
                .OrderByDescending(er => er.ResultDate)
                .ToListAsync();

            ViewBag.CandidateName = candidate.Name;
            return View(examResults);
        }

        // GET: Reports/DiscountSummary
        public async Task<IActionResult> DiscountSummary()
        {
            var payments = await _context.Payments
                .Include(p => p.Candidate)
                .ThenInclude(c => c.Course)
                .Where(p => p.DiscountPercent > 0)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }

        // GET: Reports/BatchWiseTestReport
        public async Task<IActionResult> BatchWiseTestReport()
        {
            var batches = await _context.Batches
                .Include(b => b.Course)
                .ToListAsync();

            var examResults = await _context.ExamResults
                .Include(er => er.Exam)
                .Include(er => er.Candidate)
                .ThenInclude(c => c.Batch)
                .ToListAsync();

            var reportData = batches.Select(b => new
            {
                Batch = b,
                TotalStudents = _context.Candidates.Count(c => c.BatchId == b.Id),
                TotalExams = _context.Exams.Count(e => e.CourseId == b.CourseId),
                AvgPercentage = examResults
                    .Where(er => er.Candidate != null && er.Candidate.BatchId == b.Id && er.Exam != null && er.Exam.TotalMarks > 0)
                    .Select(er => (double)((er.ObtainedMarks / er.Exam.TotalMarks) * 100))
                    .DefaultIfEmpty() 
                    .Average(),
                PassCount = examResults.Count(er => er.Candidate != null && er.Candidate.BatchId == b.Id && er.Status == "Pass"),
                FailCount = examResults.Count(er => er.Candidate != null && er.Candidate.BatchId == b.Id && er.Status == "Fail")
            }).ToList();

            return View(reportData);
        }

        // GET: Reports/InstallmentSummary
        public async Task<IActionResult> InstallmentSummary()
        {
            var installments = await _context.Installments
                .Include(i => i.Candidate)
                .ThenInclude(c => c.Course)
                .OrderByDescending(i => i.StartDate)
                .ToListAsync();

            return View(installments);
        }

    }
}
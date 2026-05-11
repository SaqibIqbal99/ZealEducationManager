using Microsoft.AspNetCore.Mvc;
using ZealEducationManager.Services;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;
        private readonly IEmailService _emailService;

        public HomeController(ZealEducationManagerIdentityDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;  
        }

        public async Task<IActionResult> Index()
        {
            // Load courses for dropdown
            ViewBag.Courses = await _context.Courses.ToListAsync();

            ViewBag.CourseCount = await _context.Courses.CountAsync();
            ViewBag.BatchCount = await _context.Batches.CountAsync();
            ViewBag.CandidateCount = await _context.Candidates.CountAsync();
            ViewBag.FacultyCount = await _context.Faculties.CountAsync();
            ViewBag.ExamCount = await _context.Exams.CountAsync();
            ViewBag.EnquiryCount = await _context.Enquiries.CountAsync();
            ViewBag.PaymentCount = await _context.Payments.CountAsync();
            ViewBag.FineCount = await _context.Fines.CountAsync();
            ViewBag.AttendanceCount = await _context.Attendances.CountAsync();
            ViewBag.InstallmentCount = await _context.Installments.CountAsync();
            ViewBag.CertificateCount = await _context.Certificates.CountAsync();
            ViewBag.MaterialCount = await _context.Materials.CountAsync();
            ViewBag.CommentCount = await _context.Comments.CountAsync();

            return View();
        }

        // POST: Home/Contact - Save contact form data (NEW)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactForm contactForm)
        {
            if (ModelState.IsValid)
            {
                contactForm.SubmittedDate = DateTime.Now;
                contactForm.IsRead = false;
                contactForm.IsReplied = false;

                _context.ContactForms.Add(contactForm);
                await _context.SaveChangesAsync();

                
                await _emailService.SendContactNotificationAsync(contactForm.Name, contactForm.Email, contactForm.Message);
                

                TempData["Message"] = "Thank you! We'll contact you within 24 hours.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Please fill all fields correctly.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Home/Enquiry - Save form data (OLD - for backward compatibility)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enquiry(Enquiry enquiry)
        {
            ModelState.Remove("Course");

            if (ModelState.IsValid)
            {
                enquiry.EnquiryDate = DateTime.Now;
                _context.Enquiries.Add(enquiry);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Thank you! We'll contact you within 24 hours.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Please fill all fields correctly.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
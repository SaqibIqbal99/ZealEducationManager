using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ContactMessagesController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public ContactMessagesController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        // GET: ContactMessages
        public async Task<IActionResult> Index(string searchTerm, string statusFilter, DateTime? dateFrom, DateTime? dateTo)
        {
            var query = _context.ContactForms.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(m => m.Name.Contains(searchTerm) || m.Email.Contains(searchTerm));
                ViewBag.SearchTerm = searchTerm;
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                switch (statusFilter)
                {
                    case "new":
                        query = query.Where(m => !m.IsRead);
                        break;
                    case "pending":
                        query = query.Where(m => m.IsRead && !m.IsReplied);
                        break;
                    case "replied":
                        query = query.Where(m => m.IsReplied);
                        break;
                }
                ViewBag.StatusFilter = statusFilter;
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(m => m.SubmittedDate >= dateFrom.Value);
                ViewBag.DateFrom = dateFrom.Value.ToString("yyyy-MM-dd");
            }
            if (dateTo.HasValue)
            {
                query = query.Where(m => m.SubmittedDate <= dateTo.Value);
                ViewBag.DateTo = dateTo.Value.ToString("yyyy-MM-dd");
            }

            var messages = await query.OrderByDescending(m => m.SubmittedDate).ToListAsync();
            ViewBag.UnreadCount = await _context.ContactForms.CountAsync(m => !m.IsRead);

            return View(messages);
        }

        // GET: ContactMessages/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var message = await _context.ContactForms.FindAsync(id);
            if (message == null) return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }

        // POST: ContactMessages/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var message = await _context.ContactForms.FindAsync(id);
            if (message != null)
            {
                _context.ContactForms.Remove(message);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Message deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: ContactMessages/BulkDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDelete(int[] ids)
        {
            if (ids != null && ids.Length > 0)
            {
                var messages = await _context.ContactForms.Where(m => ids.Contains(m.Id)).ToListAsync();
                _context.ContactForms.RemoveRange(messages);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{messages.Count} messages deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: ContactMessages/MarkAsReplied/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsReplied(int id)
        {
            var message = await _context.ContactForms.FindAsync(id);
            if (message != null)
            {
                message.IsReplied = true;
                await _context.SaveChangesAsync();
                return Ok(new { success = true });
            }
            return NotFound(new { success = false });
        }

        // GET: ContactMessages/GetUnreadCount - For navbar badge
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var count = await _context.ContactForms.CountAsync(m => !m.IsRead);
            return Json(new { count });
        }

        // GET: ContactMessages/GetRecentMessages - For notification dropdown
        [HttpGet]
        public async Task<IActionResult> GetRecentMessages()
        {
            var recentMessages = await _context.ContactForms
                .OrderByDescending(m => m.SubmittedDate)
                .Take(10)
                .Select(m => new
                {
                    m.Id,
                    m.Name,
                    m.Email,
                    Message = m.Message ?? "",
                    m.SubmittedDate,
                    m.IsRead,
                    m.IsReplied
                })
                .ToListAsync();

            return Ok(recentMessages);
        }

        // GET: ContactMessages/ExportToExcel
        public async Task<IActionResult> ExportToExcel()
        {
            var messages = await _context.ContactForms
                .OrderByDescending(m => m.SubmittedDate)
                .ToListAsync();

            using var package = new OfficeOpenXml.ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("ContactMessages");
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            // Headers
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Email";
            worksheet.Cells[1, 4].Value = "Message";
            worksheet.Cells[1, 5].Value = "Submitted Date";
            worksheet.Cells[1, 6].Value = "Status";
            worksheet.Cells[1, 7].Value = "Replied";

            using (var range = worksheet.Cells[1, 1, 1, 7])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            for (int i = 0; i < messages.Count; i++)
            {
                var msg = messages[i];
                worksheet.Cells[i + 2, 1].Value = msg.Id;
                worksheet.Cells[i + 2, 2].Value = msg.Name;
                worksheet.Cells[i + 2, 3].Value = msg.Email;
                worksheet.Cells[i + 2, 4].Value = msg.Message;
                worksheet.Cells[i + 2, 5].Value = msg.SubmittedDate.ToString("dd-MMM-yyyy hh:mm tt");
                worksheet.Cells[i + 2, 6].Value = msg.IsRead ? "Read" : "Unread";
                worksheet.Cells[i + 2, 7].Value = msg.IsReplied ? "Yes" : "No";
            }

            worksheet.Cells.AutoFitColumns();
            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            var fileName = $"ContactMessages_{DateTime.Now:yyyy-MM-dd_HH-mm}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        // GET: ContactMessages/ReplyWithTemplate
        [HttpGet]
        public async Task<IActionResult> ReplyWithTemplate(int id, string template)
        {
            var message = await _context.ContactForms.FindAsync(id);
            if (message == null) return NotFound();

            string emailBody = template switch
            {
                "welcome" => $@"
Dear {message.Name},

Thank you for contacting Zeal Institute!

We have received your message and our team will get back to you within 24 hours.

Best regards,
Zeal Institute Team",
                "course" => $@"
Dear {message.Name},

Thank you for your interest in our courses!

We have detailed information about all our programs. Please visit our website or call us at +92 311 1271489.

Best regards,
Zeal Institute Team",
                "fee" => $@"
Dear {message.Name},

Thank you for inquiring about our fee structure!

Our courses range from PKR 25,000 to PKR 150,000 with flexible installment plans.

Best regards,
Zeal Institute Team",
                "admission" => $@"
Dear {message.Name},

Thank you for your interest in admission at Zeal Institute!

Admissions are open throughout the year. Please visit our campus or apply online.

Best regards,
Zeal Institute Team",
                _ => $@"
Dear {message.Name},

Thank you for contacting Zeal Institute!

We will respond to your query shortly.

Best regards,
Zeal Institute Team"
            };

            message.IsReplied = true;
            await _context.SaveChangesAsync();

            var subject = "Response from Zeal Institute";
            return Redirect($"mailto:{message.Email}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(emailBody)}");
        }
    }
}
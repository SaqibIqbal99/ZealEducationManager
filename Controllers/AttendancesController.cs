using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    [Authorize]
    public class AttendancesController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public AttendancesController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        // GET: Attendances
        public async Task<IActionResult> Index()
        {
            var zealEducationManagerIdentityDbContext = _context.Attendances.Include(a => a.Candidate);
            return View(await zealEducationManagerIdentityDbContext.ToListAsync());
        }

        // GET: Attendances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendances
                .Include(a => a.Candidate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // GET: Attendances/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email");
            return View();
        }

        // POST: Attendances/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CandidateId,Date,Status,HoursWorked,Remarks")] Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(attendance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", attendance.CandidateId);
            return View(attendance);
        }

        // GET: Attendances/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null)
            {
                return NotFound();
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", attendance.CandidateId);
            return View(attendance);
        }

        // POST: Attendances/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CandidateId,Date,Status,HoursWorked,Remarks")] Attendance attendance)
        {
            if (id != attendance.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(attendance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AttendanceExists(attendance.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", attendance.CandidateId);
            return View(attendance);
        }

        // GET: Attendances/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendances
                .Include(a => a.Candidate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // POST: Attendances/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AttendanceExists(int id)
        {
            return _context.Attendances.Any(e => e.Id == id);
        }
        // GET: Attendances/GetDetailsPartial/5
        [HttpGet]
        public async Task<IActionResult> GetDetailsPartial(int id)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Candidate)
                .ThenInclude(c => c.Course)
                .Include(a => a.Candidate)
                .ThenInclude(c => c.Batch)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attendance == null)
            {
                return Content("<p class='text-danger'>Record not found</p>");
            }

            var html = $@"
        <div class='text-center'>
            <i class='fas fa-calendar-check fa-3x' style='color: var(--accent);'></i>
            <h4 class='mt-2'>{attendance.Candidate?.Name ?? "Unknown"}</h4>
            <hr />
            <div class='text-start'>
                <p><strong>Date:</strong> {attendance.Date.ToString("dddd, dd MMM yyyy")}</p>
                <p><strong>Status:</strong> {attendance.Status}</p>
                <p><strong>Hours Worked:</strong> {attendance.HoursWorked}</p>
                <p><strong>Course:</strong> {attendance.Candidate?.Course?.CourseName ?? "-"}</p>
                <p><strong>Batch:</strong> {attendance.Candidate?.Batch?.BatchName ?? "-"}</p>
                <p><strong>Remarks:</strong> {attendance.Remarks ?? "No remarks"}</p>
            </div>
        </div>
    ";

            return Content(html);
        }
    }
}

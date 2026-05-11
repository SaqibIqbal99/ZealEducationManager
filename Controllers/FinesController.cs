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
    public class FinesController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public FinesController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        // GET: Fines
        public async Task<IActionResult> Index()
        {
            var zealEducationManagerIdentityDbContext = _context.Fines.Include(f => f.Candidate);
            return View(await zealEducationManagerIdentityDbContext.ToListAsync());
        }

        // GET: Fines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fine = await _context.Fines
                .Include(f => f.Candidate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fine == null)
            {
                return NotFound();
            }

            return View(fine);
        }

        // GET: Fines/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email");
            return View();
        }

        // POST: Fines/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CandidateId,FineAmount,FineDate,FineReason,WaiverPercent,Remarks,IsPaid,PaidDate")] Fine fine)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", fine.CandidateId);
            return View(fine);
        }

        // GET: Fines/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fine = await _context.Fines.FindAsync(id);
            if (fine == null)
            {
                return NotFound();
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", fine.CandidateId);
            return View(fine);
        }

        // POST: Fines/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CandidateId,FineAmount,FineDate,FineReason,WaiverPercent,Remarks,IsPaid,PaidDate")] Fine fine)
        {
            if (id != fine.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fine);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FineExists(fine.Id))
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
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", fine.CandidateId);
            return View(fine);
        }

        // GET: Fines/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fine = await _context.Fines
                .Include(f => f.Candidate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fine == null)
            {
                return NotFound();
            }

            return View(fine);
        }

        // POST: Fines/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fine = await _context.Fines.FindAsync(id);
            if (fine != null)
            {
                _context.Fines.Remove(fine);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FineExists(int id)
        {
            return _context.Fines.Any(e => e.Id == id);
        }
    }
}

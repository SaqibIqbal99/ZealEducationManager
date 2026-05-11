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
    public class InstallmentsController : Controller
    {
        private readonly ZealEducationManagerIdentityDbContext _context;

        public InstallmentsController(ZealEducationManagerIdentityDbContext context)
        {
            _context = context;
        }

        // GET: Installments
        public async Task<IActionResult> Index()
        {
            var zealEducationManagerIdentityDbContext = _context.Installments.Include(i => i.Candidate);
            return View(await zealEducationManagerIdentityDbContext.ToListAsync());
        }

        // GET: Installments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var installment = await _context.Installments
                .Include(i => i.Candidate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (installment == null)
            {
                return NotFound();
            }

            return View(installment);
        }

        // GET: Installments/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email");
            return View();
        }

        // POST: Installments/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CandidateId,TotalAmount,NumberOfInstallments,InstallmentAmount,StartDate,EndDate,NextDueDate,PaidInstallments,Remarks")] Installment installment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(installment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", installment.CandidateId);
            return View(installment);
        }

        // GET: Installments/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var installment = await _context.Installments.FindAsync(id);
            if (installment == null)
            {
                return NotFound();
            }
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", installment.CandidateId);
            return View(installment);
        }

        // POST: Installments/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CandidateId,TotalAmount,NumberOfInstallments,InstallmentAmount,StartDate,EndDate,NextDueDate,PaidInstallments,Remarks")] Installment installment)
        {
            if (id != installment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(installment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InstallmentExists(installment.Id))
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
            ViewData["CandidateId"] = new SelectList(_context.Candidates, "Id", "Email", installment.CandidateId);
            return View(installment);
        }

        // GET: Installments/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var installment = await _context.Installments
                .Include(i => i.Candidate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (installment == null)
            {
                return NotFound();
            }

            return View(installment);
        }

        // POST: Installments/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var installment = await _context.Installments.FindAsync(id);
            if (installment != null)
            {
                _context.Installments.Remove(installment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InstallmentExists(int id)
        {
            return _context.Installments.Any(e => e.Id == id);
        }
    }
}

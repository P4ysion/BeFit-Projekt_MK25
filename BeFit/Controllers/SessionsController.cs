using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; 

namespace BeFit.Controllers
{
    [Authorize] 
    public class SessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        
        public SessionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User); 

            var sessions = await _context.Sessions
                .Where(s => s.UserId == userId) 
                .ToListAsync();

            return View(sessions);
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var session = await _context.Sessions
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null) return NotFound();

            
            var userId = _userManager.GetUserId(User);
            if (session.UserId != userId)
            {
                return Unauthorized(); 
            }

            return View(session);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StartDate,EndDate")] Session session)
        {
            
            var userId = _userManager.GetUserId(User);
            session.UserId = userId;

            
            ModelState.Remove("User");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var session = await _context.Sessions.FindAsync(id);
            if (session == null) return NotFound();

            
            var userId = _userManager.GetUserId(User);
            if (session.UserId != userId) return Unauthorized();

            return View(session);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartDate,EndDate")] Session session)
        {
            if (id != session.Id) return NotFound();

            
            var originalSession = await _context.Sessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

            var userId = _userManager.GetUserId(User);
            if (originalSession == null || originalSession.UserId != userId)
            {
                return Unauthorized();
            }

            
            session.UserId = userId;
            ModelState.Remove("User");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(session);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExists(session.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var session = await _context.Sessions
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null) return NotFound();

            
            var userId = _userManager.GetUserId(User);
            if (session.UserId != userId) return Unauthorized();

            return View(session);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _context.Sessions.FindAsync(id);

            
            var userId = _userManager.GetUserId(User);
            if (session != null && session.UserId == userId)
            {
                _context.Sessions.Remove(session);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.Id == id);
        }
    }
}
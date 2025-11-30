using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Controllers
{
    [Authorize] 
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ExercisesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
                        
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var applicationDbContext = _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .Where(e => e.Session.UserId == userId); 

            return View(await applicationDbContext.ToListAsync());
        }

               public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var exercise = await _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (exercise == null) return NotFound();

            // ZABEZPIECZENIE
            var userId = _userManager.GetUserId(User);
            if (exercise.Session.UserId != userId) return Unauthorized();

            return View(exercise);
        }
                
        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);

            // Wszyscy widz¹ wszystkie typy
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");

            // TYLKO SWOJE sesje
            var mySessions = _context.Sessions.Where(s => s.UserId == userId);
            ViewData["SessionId"] = new SelectList(mySessions, "Id", "StartDate");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Load,Sets,Reps,SessionId,ExerciseTypeId")] Exercise exercise)
        {            
            var userId = _userManager.GetUserId(User);
            var session = await _context.Sessions.FindAsync(exercise.SessionId);

            if (session == null || session.UserId != userId)
            {
                return Unauthorized();
            }
                        
            ModelState.Remove("Session");
            ModelState.Remove("ExerciseType");

            if (ModelState.IsValid)
            {
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
                        
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["SessionId"] = new SelectList(_context.Sessions.Where(s => s.UserId == userId), "Id", "StartDate", exercise.SessionId);
            return View(exercise);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var exercise = await _context.Exercises.Include(e => e.Session).FirstOrDefaultAsync(e => e.Id == id);
            if (exercise == null) return NotFound();

            // ZABEZPIECZENIE
            var userId = _userManager.GetUserId(User);
            if (exercise.Session.UserId != userId) return Unauthorized();

            // Odnawiamy listy rozwijane
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["SessionId"] = new SelectList(_context.Sessions.Where(s => s.UserId == userId), "Id", "StartDate", exercise.SessionId);

            return View(exercise);
        }
                
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Load,Sets,Reps,SessionId,ExerciseTypeId")] Exercise exercise)
        {
            if (id != exercise.Id) return NotFound();
                        
            var userId = _userManager.GetUserId(User);
            var session = await _context.Sessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == exercise.SessionId);
            if (session == null || session.UserId != userId) return Unauthorized();

            ModelState.Remove("Session");
            ModelState.Remove("ExerciseType");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExerciseExists(exercise.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["SessionId"] = new SelectList(_context.Sessions.Where(s => s.UserId == userId), "Id", "StartDate", exercise.SessionId);
            return View(exercise);
        }
                
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var exercise = await _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (exercise == null) return NotFound();

            // ZABEZPIECZENIE
            var userId = _userManager.GetUserId(User);
            if (exercise.Session.UserId != userId) return Unauthorized();

            return View(exercise);
        }
                
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exercise = await _context.Exercises
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id);

            // ZABEZPIECZENIE
            var userId = _userManager.GetUserId(User);
            if (exercise != null && exercise.Session.UserId == userId)
            {
                _context.Exercises.Remove(exercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ExerciseExists(int id)
        {
            return _context.Exercises.Any(e => e.Id == id);
        }
    }
}
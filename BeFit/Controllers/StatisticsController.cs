using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{    
    public class ExerciseStatisticViewModel
    {
        public string ExerciseName { get; set; }
        public int ExecutionCount { get; set; } 
        public int TotalReps { get; set; }      
        public double AverageLoad { get; set; } 
        public double MaxLoad { get; set; }     
    }

    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public StatisticsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
                        
            var dateLimit = DateTime.Now.AddDays(-28);

            var stats = await _context.Exercises
                .Include(e => e.Session)
                .Include(e => e.ExerciseType)
                .Where(e => e.Session.UserId == userId)                
                .Where(e => e.Session.StartDate >= dateLimit)                
                .GroupBy(e => e.ExerciseType.Name)                
                .Select(g => new ExerciseStatisticViewModel
                {
                    ExerciseName = g.Key,
                    ExecutionCount = g.Count(),                    
                    TotalReps = g.Sum(e => e.Sets * e.Reps),
                    AverageLoad = g.Average(e => e.Load),
                    MaxLoad = g.Max(e => e.Load)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}
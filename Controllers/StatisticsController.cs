using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessTrackerApp.Data;
using FitnessTrackerApp.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace FitnessTrackerApp.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.PerformedExercises
                .Include(pe => pe.TrainingSession)
                .Include(pe => pe.ExerciseType)
                .Where(pe => pe.TrainingSession.UserId == userId && pe.TrainingSession.StartTime >= fourWeeksAgo)
                .GroupBy(pe => pe.ExerciseType.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Count(),
                    TotalReps = g.Sum(pe => pe.Sets * pe.Reps),
                    AverageWeight = g.Average(pe => pe.Weight),
                    MaxWeight = g.Max(pe => pe.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}
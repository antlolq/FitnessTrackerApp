using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessTrackerApp.Data;
using FitnessTrackerApp.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace FitnessTrackerApp.Controllers
{
    [Authorize]
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformedExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: PerformedExercises
        public async Task<IActionResult> Index()
        {
            var currentUserId = GetCurrentUserId();
            var applicationDbContext = _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.TrainingSession.UserId == currentUserId);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: PerformedExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUserId = GetCurrentUserId();
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession.UserId == currentUserId);
                
            if (performedExercise == null)
            {
                return NotFound();
            }

            return View(performedExercise);
        }

        // GET: PerformedExercises/Create
        public IActionResult Create()
        {
            var currentUserId = GetCurrentUserId();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");
            
            // Filtrujemy sesje - tylko te należące do zalogowanego użytkownika
            var userSessions = _context.TrainingSessions
                .Where(t => t.UserId == currentUserId)
                .Select(t => new { 
                    Id = t.Id, 
                    Display = $"Sesja z {t.StartTime.ToString("g")}" 
                });
                
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "Display");
            return View();
        }

        // POST: PerformedExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ExerciseTypeId,TrainingSessionId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            // Usuwamy weryfikację właściwości nawigacyjnych
            ModelState.Remove("ExerciseType");
            ModelState.Remove("TrainingSession");

            if (ModelState.IsValid)
            {
                // Upewniamy się, że użytkownik nie próbuje przypisać ćwiczenia do cudzej sesji
                var currentUserId = GetCurrentUserId();
                var ownsSession = await _context.TrainingSessions.AnyAsync(t => t.Id == performedExercise.TrainingSessionId && t.UserId == currentUserId);
                
                if (!ownsSession)
                {
                    return Forbid();
                }

                _context.Add(performedExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            var userId = GetCurrentUserId();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            var userSessions = _context.TrainingSessions
                .Where(t => t.UserId == userId)
                .Select(t => new { Id = t.Id, Display = $"Sesja z {t.StartTime.ToString("g")}" });
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "Display", performedExercise.TrainingSessionId);
            
            return View(performedExercise);
        }

        // GET: PerformedExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUserId = GetCurrentUserId();
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession.UserId == currentUserId);
                
            if (performedExercise == null)
            {
                return NotFound();
            }
            
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            var userSessions = _context.TrainingSessions
                .Where(t => t.UserId == currentUserId)
                .Select(t => new { Id = t.Id, Display = $"Sesja z {t.StartTime.ToString("g")}" });
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "Display", performedExercise.TrainingSessionId);
            
            return View(performedExercise);
        }

        // POST: PerformedExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ExerciseTypeId,TrainingSessionId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            if (id != performedExercise.Id)
            {
                return NotFound();
            }

            ModelState.Remove("ExerciseType");
            ModelState.Remove("TrainingSession");

            var currentUserId = GetCurrentUserId();

            if (ModelState.IsValid)
            {
                var ownsSession = await _context.TrainingSessions.AnyAsync(t => t.Id == performedExercise.TrainingSessionId && t.UserId == currentUserId);
                if (!ownsSession)
                {
                    return Forbid();
                }

                try
                {
                    _context.Update(performedExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PerformedExerciseExists(performedExercise.Id))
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
            
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            var userSessions = _context.TrainingSessions
                .Where(t => t.UserId == currentUserId)
                .Select(t => new { Id = t.Id, Display = $"Sesja z {t.StartTime.ToString("g")}" });
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "Display", performedExercise.TrainingSessionId);
            
            return View(performedExercise);
        }

        // GET: PerformedExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUserId = GetCurrentUserId();
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession.UserId == currentUserId);
                
            if (performedExercise == null)
            {
                return NotFound();
            }

            return View(performedExercise);
        }

        // POST: PerformedExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentUserId = GetCurrentUserId();
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession.UserId == currentUserId);
                
            if (performedExercise != null)
            {
                _context.PerformedExercises.Remove(performedExercise);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PerformedExerciseExists(int id)
        {
            return _context.PerformedExercises.Any(e => e.Id == id);
        }
    }
}
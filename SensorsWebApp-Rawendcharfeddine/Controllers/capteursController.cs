using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SensorsWebApp_Rawendcharfeddine.Models;

namespace SensorsWebApp_Rawendcharfeddine.Controllers
{
    public class capteursController : Controller
    {
        private readonly SensorsDbContext _context;

        public capteursController(SensorsDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> SensorsAndTheirStations()
        {
            var sensorsDbContext = _context.Capteurs.Include(c => c.Station);
            return View(await sensorsDbContext.ToListAsync());
        }

        // GET: capteurs
        public async Task<IActionResult> Index()
        {
            var sensorsDbContext = _context.Capteurs.Include(c => c.Station);
            return View(await sensorsDbContext.ToListAsync());
        }

        // GET: capteurs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capteur = await _context.Capteurs
                .Include(c => c.Station)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (capteur == null)
            {
                return NotFound();
            }

            return View(capteur);
        }

        // GET: capteurs/Create
        public IActionResult Create()
        {
            ViewData["StationId"] = new SelectList(_context.Stations, "Id", "Id");
            return View();
        }

        // POST: capteurs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Type,ValeurMesuree,Unite,StationId")] capteur capteur)
        {
            if (ModelState.IsValid)
            {
                _context.Add(capteur);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["StationId"] = new SelectList(_context.Stations, "Id", "Id", capteur.StationId);
            return View(capteur);
        }

        // GET: capteurs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capteur = await _context.Capteurs.FindAsync(id);
            if (capteur == null)
            {
                return NotFound();
            }
            ViewData["StationId"] = new SelectList(_context.Stations, "Id", "Id", capteur.StationId);
            return View(capteur);
        }

        // POST: capteurs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Type,ValeurMesuree,Unite,StationId")] capteur capteur)
        {
            if (id != capteur.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(capteur);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!capteurExists(capteur.Id))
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
            ViewData["StationId"] = new SelectList(_context.Stations, "Id", "Id", capteur.StationId);
            return View(capteur);
        }

        // GET: capteurs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var capteur = await _context.Capteurs
                .Include(c => c.Station)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (capteur == null)
            {
                return NotFound();
            }

            return View(capteur);
        }

        // POST: capteurs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var capteur = await _context.Capteurs.FindAsync(id);
            if (capteur != null)
            {
                _context.Capteurs.Remove(capteur);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool capteurExists(int id)
        {
            return _context.Capteurs.Any(e => e.Id == id);
        }
    }
}

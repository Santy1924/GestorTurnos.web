using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestorTurnos.Data;
using GestorTurnos.web.Data.Entities;

namespace GestorTurnos.web
{
    public class HistorialAtencion : Controller
    {
        private readonly ApplicationDbContext _context;

        public HistorialAtencion(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HistorialAtencion
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.HistorialAtencions.Include(h => h.Turno);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: HistorialAtencion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialAtencion = await _context.HistorialAtencions
                .Include(h => h.Turno)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (historialAtencion == null)
            {
                return NotFound();
            }

            return View(historialAtencion);
        }

        // GET: HistorialAtencion/Create
        public IActionResult Create()
        {
            ViewData["TurnoId"] = new SelectList(_context.Turnos, "Id", "Id");
            return View();
        }

        // POST: HistorialAtencion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TurnoId,FechaHoraAtencion,Observaciones")] HistorialAtencion historialAtencion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(historialAtencion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TurnoId"] = new SelectList(_context.Turnos, "Id", "Id", historialAtencion.TurnoId);
            return View(historialAtencion);
        }

        public object TurnoId { get; set; }

        // GET: HistorialAtencion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialAtencion = await _context.HistorialAtencions.FindAsync(id);
            if (historialAtencion == null)
            {
                return NotFound();
            }
            ViewData["TurnoId"] = new SelectList(_context.Turnos, "Id", "Id", historialAtencion.TurnoId);
            return View(historialAtencion);
        }

        // POST: HistorialAtencion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TurnoId,FechaHoraAtencion,Observaciones")] HistorialAtencion historialAtencion)
        {
            if (id != historialAtencion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historialAtencion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistorialAtencionExists(historialAtencion.Id))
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
            ViewData["TurnoId"] = new SelectList(_context.Turnos, "Id", "Id", historialAtencion.TurnoId);
            return View(historialAtencion);
        }

        public int Id { get; set; }

        // GET: HistorialAtencion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialAtencion = await _context.HistorialAtencions
                .Include(h => h.Turno)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (historialAtencion == null)
            {
                return NotFound();
            }

            return View(historialAtencion);
        }

        // POST: HistorialAtencion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historialAtencion = await _context.HistorialAtencions.FindAsync(id);
            if (historialAtencion != null)
            {
                _context.HistorialAtencions.Remove(historialAtencion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HistorialAtencionExists(int id)
        {
            return _context.HistorialAtencions.Any(e => e.Id == id);
        }
    }
}

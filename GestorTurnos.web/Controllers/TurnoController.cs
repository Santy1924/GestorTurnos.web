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
    public class TurnoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TurnoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Turno
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Turnos.Include(t => t.Afiliado).Include(t => t.Caja);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Turno/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos
                .Include(t => t.Afiliado)
                .Include(t => t.Caja)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        // GET: Turno/Create
        public IActionResult Create()
        {
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id");
            ViewData["CajaId"] = new SelectList(_context.Cajas, "Id", "Id");
            return View();
        }

        // POST: Turno/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Numero,FechaHoraSolicitud,Atendido,AfiliadoId,CajaId")] Turno turno)
        {
            if (ModelState.IsValid)
            {
                _context.Add(turno);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id", turno.AfiliadoId);
            ViewData["CajaId"] = new SelectList(_context.Cajas, "Id", "Id", turno.CajaId);
            return View(turno);
        }

        // GET: Turno/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos.FindAsync(id);
            if (turno == null)
            {
                return NotFound();
            }
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id", turno.AfiliadoId);
            ViewData["CajaId"] = new SelectList(_context.Cajas, "Id", "Id", turno.CajaId);
            return View(turno);
        }

        // POST: Turno/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Numero,FechaHoraSolicitud,Atendido,AfiliadoId,CajaId")] Turno turno)
        {
            if (id != turno.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turno);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurnoExists(turno.Id))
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
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id", turno.AfiliadoId);
            ViewData["CajaId"] = new SelectList(_context.Cajas, "Id", "Id", turno.CajaId);
            return View(turno);
        }

        // GET: Turno/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos
                .Include(t => t.Afiliado)
                .Include(t => t.Caja)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        // POST: Turno/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turno = await _context.Turnos.FindAsync(id);
            if (turno != null)
            {
                _context.Turnos.Remove(turno);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        // GET: Turno/Llamar
        public async Task<IActionResult> Llamar()
        {
            // Busca el siguiente turno no atendido (ordenado por fecha o número)
            var siguienteTurno = await _context.Turnos
                .Include(t => t.Afiliado)
                .Include(t => t.Caja)
                .Where(t => !t.Atendido)
                .OrderBy(t => t.FechaHoraSolicitud)
                .FirstOrDefaultAsync();

            if (siguienteTurno == null)
            {
                ViewBag.Mensaje = "No hay más turnos pendientes.";
                return View("Llamar");
            }

            // Marca el turno como atendido (opcional)
            siguienteTurno.Atendido = true;
            _context.Update(siguienteTurno);
            await _context.SaveChangesAsync();

            return View("Llamar", siguienteTurno);
        }


        private bool TurnoExists(int id)
        {
            return _context.Turnos.Any(e => e.Id == id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MC_Parcial1_GestionTalleres.Data;
using MC_Parcial1_GestionTalleres.Models;

namespace MC_Parcial1_GestionTalleres.Controllers
{
    public class InscripcionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscripcionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inscripcion
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Inscripciones.Include(i => i.Participante).Include(i => i.Taller);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Inscripcion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcionModel = await _context.Inscripciones
                .Include(i => i.Participante)
                .Include(i => i.Taller)
                .FirstOrDefaultAsync(m => m.InscripcionId == id);
            if (inscripcionModel == null)
            {
                return NotFound();
            }

            return View(inscripcionModel);
        }

        // GET: Inscripcion/Create
        public IActionResult Create()
        {
            ViewData["ParticipanteId"] = new SelectList(_context.Participantes, "ParticipanteId", "apellido");
            ViewData["TallerId"] = new SelectList(_context.Talleres, "TallerId", "nombre");
            return View();
        }

        // POST: Inscripcion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("InscripcionId,TallerId,ParticipanteId,fecha_inscripcion")] InscripcionModel inscripcionModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inscripcionModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ParticipanteId"] = new SelectList(_context.Participantes, "ParticipanteId", "apellido", inscripcionModel.ParticipanteId);
            ViewData["TallerId"] = new SelectList(_context.Talleres, "TallerId", "nombre", inscripcionModel.TallerId);
            return View(inscripcionModel);
        }

        // GET: Inscripcion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcionModel = await _context.Inscripciones.FindAsync(id);
            if (inscripcionModel == null)
            {
                return NotFound();
            }
            ViewData["ParticipanteId"] = new SelectList(_context.Participantes, "ParticipanteId", "apellido", inscripcionModel.ParticipanteId);
            ViewData["TallerId"] = new SelectList(_context.Talleres, "TallerId", "nombre", inscripcionModel.TallerId);
            return View(inscripcionModel);
        }

        // POST: Inscripcion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InscripcionId,TallerId,ParticipanteId,fecha_inscripcion")] InscripcionModel inscripcionModel)
        {
            if (id != inscripcionModel.InscripcionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inscripcionModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InscripcionModelExists(inscripcionModel.InscripcionId))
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
            ViewData["ParticipanteId"] = new SelectList(_context.Participantes, "ParticipanteId", "apellido", inscripcionModel.ParticipanteId);
            ViewData["TallerId"] = new SelectList(_context.Talleres, "TallerId", "nombre", inscripcionModel.TallerId);
            return View(inscripcionModel);
        }

        // GET: Inscripcion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcionModel = await _context.Inscripciones
                .Include(i => i.Participante)
                .Include(i => i.Taller)
                .FirstOrDefaultAsync(m => m.InscripcionId == id);
            if (inscripcionModel == null)
            {
                return NotFound();
            }

            return View(inscripcionModel);
        }

        // POST: Inscripcion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inscripcionModel = await _context.Inscripciones.FindAsync(id);
            if (inscripcionModel != null)
            {
                _context.Inscripciones.Remove(inscripcionModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InscripcionModelExists(int id)
        {
            return _context.Inscripciones.Any(e => e.InscripcionId == id);
        }
    }
}

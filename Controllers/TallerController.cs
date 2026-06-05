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
    public class TallerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TallerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Taller
        public async Task<IActionResult> Index()
        {
            return View(await _context.Talleres.ToListAsync());
        }

        // GET: Taller/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tallerModel = await _context.Talleres
                .FirstOrDefaultAsync(m => m.TallerId == id);
            if (tallerModel == null)
            {
                return NotFound();
            }

            return View(tallerModel);
        }

        // GET: Taller/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Taller/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TallerId,nombre,descripcion,fecha,ubicacion")] TallerModel tallerModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tallerModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tallerModel);
        }

        // GET: Taller/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tallerModel = await _context.Talleres.FindAsync(id);
            if (tallerModel == null)
            {
                return NotFound();
            }
            return View(tallerModel);
        }

        // POST: Taller/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TallerId,nombre,descripcion,fecha,ubicacion")] TallerModel tallerModel)
        {
            if (id != tallerModel.TallerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tallerModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TallerModelExists(tallerModel.TallerId))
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
            return View(tallerModel);
        }

        // GET: Taller/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tallerModel = await _context.Talleres
                .FirstOrDefaultAsync(m => m.TallerId == id);
            if (tallerModel == null)
            {
                return NotFound();
            }

            return View(tallerModel);
        }

        // POST: Taller/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tallerModel = await _context.Talleres.FindAsync(id);
            if (tallerModel != null)
            {
                _context.Talleres.Remove(tallerModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TallerModelExists(int id)
        {
            return _context.Talleres.Any(e => e.TallerId == id);
        }
    }
}

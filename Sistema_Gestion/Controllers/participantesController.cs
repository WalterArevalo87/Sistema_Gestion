using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sistema_Gestion.Models;

namespace Sistema_Gestion.Controllers
{
    public class participantesController : Controller
    {
        private readonly gestiondbcontext _context;

        public participantesController(gestiondbcontext context)
        {
            _context = context;
        }

        // GET: participantes
        public async Task<IActionResult> Index()
        {
            var gestiondbcontext = _context.participantesModels.Include(p => p.eventosModel);
            return View(await gestiondbcontext.ToListAsync());
        }

        // GET: participantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participantesModel = await _context.participantesModels
                .Include(p => p.eventosModel)
                .FirstOrDefaultAsync(m => m.id == id);
            if (participantesModel == null)
            {
                return NotFound();
            }

            return View(participantesModel);
        }

        // GET: participantes/Create
        public IActionResult Create()
        {
            ViewData["eventosModelId"] = new SelectList(_context.eventos, "id", "descripcion");
            return View();
        }

        // POST: participantes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,nombre,apellido,email,telefono,eventosModelId")] participantesModel participantesModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(participantesModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["eventosModelId"] = new SelectList(_context.eventos, "id", "descripcion", participantesModel.eventosModelId);
            return View(participantesModel);
        }

        // GET: participantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participantesModel = await _context.participantesModels.FindAsync(id);
            if (participantesModel == null)
            {
                return NotFound();
            }
            ViewData["eventosModelId"] = new SelectList(_context.eventos, "id", "descripcion", participantesModel.eventosModelId);
            return View(participantesModel);
        }

        // POST: participantes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,nombre,apellido,email,telefono,eventosModelId")] participantesModel participantesModel)
        {
            if (id != participantesModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(participantesModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!participantesModelExists(participantesModel.id))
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
            ViewData["eventosModelId"] = new SelectList(_context.eventos, "id", "descripcion", participantesModel.eventosModelId);
            return View(participantesModel);
        }

        // GET: participantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participantesModel = await _context.participantesModels
                .Include(p => p.eventosModel)
                .FirstOrDefaultAsync(m => m.id == id);
            if (participantesModel == null)
            {
                return NotFound();
            }

            return View(participantesModel);
        }

        // POST: participantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var participantesModel = await _context.participantesModels.FindAsync(id);
            if (participantesModel != null)
            {
                _context.participantesModels.Remove(participantesModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool participantesModelExists(int id)
        {
            return _context.participantesModels.Any(e => e.id == id);
        }
    }
}

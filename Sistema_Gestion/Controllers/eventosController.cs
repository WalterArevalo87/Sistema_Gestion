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
    public class eventosController : Controller
    {
        private readonly gestiondbcontext _context;

        public eventosController(gestiondbcontext context)
        {
            _context = context;
        }

        // GET: eventos
        public async Task<IActionResult> Index()
        {
            return View(await _context.eventos.ToListAsync());
        }

        // GET: eventos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventosModel = await _context.eventos
                .FirstOrDefaultAsync(m => m.id == id);
            if (eventosModel == null)
            {
                return NotFound();
            }

            return View(eventosModel);
        }

        // GET: eventos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: eventos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,nombre,fecha,ubicacion,descripcion")] eventosModel eventosModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eventosModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(eventosModel);
        }

        // GET: eventos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventosModel = await _context.eventos.FindAsync(id);
            if (eventosModel == null)
            {
                return NotFound();
            }
            return View(eventosModel);
        }

        // POST: eventos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,nombre,fecha,ubicacion,descripcion")] eventosModel eventosModel)
        {
            if (id != eventosModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventosModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!eventosModelExists(eventosModel.id))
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
            return View(eventosModel);
        }

        // GET: eventos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventosModel = await _context.eventos
                .FirstOrDefaultAsync(m => m.id == id);
            if (eventosModel == null)
            {
                return NotFound();
            }

            return View(eventosModel);
        }

        // POST: eventos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventosModel = await _context.eventos.FindAsync(id);
            if (eventosModel != null)
            {
                _context.eventos.Remove(eventosModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool eventosModelExists(int id)
        {
            return _context.eventos.Any(e => e.id == id);
        }
    }
}

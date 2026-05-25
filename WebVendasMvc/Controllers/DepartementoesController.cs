using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebVendasMvc.Data;
using WebVendasMvc.Models;

namespace WebVendasMvc.Controllers
{
    public class DepartementoesController : Controller
    {
        private readonly WebVendasMvcContext _context;

        public DepartementoesController(WebVendasMvcContext context)
        {
            _context = context;
        }

        // GET: Departementoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Departemento.ToListAsync());
        }

        // GET: Departementoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departemento = await _context.Departemento
                .FirstOrDefaultAsync(m => m.Id == id);
            if (departemento == null)
            {
                return NotFound();
            }

            return View(departemento);
        }

        // GET: Departementoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Departementoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome")] Departemento departemento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(departemento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(departemento);
        }

        // GET: Departementoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departemento = await _context.Departemento.FindAsync(id);
            if (departemento == null)
            {
                return NotFound();
            }
            return View(departemento);
        }

        // POST: Departementoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome")] Departemento departemento)
        {
            if (id != departemento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(departemento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartementoExists(departemento.Id))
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
            return View(departemento);
        }

        // GET: Departementoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departemento = await _context.Departemento
                .FirstOrDefaultAsync(m => m.Id == id);
            if (departemento == null)
            {
                return NotFound();
            }

            return View(departemento);
        }

        // POST: Departementoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departemento = await _context.Departemento.FindAsync(id);
            if (departemento != null)
            {
                _context.Departemento.Remove(departemento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DepartementoExists(int id)
        {
            return _context.Departemento.Any(e => e.Id == id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Wordle.Data;

namespace Wordle.Models
{
    public class WordcsController : Controller
    {
        private readonly WordleContext _context;

        public WordcsController(WordleContext context)
        {
            _context = context;
        }

        // GET: Wordcs
        public async Task<IActionResult> Index(int? length)
        {
            var words = _context.Wordcs.AsQueryable();

            if (length.HasValue)
            {
                words = words.Where(w => w.Length == length.Value);
            }

            return View(words.ToList());
        }

        // GET: Wordcs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordcs = await _context.Wordcs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wordcs == null)
            {
                return NotFound();
            }

            return View(wordcs);
        }

        // GET: Wordcs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Wordcs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Letters,Length,CreatedAt")] Wordcs wordcs)
        {
            if (ModelState.IsValid)
            {
                _context.Add(wordcs);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(wordcs);
        }

        // GET: Wordcs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordcs = await _context.Wordcs.FindAsync(id);
            if (wordcs == null)
            {
                return NotFound();
            }
            return View(wordcs);
        }

        // POST: Wordcs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Letters,Length,CreatedAt")] Wordcs wordcs)
        {
            if (id != wordcs.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(wordcs);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WordcsExists(wordcs.Id))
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
            return View(wordcs);
        }

        // GET: Wordcs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordcs = await _context.Wordcs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wordcs == null)
            {
                return NotFound();
            }

            return View(wordcs);
        }

        // POST: Wordcs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var wordcs = await _context.Wordcs.FindAsync(id);
            if (wordcs != null)
            {
                _context.Wordcs.Remove(wordcs);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WordcsExists(int id)
        {
            return _context.Wordcs.Any(e => e.Id == id);
        }
    }
}

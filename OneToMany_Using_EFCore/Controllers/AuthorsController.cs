using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneToMany_Using_EFCore.Data;
using OneToMany_Using_EFCore.Models;

using System.Linq;
using System.Threading.Tasks;

namespace OneToMany_Using_EFCore.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly AppDbContext _context;
        public AuthorsController(AppDbContext context) => _context = context;

        // GET: Authors
        public async Task<IActionResult> Index()
        {
            var authors = await _context.Authors
                .Include(a => a.Books)
                .ToListAsync();
            return View(authors);
        }

        // GET: Authors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == id);
            if (author == null) return NotFound();
            return View(author);
        }

        // GET: Authors/Create
        public IActionResult Create() => View();

        // POST: Authors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Author author, string booksCsv)
        {
            if (!ModelState.IsValid) return View(author);

            if (!string.IsNullOrWhiteSpace(booksCsv))
            {
                var titles = booksCsv.Split(',')
                                     .Select(t => t.Trim())
                                     .Where(t => !string.IsNullOrWhiteSpace(t))
                                     .Distinct();

                foreach (var title in titles)
                    author.Books.Add(new Book { Title = title });
            }

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Authors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == id);
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: Authors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AuthorId,Name")] Author editedAuthor, string booksCsv)
        {
            if (id != editedAuthor.AuthorId) return NotFound();
            if (!ModelState.IsValid) return View(editedAuthor);

            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == id);
            if (author == null) return NotFound();

            author.Name = editedAuthor.Name;

            // Replace books simply
            author.Books.Clear();
            if (!string.IsNullOrWhiteSpace(booksCsv))
            {
                var titles = booksCsv.Split(',')
                                     .Select(t => t.Trim())
                                     .Where(t => !string.IsNullOrWhiteSpace(t))
                                     .Distinct();

                foreach (var title in titles)
                    author.Books.Add(new Book { Title = title });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Authors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == id);
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: Authors/DeleteConfirmed/5
        // POST: Authors/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == id);

            if (author == null)
                return NotFound();

            if (author.Books != null && author.Books.Any())
                _context.Books.RemoveRange(author.Books);

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}

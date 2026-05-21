using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmArsivApp.Data;
using FilmArsivApp.Models;

namespace FilmArsivApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly FilmContext _context;

        public MoviesController(FilmContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string aramaMetni, string filmTuru)
        {
            var turlerSorgusu = from f in _context.Filmler
                               orderby f.Tur
                               select f.Tur;

            var filmler = from f in _context.Filmler
                          select f;

            if (!string.IsNullOrEmpty(aramaMetni))
            {
                filmler = filmler.Where(s => s.FilmAdi.ToUpper().Contains(aramaMetni.ToUpper()));
            }

            if (!string.IsNullOrEmpty(filmTuru))
            {
                filmler = filmler.Where(x => x.Tur == filmTuru);
            }

            ViewBag.Turler = await turlerSorgusu.Distinct().ToListAsync();
            ViewBag.MevcutArama = aramaMetni;
            ViewBag.MevcutTur = filmTuru;

            return View(await filmler.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Filmler
                .FirstOrDefaultAsync(m => m.Id == id);

            if (film == null)
            {
                return NotFound();
            }

            return View(film);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FilmAdi,Tur,Yonetmen,YayinYili,Puan")] Film film, IFormFile? afisDosyasi)
        {
            if (ModelState.IsValid)
            {
                if (afisDosyasi != null && afisDosyasi.Length > 0)
                {
                    var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(afisDosyasi.FileName);
                    var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    if (!Directory.Exists(klasorYolu))
                    {
                        Directory.CreateDirectory(klasorYolu);
                    }

                    var dosyaYolu = Path.Combine(klasorYolu, dosyaAdi);
                    using (var stream = new FileStream(dosyaYolu, FileMode.Create))
                    {
                        await afisDosyasi.CopyToAsync(stream);
                    }
                    film.AfisYolu = "/images/" + dosyaAdi;
                }

                _context.Add(film);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(film);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Filmler.FindAsync(id);
            if (film == null)
            {
                return NotFound();
            }
            return View(film);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FilmAdi,Tur,Yonetmen,YayinYili,Puan,AfisYolu")] Film film, IFormFile? afisDosyasi)
        {
            if (id != film.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (afisDosyasi != null && afisDosyasi.Length > 0)
                    {
                        var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(afisDosyasi.FileName);
                        var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                        if (!Directory.Exists(klasorYolu))
                        {
                            Directory.CreateDirectory(klasorYolu);
                        }

                        var dosyaYolu = Path.Combine(klasorYolu, dosyaAdi);
                        using (var stream = new FileStream(dosyaYolu, FileMode.Create))
                        {
                            await afisDosyasi.CopyToAsync(stream);
                        }
                        film.AfisYolu = "/images/" + dosyaAdi;
                    }

                    _context.Update(film);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FilmExists(film.Id))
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
            return View(film);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Filmler
                .FirstOrDefaultAsync(m => m.Id == id);

            if (film == null)
            {
                return NotFound();
            }

            return View(film);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var film = await _context.Filmler.FindAsync(id);
            if (film != null)
            {
                _context.Filmler.Remove(film);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool FilmExists(int id)
        {
            return _context.Filmler.Any(e => e.Id == id);
        }
    }
}

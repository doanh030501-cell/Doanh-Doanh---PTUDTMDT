using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _33241026149_DoanDoanhDoanh.Data;
using _33241026149_DoanDoanhDoanh.Models;
using _33241026149_DoanDoanhDoanh.Extension;

namespace _33241026149_DoanDoanhDoanh.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private const string CART_KEY = "Cart";

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.Genre);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,Price,Rating,ImagePath,GenreId")] Movie movie, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                movie.ImagePath = await SaveImageAsync(ImageFile) ?? "/images/no-image.jpg";
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ReleaseDate,Price,Rating,ImagePath,GenreId")] Movie movie, IFormFile ImageFile)
        {
            if (id != movie.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                        movie.ImagePath = await SaveImageAsync(ImageFile);
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null) _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // --- GIỎ HÀNG ---
        public async Task<IActionResult> AddToCart(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.Movie.Id == id);
            if (item != null) item.Quantity++;
            else cart.Add(new CartItem { Movie = movie, Quantity = 1 });

            HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            return View(cart);
        }

        public IActionResult Cart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            return View("AddToCart", cart);
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.Movie.Id == id);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            }
            return View("AddToCart", cart);
        }

        // --- THANH TOÁN (CHECKOUT) ---
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY);
            if (cart == null || !cart.Any()) return RedirectToAction(nameof(Index));
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(ShippingDetail shipping)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY);
            if (cart == null || !cart.Any()) return RedirectToAction(nameof(Index));

            if (ModelState.IsValid)
            {
                decimal total = cart.Sum(x => x.Movie.Price * x.Quantity);

                var hoaDon = new HoaDon
                {
                    OrderDate = DateTime.Now,
                    CustomerName = shipping.FullName,
                    TotalAmount = total
                };
                _context.HoaDons.Add(hoaDon);
                await _context.SaveChangesAsync();

                foreach (var item in cart)
                {
                    _context.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        HoaDonId = hoaDon.Id,
                        MovieId = item.Movie.Id,
                        Quantity = item.Quantity,
                        UnitPrice = item.Movie.Price
                    });
                }

                shipping.HoaDonId = hoaDon.Id;
                _context.ShippingDetails.Add(shipping);
                await _context.SaveChangesAsync();

                var emailService = new EmailServiceNew(_config);
                string subject = $"Xác nhận đơn hàng #{hoaDon.Id} - Cửa Hàng Hộp Nhạc";
                string body = $"<h3>Cảm ơn {shipping.FullName} đã đặt hàng!</h3>" +
                              $"<p>Mã đơn hàng: <b>#{hoaDon.Id}</b></p>" +
                              $"<p>Tổng thanh toán: <b style='color:red;'>{total:N0} VNĐ</b></p>" +
                              $"<p>Địa chỉ giao hàng: {shipping.Address}</p>";
                await emailService.SendEmailAsync(shipping.Email, subject, body);

                HttpContext.Session.Remove(CART_KEY);
                return View("CheckoutCompleted", hoaDon);
            }

            return View(shipping);
        }

        private bool MovieExists(int id) => _context.Movies.Any(e => e.Id == id);

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return null;
            string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }
            return "/images/" + uniqueFileName;
        }
    }
}

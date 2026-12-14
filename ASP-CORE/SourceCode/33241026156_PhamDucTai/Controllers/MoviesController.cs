using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using _33241026156_PhamDucTai.Data;
using _33241026156_PhamDucTai.Extension;
using _33241026156_PhamDucTai.Models;

namespace _33241026156_PhamDucTai.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const string DefaultImagePath = "/images/no-image.jpg";
        private const string CartSessionKey = "HoaDon";

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
            {
                throw new InvalidOperationException("Chỉ chấp nhận tệp hình ảnh có định dạng .jpg, .jpeg, .png, .gif, .webp.");
            }

            var uploadFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadFolder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath,PictureUpload")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
                {
                    try
                    {
                        movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                    }
                    catch (InvalidOperationException ex)
                    {
                        ModelState.AddModelError("PictureUpload", ex.Message);
                        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
                        return View(movie);
                    }
                }
                else
                {
                    movie.PicturePath = DefaultImagePath;
                }

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath,PictureUpload")] Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
                {
                    try
                    {
                        movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                    }
                    catch (InvalidOperationException ex)
                    {
                        ModelState.AddModelError("PictureUpload", ex.Message);
                        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
                        return View(movie);
                    }
                }
                else if (string.IsNullOrWhiteSpace(movie.PicturePath))
                {
                    movie.PicturePath = DefaultImagePath;
                }

                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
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
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/AddToCart/5 (or Movies/AddToCart to view current cart)
        public async Task<IActionResult> AddToCart(int? id)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>(CartSessionKey) ?? new HoaDon
            {
                NgayLap = DateTime.Now,
                ChiTietHoaDons = new List<ChiTietHoaDon>()
            };

            if (hoaDon.ChiTietHoaDons == null)
            {
                hoaDon.ChiTietHoaDons = new List<ChiTietHoaDon>();
            }

            if (id.HasValue)
            {
                var movie = await _context.Movies
                    .Include(m => m.GenreObj)
                    .FirstOrDefaultAsync(m => m.ID == id.Value);

                if (movie == null)
                {
                    return NotFound();
                }

                var existingItem = hoaDon.ChiTietHoaDons.FirstOrDefault(c => c.MaMovie == movie.ID);
                if (existingItem != null)
                {
                    existingItem.SoLuong += 1;
                }
                else
                {
                    hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        MaMovie = movie.ID,
                        MovieObj = movie,
                        SoLuong = 1
                    });
                }

                hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(c => (c.MovieObj?.Price ?? 0) * c.SoLuong);
                HttpContext.Session.Set(CartSessionKey, hoaDon);
            }

            return View(hoaDon);
        }

        // GET: Movies/RemoveFromCart?maMovies=5
        public IActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>(CartSessionKey);
            if (hoaDon != null && hoaDon.ChiTietHoaDons != null)
            {
                var item = hoaDon.ChiTietHoaDons.FirstOrDefault(c => c.MaMovie == maMovies);
                if (item != null)
                {
                    hoaDon.ChiTietHoaDons.Remove(item);
                }

                hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(c => (c.MovieObj?.Price ?? 0) * c.SoLuong);

                if (hoaDon.ChiTietHoaDons.Count == 0)
                {
                    HttpContext.Session.Remove(CartSessionKey);
                }
                else
                {
                    HttpContext.Session.Set(CartSessionKey, hoaDon);
                }
            }

            return RedirectToAction(nameof(AddToCart));
        }

        // GET: Movies/Checkout
        public IActionResult Checkout()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>(CartSessionKey);
            if (hoaDon == null || hoaDon.ChiTietHoaDons == null || !hoaDon.ChiTietHoaDons.Any())
            {
                TempData["CartMessage"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn phim trước khi thanh toán.";
                return RedirectToAction(nameof(AddToCart));
            }

            ViewBag.HoaDon = hoaDon;
            var detail = new ShippingDetail
            {
                Email = User.Identity?.IsAuthenticated == true ? User.Identity.Name : string.Empty,
                ReleaseDate = DateTime.Today.AddDays(3)
            };

            return View(detail);
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout([Bind("ID,Name,Address,Email,Mobile,ReleaseDate")] ShippingDetail detail)
        {
            var cart = HttpContext.Session.Get<HoaDon>(CartSessionKey);
            if (cart == null || cart.ChiTietHoaDons == null || !cart.ChiTietHoaDons.Any())
            {
                TempData["CartMessage"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn phim trước khi thanh toán.";
                return RedirectToAction(nameof(AddToCart));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.HoaDon = cart;
                return View(detail);
            }

            var tongTien = cart.ChiTietHoaDons.Sum(c => (c.MovieObj?.Price ?? 0) * c.SoLuong);

            var newHoaDon = new HoaDon
            {
                NgayLap = DateTime.Now,
                MaKhachHang = User.Identity?.IsAuthenticated == true ? User.Identity.Name : detail.Email,
                TongTien = tongTien
            };

            _context.HoaDons.Add(newHoaDon);
            await _context.SaveChangesAsync();

            foreach (var item in cart.ChiTietHoaDons)
            {
                var chiTiet = new ChiTietHoaDon
                {
                    MaHoaDon = newHoaDon.MaHoaDon,
                    MaMovie = item.MaMovie,
                    SoLuong = item.SoLuong
                };
                _context.ChiTietHoaDons.Add(chiTiet);
            }

            _context.ShippingDetails.Add(detail);
            await _context.SaveChangesAsync();

            var encodedName = WebUtility.HtmlEncode(detail.Name);
            var encodedAddress = WebUtility.HtmlEncode(detail.Address);
            var encodedEmail = WebUtility.HtmlEncode(detail.Email);
            var encodedMobile = WebUtility.HtmlEncode(detail.Mobile);

            var rowsHtml = new StringBuilder();
            foreach (var item in cart.ChiTietHoaDons)
            {
                var movieTitle = WebUtility.HtmlEncode(item.MovieObj?.Title ?? $"Movie #{item.MaMovie}");
                var unitPrice = item.MovieObj?.Price ?? 0;
                var lineTotal = unitPrice * item.SoLuong;
                rowsHtml.Append($@"
                    <tr>
                        <td style='padding:8px;border:1px solid #dee2e6;'>{movieTitle}</td>
                        <td style='padding:8px;border:1px solid #dee2e6;text-align:center;'>{item.SoLuong}</td>
                        <td style='padding:8px;border:1px solid #dee2e6;text-align:right;'>{string.Format("{0:0,000}", unitPrice)} VNĐ</td>
                        <td style='padding:8px;border:1px solid #dee2e6;text-align:right;'>{string.Format("{0:0,000}", lineTotal)} VNĐ</td>
                    </tr>");
            }

            var emailBody = $@"
                <div style='font-family:Arial,sans-serif;max-width:640px;margin:0 auto;color:#212529;'>
                    <h2 style='color:#0d6efd;'>Xác nhận đơn hàng #{newHoaDon.MaHoaDon}</h2>
                    <p>Xin chào <strong>{encodedName}</strong>,</p>
                    <p>Cảm ơn bạn đã đặt hàng tại cửa hàng phim <strong>33241026156 – Phạm Đức Tài</strong>.</p>
                    <h4>Thông tin giao hàng</h4>
                    <ul>
                        <li><strong>Người nhận:</strong> {encodedName}</li>
                        <li><strong>Địa chỉ:</strong> {encodedAddress}</li>
                        <li><strong>Email:</strong> {encodedEmail}</li>
                        <li><strong>Số điện thoại:</strong> {encodedMobile}</li>
                        <li><strong>Ngày giao dự kiến:</strong> {detail.ReleaseDate:dd/MM/yyyy}</li>
                    </ul>
                    <h4>Chi tiết đơn hàng</h4>
                    <table style='width:100%;border-collapse:collapse;'>
                        <thead>
                            <tr style='background:#f8f9fa;'>
                                <th style='padding:8px;border:1px solid #dee2e6;text-align:left;'>Tên phim</th>
                                <th style='padding:8px;border:1px solid #dee2e6;text-align:center;'>SL</th>
                                <th style='padding:8px;border:1px solid #dee2e6;text-align:right;'>Đơn giá</th>
                                <th style='padding:8px;border:1px solid #dee2e6;text-align:right;'>Thành tiền</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rowsHtml}
                        </tbody>
                    </table>
                    <p style='font-size:16px;text-align:right;margin-top:12px;'>
                        <strong>Tổng thanh toán: <span style='color:#dc3545;'>{string.Format("{0:0,000}", newHoaDon.TongTien)} VNĐ</span></strong>
                    </p>
                    <hr />
                    <p style='font-size:12px;color:#6c757d;'>&copy; {DateTime.Now.Year} – 33241026156 – Phạm Đức Tài</p>
                </div>";

            var gmailAddress = _config["Email:Address"];
            var gmailAppPassword = _config["Email:AppPassword"];

            var (emailSent, emailMessage) = await EmailServiceNew.SendMailGoogleSmtp(
                gmailAddress,
                detail.Email,
                $"Xác nhận đơn hàng #{newHoaDon.MaHoaDon} - 33241026156 Phạm Đức Tài",
                emailBody,
                gmailAddress,
                gmailAppPassword);

            HttpContext.Session.Remove(CartSessionKey);

            ViewBag.MaHoaDon = newHoaDon.MaHoaDon;
            ViewBag.TongTien = newHoaDon.TongTien;
            ViewBag.NgayLap = newHoaDon.NgayLap;
            ViewBag.ShippingDetail = detail;
            ViewBag.CartItems = cart.ChiTietHoaDons;
            ViewBag.EmailSent = emailSent;
            ViewBag.EmailMessage = emailMessage;

            return View("CheckoutCompleted");
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}

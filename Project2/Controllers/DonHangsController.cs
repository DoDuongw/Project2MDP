using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project2.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Project2.Controllers
{
    public class DonHangsController : Controller
    {
        private readonly Project2Context _context;

        public DonHangsController(Project2Context context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            var userId = HttpContext.Session.GetInt32("UserId");

            var donHangs = _context.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ChatSupports)
                .AsQueryable();

            if (role == "khachhang" && userId.HasValue)
            {
                donHangs = donHangs.Where(d => d.KhachHangId == userId.Value);
            }

            return View(await donHangs.ToListAsync());
        }

       // ================= CREATE GET =================
public async Task<IActionResult> Create(int? SanPhamId)
{
    var role = HttpContext.Session.GetString("Role")?.ToLower();
    var userId = HttpContext.Session.GetInt32("UserId");

    DonHang donHang = new DonHang();

    if (role == "khachhang" && userId.HasValue && SanPhamId.HasValue)
    {
        var sp = await _context.SanPhams.FindAsync(SanPhamId.Value);
        if (sp == null) return RedirectToAction("Index", "SanPhams");

        donHang.KhachHangId = userId.Value;
        donHang.TongTien = sp.Gia;
        donHang.Status = "pending";
        donHang.NgayDatDonHang = DateTime.Now;

        ViewData["SanPhamId"] = sp.SanPhamId;
        ViewData["TenSanPham"] = sp.TenSanPham;
        ViewData["Gia"] = sp.Gia;
    }
    else if (role == "admin" || role == "manager")
    {
        ViewData["KhachHangList"] = new SelectList(_context.Users, "UserId", "HoTen");
        ViewData["SanPhamList"] = new SelectList(_context.SanPhams, "SanPhamId", "TenSanPham");
    }
    else
    {
        return Forbid();
    }

    return View(donHang);
}

// ================= CREATE POST =================
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(int KhachHangId, int SanPhamId, int SoLuong = 1)
{
    var role = HttpContext.Session.GetString("Role")?.ToLower();
    var sessionUserId = HttpContext.Session.GetInt32("UserId");

    // Khách hàng
    if (role == "khachhang")
    {
        if (!sessionUserId.HasValue) return Forbid();
        KhachHangId = sessionUserId.Value;
    }

    var sp = await _context.SanPhams.FindAsync(SanPhamId);
    if (sp == null) return RedirectToAction("Index", "SanPhams");

    // Tạo DonHang
    var donHang = new DonHang
    {
        KhachHangId = KhachHangId,
        NgayDatDonHang = DateTime.Now,
        Status = "pending",
        TongTien = sp.Gia * SoLuong
    };

    _context.DonHangs.Add(donHang);
    await _context.SaveChangesAsync();

    // Tạo ChiTietDonHang
    var chiTiet = new ChiTietDonHang
    {
        DonHangId = donHang.DonHangId,
        SanPhamId = sp.SanPhamId,
        SoLuong = SoLuong,
        Gia = sp.Gia
    };
    _context.ChiTietDonHangs.Add(chiTiet);
    await _context.SaveChangesAsync();

    // Redirect về Index luôn
    return RedirectToAction(nameof(Index));
}
        // GET: DonHangs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var role = HttpContext.Session.GetString("Role")?.ToLower();
            var userId = HttpContext.Session.GetInt32("UserId");

            var donHang = await _context.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.DonHangId == id);

            if (donHang == null) return NotFound();

            // Khách hàng chỉ được xem đơn của mình
            if (role == "khachhang" && donHang.KhachHangId != userId) return Forbid();

            return View(donHang);
        }


        // ================= EDIT =================
        public async Task<IActionResult> Edit(int? id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == "khachhang") return Forbid();
            if (id == null) return NotFound();

            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            ViewData["KhachHangList"] = new SelectList(_context.Users, "UserId", "HoTen", donHang.KhachHangId);
            ViewData["SanPhamList"] = new SelectList(_context.SanPhams, "SanPhamId", "TenSanPham");
            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonHang donHang)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == "khachhang") return Forbid();
            if (id != donHang.DonHangId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donHang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DonHangs.Any(e => e.DonHangId == donHang.DonHangId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(donHang);
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int? id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == "khachhang") return Forbid();
            if (id == null) return NotFound();

            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ChatSupports)
                .Include(d => d.KhachHang)
                .FirstOrDefaultAsync(d => d.DonHangId == id);

            if (donHang == null) return NotFound();

            return View(donHang);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == "khachhang") return Forbid();

            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ChatSupports)
                .FirstOrDefaultAsync(d => d.DonHangId == id);

            if (donHang != null)
            {
                if (donHang.ChiTietDonHangs.Any()) _context.ChiTietDonHangs.RemoveRange(donHang.ChiTietDonHangs);
                if (donHang.ChatSupports.Any()) _context.ChatSupports.RemoveRange(donHang.ChatSupports);
                _context.DonHangs.Remove(donHang);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

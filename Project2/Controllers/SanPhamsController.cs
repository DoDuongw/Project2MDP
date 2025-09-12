using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2.Models;

namespace Project2.Controllers
{
    public class SanPhamsController : Controller
    {
        private readonly Project2Context _context;

        public SanPhamsController(Project2Context context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            return View(await _context.SanPhams.ToListAsync());
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FirstOrDefaultAsync(m => m.SanPhamId == id);
            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        // ================= CREATE =================
        // GET
        public IActionResult Create()
        {
            if (!IsAdminOrManager()) return Forbid();
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SanPhamId,TenSanPham,Mota,Gia,SoLuong,Anh")] SanPham sanPham)
        {
            if (!IsAdminOrManager()) return Forbid();

            if (ModelState.IsValid)
            {
                sanPham.CreatedAt = DateTime.Now;
                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(sanPham);
        }

        // ================= EDIT =================
        // GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdminOrManager()) return Forbid();

            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            return View(sanPham);
        }


        // POST: SanPhams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SanPhamId,TenSanPham,Mota,Gia,SoLuong,Anh")] SanPham sanPham)
        {
            if (!IsAdminOrManager()) return Forbid();

            if (id != sanPham.SanPhamId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(sanPham);

            try
            {
                // Lấy bản ghi cũ
                var existing = await _context.SanPhams.AsNoTracking().FirstOrDefaultAsync(s => s.SanPhamId == id);
                if (existing == null) return NotFound();

                // Giữ nguyên CreatedAt
                sanPham.CreatedAt = existing.CreatedAt;

                _context.Update(sanPham);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SanPhamExists(id))
                    return NotFound();
                else
                    throw;
            }
        }


        // ================= DELETE =================
        // GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdminOrManager()) return Forbid();

            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FirstOrDefaultAsync(m => m.SanPhamId == id);
            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        // POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrManager()) return Forbid();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
                _context.SanPhams.Remove(sanPham);

            await _context.SaveChangesAsync();
            TempData["Success"] = "Xóa sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ================= PRIVATE =================
        private bool SanPhamExists(int id) => _context.SanPhams.Any(e => e.SanPhamId == id);

        private bool IsLoggedIn() => HttpContext.Session.GetInt32("UserId") != null;

        private bool IsAdminOrManager()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "admin" || role == "manager";
        }

        private IActionResult RedirectToLogin() => RedirectToAction("Login", "Users");
    }
}

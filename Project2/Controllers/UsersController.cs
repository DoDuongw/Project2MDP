using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Project2.Models;

namespace Project2.Controllers
{
    public class UsersController : Controller
    {
        private readonly Project2Context _context;

        public UsersController(Project2Context context)
        {
            _context = context;
        }

        // ================= LOGIN =================
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string TenDangNhap, string MatKhau)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.TenDangNhap == TenDangNhap);

            if (user != null && user.MatKhau == MatKhau)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.HoTen ?? user.TenDangNhap);
                HttpContext.Session.SetString("Role", user.Role ?? "khachhang");

                if (user.Role == "admin" || user.Role == "manager")
                    return RedirectToAction("Index");
                else
                    return RedirectToAction("MDPIndex", "MDPHome");
            }

            ViewBag.Error = "⚠️ Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        // ================= REGISTER =================
        public IActionResult dangky()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> dangky([Bind("TenDangNhap,MatKhau,Email,HoTen,SoDienThoai,DiaChi")] User user)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Users.AnyAsync(u => u.TenDangNhap == user.TenDangNhap))
                {
                    ModelState.AddModelError("TenDangNhap", "⚠️ Tên đăng nhập đã tồn tại!");
                    return View(user);
                }
                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "⚠️ Email đã tồn tại!");
                    return View(user);
                }

                user.Role = "khachhang";
                user.CreatedAt = DateTime.Now;

                _context.Add(user);
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.HoTen ?? user.TenDangNhap);
                HttpContext.Session.SetString("Role", user.Role);

                return RedirectToAction("MDPIndex", "MDPHome");
            }
            return View(user);
        }

        // ================= LOGOUT =================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ================= HELPER =================
        private bool IsAdminOrManager()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "admin" || role == "manager";
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(u => u.UserId == id);
        }

        // ================= CRUD USER =================

        // GET: Users
        public async Task<IActionResult> Index()
        {
            if (!IsAdminOrManager()) return Forbid();
            return View(await _context.Users.ToListAsync());
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdminOrManager()) return Forbid();
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null) return NotFound();

            return View(user);
        }

        // GET: Create
        public IActionResult Create()
        {
            if (!IsAdminOrManager()) return Forbid();
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenDangNhap,MatKhau,Email,HoTen,SoDienThoai,DiaChi,Role")] User user)
        {
            if (!IsAdminOrManager()) return Forbid();

            if (ModelState.IsValid)
            {
                if (await _context.Users.AnyAsync(u => u.TenDangNhap == user.TenDangNhap))
                {
                    ModelState.AddModelError("TenDangNhap", "⚠️ Tên đăng nhập đã tồn tại!");
                    return View(user);
                }
                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "⚠️ Email đã tồn tại!");
                    return View(user);
                }

                user.CreatedAt = DateTime.Now;
                _context.Add(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"✅ Tạo user {user.HoTen ?? user.TenDangNhap} thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // ================= CRUD USER =================

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdminOrManager()) return Forbid();
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,TenDangNhap,MatKhau,Email,HoTen,SoDienThoai,DiaChi,Role")] User user)
        {
            if (id != user.UserId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _context.Users.FindAsync(id);
                    if (existingUser == null) return NotFound();

                    existingUser.TenDangNhap = user.TenDangNhap;
                    existingUser.Email = user.Email;
                    existingUser.HoTen = user.HoTen;
                    existingUser.SoDienThoai = user.SoDienThoai;
                    existingUser.DiaChi = user.DiaChi;
                    existingUser.Role = user.Role;

                    if (!string.IsNullOrEmpty(user.MatKhau))
                        existingUser.MatKhau = user.MatKhau;

                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"✅ Cập nhật user {user.HoTen ?? user.TenDangNhap} thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Users.Any(u => u.UserId == id)) return NotFound();
                    else throw;
                }
            }

            return View(user);
        }



        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdminOrManager()) return Forbid();
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null) return NotFound();

            var role = HttpContext.Session.GetString("Role");
            if (role == "manager" && (user.Role == "admin" || user.Role == "manager"))
            {
                TempData["Error"] = "⚠️ Manager không được xóa admin hoặc manager khác!";
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }

        // POST: DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrManager()) return Forbid();

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["Error"] = "⚠️ User không tồn tại!";
                return RedirectToAction(nameof(Index));
            }

            var role = HttpContext.Session.GetString("Role");
            if (role == "manager" && (user.Role == "admin" || user.Role == "manager"))
            {
                TempData["Error"] = "⚠️ Manager không được xóa admin hoặc manager khác!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"✅ Xóa user {user.HoTen ?? user.TenDangNhap} thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Xóa thất bại: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

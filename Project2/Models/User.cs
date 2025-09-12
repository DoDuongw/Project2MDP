using System;
using System.Collections.Generic;

namespace Project2.Models;

public partial class User
{
    public int UserId { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public string? Role { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ChatSupport> ChatSupports { get; set; } = new List<ChatSupport>();

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}

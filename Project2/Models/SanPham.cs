using System;
using System.Collections.Generic;

namespace Project2.Models;

public partial class SanPham
{
    public int SanPhamId { get; set; }

    public string TenSanPham { get; set; } = null!;

    public string? Mota { get; set; }

    public decimal Gia { get; set; }

    public int? SoLuong { get; set; }

    public string? Anh { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
}

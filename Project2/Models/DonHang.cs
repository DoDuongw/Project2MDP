using System;
using System.Collections.Generic;

namespace Project2.Models;

public partial class DonHang
{
    public int DonHangId { get; set; }

    public int KhachHangId { get; set; }

    public DateTime? NgayDatDonHang { get; set; }

    public string? Status { get; set; }

    public decimal TongTien { get; set; }

    public virtual ICollection<ChatSupport> ChatSupports { get; set; } = new List<ChatSupport>();

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual User KhachHang { get; set; } = null!;
}

using Project2.Models;

public partial class ChatSupport
{
    public int ChatId { get; set; }

    public int? DonHangId { get; set; }  // cho phép null nếu không liên quan đơn hàng

    public int? SenderId { get; set; }   // cho phép null = tin nhắn từ bot

    public string TinNhan { get; set; } = null!;

    public DateTime? SentAt { get; set; }

    public virtual DonHang? DonHang { get; set; }   // nullable
    public virtual User? Sender { get; set; }       // nullable
}

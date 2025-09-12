using Microsoft.AspNetCore.Mvc;
using Project2.Models;
using System;
using System.Threading.Tasks;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatBotController : ControllerBase
    {
        private readonly Project2Context _context;

        public ChatBotController(Project2Context context)
        {
            _context = context;
        }

        // DTO nhận tin nhắn từ client
        public class ChatRequest
        {
            public string Message { get; set; } = "";
        }

        // POST: api/ChatBot/SendMessage
        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest(new { reply = "Tin nhắn trống!" });

            // Lấy UserId từ session (hoặc 0 nếu chưa đăng nhập)
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            // Lưu tin nhắn khách vào DB
            var chat = new ChatSupport
            {
                DonHangId = 0, // Nếu không gắn đơn hàng, để 0
                SenderId = userId,
                TinNhan = request.Message,
                SentAt = DateTime.Now
            };
            _context.ChatSupports.Add(chat);
            await _context.SaveChangesAsync();

            // Xử lý trả lời bot (có thể nâng cấp AI sau)
            string botReply = $"Bot trả lời: Bạn vừa gửi '{request.Message}'";

            // Lưu tin nhắn bot vào DB
            var botChat = new ChatSupport
            {
                DonHangId = 0,
                SenderId = -1, // -1 để đánh dấu là bot
                TinNhan = botReply,
                SentAt = DateTime.Now
            };
            _context.ChatSupports.Add(botChat);
            await _context.SaveChangesAsync();

            return Ok(new { reply = botReply });
        }

        // GET: api/ChatBot/GetMessages
        [HttpGet("GetMessages")]
        public IActionResult GetMessages()
        {
            var messages = _context.ChatSupports
                .OrderBy(c => c.SentAt)
                .Select(c => new
                {
                    senderId = c.SenderId,
                    message = c.TinNhan,
                    time = c.SentAt
                }).ToList();

            return Ok(messages);
        }
    }
}

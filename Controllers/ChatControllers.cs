using Microsoft.AspNetCore.Mvc;
using TruYum.Models;
using TruYum.Services;

namespace TruYum.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chatService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(ChatService chatService, ILogger<ChatController> logger)
        {
            _chatService = chatService;
            _logger = logger;
        }

        // 🔹 POST: api/chat/message
        [HttpPost("message")]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Message))
            {
                return BadRequest(new { error = "Message is required" });
            }

            try
            {
                var res = await _chatService.GetResponseAsync(req);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while processing chat request");
                return StatusCode(500, new { error = "Internal server error while contacting AI service" });
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Controllers
{
    [Route("AiChat")]
    public class AiChatController : Controller
    {
        private readonly IAiChatService _aiChatService;

        public AiChatController(IAiChatService aiChatService)
        {
            _aiChatService = aiChatService;
        }

        [HttpPost("Ask")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("AiChatLimit")]
        public async Task<IActionResult> Ask([FromBody] AiChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { error = "Vui lòng nhập nội dung câu hỏi." });
            }

            if (request.Message.Trim().Length > 500)
            {
                return BadRequest(new { error = "Câu hỏi quá dài (tối đa 500 ký tự)." });
            }

            var result = await _aiChatService.AskAsync(request);
            return Json(result);
        }
    }
}

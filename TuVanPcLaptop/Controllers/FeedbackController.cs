using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Controllers
{
    [Route("Feedback")]
    public class FeedbackController : Controller
    {
        private static readonly HashSet<string> AllowedFeatureTypes = new(StringComparer.Ordinal)
        {
            "LaptopAdvisor", "PcBuilder", "AiChat"
        };

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FeedbackController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public class FeedbackSubmitRequest
        {
            public string FeatureType { get; set; } = "LaptopAdvisor";
            public int? TargetId { get; set; }
            public int? MajorId { get; set; }
            public bool IsHelpful { get; set; }
            public string? Comment { get; set; }
        }

        [HttpPost("Submit")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("FeedbackLimit")]
        public async Task<IActionResult> Submit([FromBody] FeedbackSubmitRequest? request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "Dữ liệu đánh giá không hợp lệ." });
            }

            var featureType = AllowedFeatureTypes.Contains(request.FeatureType ?? string.Empty)
                ? request.FeatureType!
                : "LaptopAdvisor";

            string? comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
            if (comment != null && comment.Length > 300) comment = comment[..300];

            var userId = _userManager.GetUserId(User);

            _context.RecommendationFeedbacks.Add(new RecommendationFeedback
            {
                UserId = userId,
                FeatureType = featureType,
                TargetId = request.TargetId,
                MajorId = request.MajorId,
                IsHelpful = request.IsHelpful,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Cảm ơn bạn đã đánh giá! Số liệu giúp hệ thống ngày càng chính xác hơn." });
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TheTalkingHand.Models;
using TheTalkingHand.Services.Interfaces;
using TheTalkingHand.ViewModels;

namespace TheTalkingHand.Controllers
{
    public class TranslatorController : Controller
    {
        private readonly IGestureService _gestureService;
        private readonly ITranslationHistoryService _historyService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TranslatorController(
            IGestureService gestureService,
            ITranslationHistoryService historyService,
            UserManager<ApplicationUser> userManager)
        {
            _gestureService = gestureService;
            _historyService = historyService;
            _userManager = userManager;
        }

        // Accessible without login so guest users can translate immediately
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var activeGestures = await _gestureService.GetActiveGesturesAsync();
            var model = new TranslatorViewModel
            {
                ActiveGestures = activeGestures,
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false
            };
            return View(model);
        }

        public record TranslationLogRequest(int? GestureClassId, string RecognizedText, double ConfidenceScore);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogTranslation([FromBody] TranslationLogRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RecognizedText))
            {
                return BadRequest();
            }

            string? userId = User.Identity?.IsAuthenticated == true
                ? _userManager.GetUserId(User)
                : null;

            await _historyService.RecordTranslationAsync(
                userId,
                request.GestureClassId,
                request.RecognizedText,
                request.ConfidenceScore
            );

            return Ok(new { saved = true });
        }
    }
}
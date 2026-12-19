using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTalkingHand.Models;
using TheTalkingHand.Services.Interfaces;
using TheTalkingHand.ViewModels;

namespace TheTalkingHand.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IGestureService _gestureService;
        private readonly ITranslationHistoryService _historyService;
        private readonly IFeedbackService _feedbackService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            IGestureService gestureService,
            ITranslationHistoryService historyService,
            IFeedbackService feedbackService,
            UserManager<ApplicationUser> userManager)
        {
            _gestureService = gestureService;
            _historyService = historyService;
            _feedbackService = feedbackService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var gestures = await _gestureService.GetAllGesturesAsync();
            var vm = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalGestures = gestures.Count,
                ActiveGestures = gestures.Count(g => g.IsActive),
                TotalTranslations = await _historyService.GetTotalTranslationCountAsync(),
                TotalFeedbacks = await _feedbackService.GetTotalFeedbackCountAsync(),
                Gestures = gestures,
                FeedbackList = await _feedbackService.GetAllFeedbackAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGesture(AdminDashboardViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.NewGesture.GestureName) ||
                string.IsNullOrWhiteSpace(model.NewGesture.Meaning))
            {
                TempData["AdminError"] = "Gesture Name and Meaning are required.";
                return RedirectToAction(nameof(Index));
            }

            var (success, error) = await _gestureService.CreateGestureAsync(model.NewGesture);
            if (!success)
            {
                TempData["AdminError"] = error;
            }
            else
            {
                TempData["AdminSuccess"] = $"Gesture '{model.NewGesture.GestureName}' added.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditGesture(int id)
        {
            var gesture = await _gestureService.GetGestureByIdAsync(id);
            if (gesture == null) return NotFound();
            return View(gesture);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGesture(GestureClass gesture)
        {
            if (!ModelState.IsValid) return View(gesture);

            var (success, error) = await _gestureService.UpdateGestureAsync(gesture);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(gesture);
            }

            TempData["AdminSuccess"] = $"Gesture '{gesture.GestureName}' updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleGesture(int id)
        {
            await _gestureService.ToggleGestureStatusAsync(id);
            TempData["AdminSuccess"] = "Gesture activation status updated.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGesture(int id)
        {
            var deleted = await _gestureService.DeleteGestureAsync(id);
            if (deleted)
            {
                TempData["AdminSuccess"] = "Gesture class deleted permanently.";
            }
            else
            {
                TempData["AdminError"] = "Gesture class not found.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
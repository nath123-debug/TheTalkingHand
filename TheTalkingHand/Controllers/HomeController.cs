using Microsoft.AspNetCore.Mvc;
using TheTalkingHand.Services.Interfaces;
using TheTalkingHand.ViewModels;

namespace TheTalkingHand.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGestureService _gestureService;

        public HomeController(IGestureService gestureService)
        {
            _gestureService = gestureService;
        }

        public async Task<IActionResult> Index()
        {
            var activeGestures = await _gestureService.GetActiveGesturesAsync();
            var model = new HomeViewModel
            {
                ActiveGestureCount = activeGestures.Count,
                LandmarksPerHand = 21,
                VideoFramesUploaded = 0,
                SupportedGestures = activeGestures
            };
            return View(model);
        }
    }
}
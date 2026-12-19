using TheTalkingHand.Models;

namespace TheTalkingHand.ViewModels
{
    public class HomeViewModel
    {
        public int ActiveGestureCount { get; set; }
        public int LandmarksPerHand { get; set; } = 21;
        public int VideoFramesUploaded { get; set; } = 0;
        public List<GestureClass> SupportedGestures { get; set; } = new();
    }
}
using TheTalkingHand.Models;

namespace TheTalkingHand.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalGestures { get; set; }
        public int ActiveGestures { get; set; }
        public int TotalTranslations { get; set; }
        public int TotalFeedbacks { get; set; }

        public List<GestureClass> Gestures { get; set; } = new();
        public List<SystemFeedback> FeedbackList { get; set; } = new();
        public GestureClass NewGesture { get; set; } = new();
    }
}
using TheTalkingHand.Models;

namespace TheTalkingHand.ViewModels
{
    public class TranslatorViewModel
    {
        public List<GestureClass> ActiveGestures { get; set; } = new();
        public bool IsAuthenticated { get; set; }
    }
}
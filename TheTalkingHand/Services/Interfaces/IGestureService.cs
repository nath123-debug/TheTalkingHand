using TheTalkingHand.Models;

namespace TheTalkingHand.Services.Interfaces
{
    public interface IGestureService
    {
        Task<List<GestureClass>> GetAllGesturesAsync();
        Task<List<GestureClass>> GetActiveGesturesAsync();
        Task<GestureClass?> GetGestureByIdAsync(int id);
        Task<(bool Success, string ErrorMessage)> CreateGestureAsync(GestureClass gesture);
        Task<(bool Success, string ErrorMessage)> UpdateGestureAsync(GestureClass gesture);
        Task<bool> ToggleGestureStatusAsync(int id);
        Task<bool> DeleteGestureAsync(int id);
    }
}
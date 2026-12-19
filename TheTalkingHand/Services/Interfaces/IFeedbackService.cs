using TheTalkingHand.Models;

namespace TheTalkingHand.Services.Interfaces
{
    public interface IFeedbackService
    {
        Task SubmitFeedbackAsync(string? userId, string feedbackType, string message);
        Task<List<SystemFeedback>> GetAllFeedbackAsync();
        Task<int> GetTotalFeedbackCountAsync();
    }
}
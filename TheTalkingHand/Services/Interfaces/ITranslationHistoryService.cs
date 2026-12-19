using TheTalkingHand.Models;

namespace TheTalkingHand.Services.Interfaces
{
    public interface ITranslationHistoryService
    {
        Task RecordTranslationAsync(string? userId, int? gestureClassId, string recognizedText, double confidenceScore);
        Task<List<TranslationHistory>> GetUserHistoryAsync(string userId, int take = 50);
        Task<int> GetTotalTranslationCountAsync();
    }
}
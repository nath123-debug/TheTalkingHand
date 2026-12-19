using Microsoft.EntityFrameworkCore;
using TheTalkingHand.Data;
using TheTalkingHand.Models;
using TheTalkingHand.Services.Interfaces;

namespace TheTalkingHand.Services
{
    public class TranslationHistoryService : ITranslationHistoryService
    {
        private readonly ApplicationDbContext _context;

        public TranslationHistoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task RecordTranslationAsync(string? userId, int? gestureClassId, string recognizedText, double confidenceScore)
        {
            if (string.IsNullOrWhiteSpace(recognizedText)) return;

            var log = new TranslationHistory
            {
                UserId = userId,
                GestureClassId = gestureClassId,
                RecognizedText = recognizedText.Trim(),
                ConfidenceScore = Math.Clamp(confidenceScore, 0.0, 1.0),
                CreatedAt = DateTime.UtcNow
            };

            _context.TranslationHistories.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TranslationHistory>> GetUserHistoryAsync(string userId, int take = 50)
        {
            return await _context.TranslationHistories
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .Take(take)
                .ToListAsync();
        }

        public async Task<int> GetTotalTranslationCountAsync()
        {
            return await _context.TranslationHistories.CountAsync();
        }
    }
}
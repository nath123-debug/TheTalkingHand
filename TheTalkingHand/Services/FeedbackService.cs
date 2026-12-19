using Microsoft.EntityFrameworkCore;
using TheTalkingHand.Data;
using TheTalkingHand.Models;
using TheTalkingHand.Services.Interfaces;

namespace TheTalkingHand.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly ApplicationDbContext _context;

        public FeedbackService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SubmitFeedbackAsync(string? userId, string feedbackType, string message)
        {
            var feedback = new SystemFeedback
            {
                UserId = userId,
                FeedbackType = string.IsNullOrWhiteSpace(feedbackType) ? "General" : feedbackType.Trim(),
                Message = message.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.SystemFeedbacks.Add(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SystemFeedback>> GetAllFeedbackAsync()
        {
            return await _context.SystemFeedbacks
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetTotalFeedbackCountAsync()
        {
            return await _context.SystemFeedbacks.CountAsync();
        }
    }
}
using Microsoft.EntityFrameworkCore;
using TheTalkingHand.Data;
using TheTalkingHand.Models;
using TheTalkingHand.Services.Interfaces;

namespace TheTalkingHand.Services
{
    public class GestureService : IGestureService
    {
        private readonly ApplicationDbContext _context;

        public GestureService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GestureClass>> GetAllGesturesAsync()
        {
            return await _context.GestureClasses
                .OrderBy(g => g.GestureClassId)
                .ToListAsync();
        }

        public async Task<List<GestureClass>> GetActiveGesturesAsync()
        {
            return await _context.GestureClasses
                .Where(g => g.IsActive)
                .OrderBy(g => g.GestureClassId)
                .ToListAsync();
        }

        public async Task<GestureClass?> GetGestureByIdAsync(int id)
        {
            return await _context.GestureClasses.FindAsync(id);
        }

        public async Task<(bool Success, string ErrorMessage)> CreateGestureAsync(GestureClass gesture)
        {
            gesture.GestureName = gesture.GestureName.Trim().ToUpperInvariant().Replace(' ', '_');

            bool exists = await _context.GestureClasses
                .AnyAsync(g => g.GestureName == gesture.GestureName);

            if (exists)
            {
                return (false, $"A gesture class named '{gesture.GestureName}' already exists.");
            }

            gesture.CreatedAt = DateTime.UtcNow;
            _context.GestureClasses.Add(gesture);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateGestureAsync(GestureClass gesture)
        {
            var existing = await _context.GestureClasses.FindAsync(gesture.GestureClassId);
            if (existing == null)
            {
                return (false, "Gesture class not found.");
            }

            string normalizedName = gesture.GestureName.Trim().ToUpperInvariant().Replace(' ', '_');
            bool duplicate = await _context.GestureClasses
                .AnyAsync(g => g.GestureName == normalizedName && g.GestureClassId != gesture.GestureClassId);

            if (duplicate)
            {
                return (false, $"Another gesture already uses the key '{normalizedName}'.");
            }

            existing.GestureName = normalizedName;
            existing.Meaning = gesture.Meaning.Trim();
            existing.Description = gesture.Description?.Trim() ?? string.Empty;
            existing.IsActive = gesture.IsActive;

            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<bool> ToggleGestureStatusAsync(int id)
        {
            var existing = await _context.GestureClasses.FindAsync(id);
            if (existing == null) return false;

            existing.IsActive = !existing.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteGestureAsync(int id)
        {
            var existing = await _context.GestureClasses.FindAsync(id);
            if (existing == null) return false;

            _context.GestureClasses.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
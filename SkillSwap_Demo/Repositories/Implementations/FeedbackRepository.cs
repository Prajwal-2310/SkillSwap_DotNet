
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly ApplicationDbContext _context;

        // Inject ApplicationDbContext to access the database.
        public FeedbackRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Adds new feedback to the database.
        public async Task AddAsync(Feedback feedback)
        {
            await _context.Feedbacks.AddAsync(feedback);

            // Save the newly added feedback.
            await _context.SaveChangesAsync();
        }

        // Retrieves feedback by ID along with related user,
        // learning session and skill information.
        public async Task<Feedback?> GetByIdAsync(int id)
        {
            return await _context.Feedbacks
                .Include(f => f.Reviewer)
                .Include(f => f.Reviewee)
                .Include(f => f.LearningSession)
                .Include(f => f.Skill)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // Checks whether feedback already exists for the
        // specified reviewer, reviewee, skill and session.
        public async Task<bool> ExistsAsync(
            string reviewerId,
            string revieweeId,
            int skillId,
            int learningSessionId)
        {
            return await _context.Feedbacks.AnyAsync(f =>
                f.ReviewerId == reviewerId &&
                f.RevieweeId == revieweeId &&
                f.SkillId == skillId &&
                f.LearningSessionId == learningSessionId);
        }

        // Retrieves feedback received by a particular user.
        // Only approved feedback is returned for public visibility.
        public async Task<List<Feedback>> GetByRevieweeIdAsync(string revieweeId)
        {
            return await _context.Feedbacks
                .Include(f => f.Reviewer)
                .Include(f => f.Reviewee)
                .Include(f => f.LearningSession)
                .Include(f => f.Skill)
                .Where(f =>
                    f.RevieweeId == revieweeId &&
                    f.Status == Enums.FeedbackStatus.APPROVED)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        // Retrieves all feedback submitted by a particular user.
        public async Task<List<Feedback>> GetByReviewerIdAsync(string reviewerId)
        {
            return await _context.Feedbacks
                .Include(f => f.Reviewer)
                .Include(f => f.Reviewee)
                .Include(f => f.LearningSession)
                .Include(f => f.Skill)
                .Where(f => f.ReviewerId == reviewerId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        // Updates an existing feedback record.
        public async Task UpdateAsync(Feedback feedback)
        {
            _context.Feedbacks.Update(feedback);

            // Persist the changes.
            await _context.SaveChangesAsync();
        }

        // Retrieves all feedback records for admin moderation.
        public async Task<List<Feedback>> GetAllAsync()
        {
            return await _context.Feedbacks
                .Include(f => f.Reviewer)
                .Include(f => f.Reviewee)
                .Include(f => f.LearningSession)
                .Include(f => f.Skill)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }
    }
}

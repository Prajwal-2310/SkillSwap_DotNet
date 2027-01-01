
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class UserReportRepository : IUserReportRepository
    {
        private readonly ApplicationDbContext _context;

        // Inject ApplicationDbContext to access the database.
        public UserReportRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Adds a new user report to the database.
        public async Task AddAsync(UserReport report)
        {
            await _context.UserReports.AddAsync(report);
            await _context.SaveChangesAsync();
        }

        // Retrieves a report by ID with its related user and feedback details.
        public async Task<UserReport?> GetByIdAsync(int id)
        {
            return await _context.UserReports
                .Include(r => r.ReportedByUser)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Reviewer)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Reviewee)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Skill)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.LearningSession)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Retrieves all reports submitted by a particular user.
        public async Task<List<UserReport>> GetByReporterIdAsync(string reporterId)
        {
            return await _context.UserReports
                .Include(r => r.ReportedByUser)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Reviewer)
                .Where(r => r.ReportedByUserId == reporterId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Retrieves all reports for admin moderation.
        public async Task<List<UserReport>> GetAllAsync()
        {
            return await _context.UserReports
                .Include(r => r.ReportedByUser)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Reviewer)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Reviewee)
                .Include(r => r.Feedback)
                    .ThenInclude(f => f.Skill)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Checks whether the same user has already reported this feedback.
        public async Task<bool> ExistsAsync(int feedbackId, string reportedByUserId)
        {
            return await _context.UserReports
                .AnyAsync(r =>
                    r.FeedbackId == feedbackId &&
                    r.ReportedByUserId == reportedByUserId);
        }

        // Updates an existing report after admin moderation.
        public async Task UpdateAsync(UserReport report)
        {
            _context.UserReports.Update(report);
            await _context.SaveChangesAsync();
        }
    }
}

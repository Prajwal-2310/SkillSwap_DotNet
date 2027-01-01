
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class LearningSessionRepository : ILearningSessionRepository
    {
        private readonly ApplicationDbContext _context;

        // Inject ApplicationDbContext to access the database.
        public LearningSessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Adds a new learning session to the database.
        public async Task AddAsync(LearningSession session)
        {
            await _context.LearningSessions.AddAsync(session);

            // Save the newly added session.
            await _context.SaveChangesAsync();
        }

        // Retrieves a learning session by its ID.
        // Includes related user and exchange request information
        // so the service can access participant details.
        public async Task<LearningSession?> GetByIdAsync(int id)
        {
            return await _context.LearningSessions
                .Include(ls => ls.CreatedByUser)
                .Include(ls => ls.ExchangeRequest)
                    .ThenInclude(er => er.Sender)
                .Include(ls => ls.ExchangeRequest)
                    .ThenInclude(er => er.Receiver)
                .FirstOrDefaultAsync(ls => ls.Id == id);
        }

        // Retrieves all learning sessions in which the specified user
        // is either the sender or receiver of the associated exchange request.
        public async Task<List<LearningSession>> GetByUserIdAsync(string userId)
        {
            return await _context.LearningSessions
                .Include(ls => ls.CreatedByUser)
                .Include(ls => ls.ExchangeRequest)
                    .ThenInclude(er => er.Sender)
                .Include(ls => ls.ExchangeRequest)
                    .ThenInclude(er => er.Receiver)
                .Where(ls =>
                    ls.ExchangeRequest.SenderId == userId ||
                    ls.ExchangeRequest.ReceiverId == userId)
                .OrderByDescending(ls => ls.ScheduledDate)
                .ToListAsync();
        }

        // Updates an existing learning session in the database.
        public async Task UpdateAsync(LearningSession session)
        {
            _context.LearningSessions.Update(session);

            // Persist the updated session.
            await _context.SaveChangesAsync();
        }

        // Retrieves all sessions associated with a particular exchange request.
        public async Task<List<LearningSession>> GetByExchangeRequestIdAsync(int exchangeRequestId)
        {
            return await _context.LearningSessions
                .Include(ls => ls.CreatedByUser)
                .Include(ls => ls.ExchangeRequest)
                    .ThenInclude(er => er.Sender)
                .Include(ls => ls.ExchangeRequest)
                    .ThenInclude(er => er.Receiver)
                .Where(ls => ls.ExchangeRequestId == exchangeRequestId)
                .OrderByDescending(ls => ls.ScheduledDate)
                .ToListAsync();
        }
    }
}

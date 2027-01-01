
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class ExchangeRequestRepository : IExchangeRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public ExchangeRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Save a new Exchange Request
        public async Task AddAsync(ExchangeRequest exchangeRequest)
        {
            await _context.ExchangeRequests.AddAsync(exchangeRequest);
            await _context.SaveChangesAsync();
        }

        // Get the request by ID
        public async Task<ExchangeRequest?> GetByIdAsync(int id)
        {
            return await _context.ExchangeRequests
                .Include(x => x.Sender)
                .Include(x => x.Receiver)
                .Include(x => x.OfferedSkill)
                .Include(x => x.RequestedSkill)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Get sent requests by user
        public async Task<List<ExchangeRequest>> GetSentRequestsAsync(string senderId)
        {
            return await _context.ExchangeRequests
                .Include(x => x.Sender)
                .Include(x => x.Receiver)
                .Include(x => x.OfferedSkill)
                .Include(x => x.RequestedSkill)
                .Where(x => x.SenderId == senderId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // Get requests received by a user
        public async Task<List<ExchangeRequest>> GetReceivedRequestsAsync(string receiverId)
        {
            return await _context.ExchangeRequests
                .Include(x => x.Sender)
                .Include(x => x.Receiver)
                .Include(x => x.OfferedSkill)
                .Include(x => x.RequestedSkill)
                .Where(x => x.ReceiverId == receiverId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // Check duplicate pending request
        public async Task<bool> ExistsPendingRequestAsync(
            string senderId,
            string receiverId,
            int offeredSkillId,
            int requestedSkillId)
        {
            return await _context.ExchangeRequests.AnyAsync(x =>
                x.SenderId == senderId &&
                x.ReceiverId == receiverId &&
                x.OfferedSkillId == offeredSkillId &&
                x.RequestedSkillId == requestedSkillId &&
                x.Status == ExchangeRequestStatus.PENDING);
        }

        // Update request status
        public async Task UpdateAsync(ExchangeRequest request)
        {
            _context.ExchangeRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}

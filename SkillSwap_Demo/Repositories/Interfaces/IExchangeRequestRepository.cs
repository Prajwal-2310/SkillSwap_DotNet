
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IExchangeRequestRepository
    {
        // Save a new Exchange Request
        Task AddAsync(ExchangeRequest exchangeRequest);

        // Get the request by ID
        Task<ExchangeRequest?> GetByIdAsync(int id);

        // Get sent requests by user
        Task<List<ExchangeRequest>> GetSentRequestsAsync(string senderId);

        // Get requests received by a user
        Task<List<ExchangeRequest>> GetReceivedRequestsAsync(string receiverId);

        // Check duplicate pending request
        Task<bool> ExistsPendingRequestAsync(
            string senderId,
            string receiverId,
            int offeredSkillId,
            int requestedSkillId);

        // Update request status
        Task UpdateAsync(ExchangeRequest request);
    }
}

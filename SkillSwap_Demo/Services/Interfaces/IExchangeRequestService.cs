
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IExchangeRequestService
    {
        //Send a request
        Task<ServiceResult> SendRequestAsync(
            CreateExchangeRequestViewModel model);

        //Get the send request
        Task<List<ExchangeRequestViewModel>> GetSentRequestsAsync();

        //Get the received request
        Task<List<ExchangeRequestViewModel>> GetReceivedRequestsAsync();

        //Accept Request
        Task<ServiceResult> AcceptRequestAsync(int requestId);

        //Reject Request
        Task<ServiceResult> RejectRequestAsync(int requestId);
        
        //Cancel Request
        Task<ServiceResult> CancelRequestAsync(int requestId);
    }
}

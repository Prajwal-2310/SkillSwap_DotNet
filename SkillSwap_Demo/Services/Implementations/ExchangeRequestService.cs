using Microsoft.AspNetCore.Http.HttpResults;
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;
using System.Security.Claims;

namespace SkillSwap_Demo.Services.Implementations
{
    public class ExchangeRequestService : IExchangeRequestService
    {
        private readonly IExchangeRequestRepository _exchangeRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSkillRepository _userSkillRepository;

        public ExchangeRequestService(
            IExchangeRequestRepository exchangeRequestRepository,
            IUserRepository userRepository,
            ISkillRepository skillRepository,
            IHttpContextAccessor httpContextAccessor,
            IUserSkillRepository userSkillRepository
            )
        {
            _exchangeRequestRepository = exchangeRequestRepository;
            _userRepository = userRepository;
            _skillRepository = skillRepository;
            _httpContextAccessor = httpContextAccessor;
            _userSkillRepository = userSkillRepository;
        }


        private ExchangeRequestViewModel ConvertToViewModel(
            ExchangeRequest request)
        {
            return new ExchangeRequestViewModel
            {
                Id = request.Id,

                SenderId = request.SenderId,
                SenderName = request.Sender.FullName,

                ReceiverId = request.ReceiverId,
                ReceiverName = request.Receiver.FullName,

                OfferedSkillId = request.OfferedSkillId,
                OfferedSkillName = request.OfferedSkill.Name,

                RequestedSkillId = request.RequestedSkillId,
                RequestedSkillName = request.RequestedSkill.Name,

                Message = request.Message,
                Status = request.Status,

                CreatedAt = request.CreatedAt,
                RespondedAt = request.RespondedAt
            };
        }


        public async Task<ServiceResult> AcceptRequestAsync(int requestId)
        {
            // Get logged-in user
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Find exchange request
            var exchangeRequest =
                await _exchangeRequestRepository.GetByIdAsync(requestId);

            if (exchangeRequest == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Exchange request not found."
                };
            }

            // Verify receiver ownership
            if (!string.Equals(
                userId,
                exchangeRequest.ReceiverId,
                StringComparison.Ordinal))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only the receiver can accept this request."
                };
            }

            // Check request status
            if (exchangeRequest.Status != ExchangeRequestStatus.PENDING)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only pending requests can be accepted."
                };
            }

            // Update request status
            exchangeRequest.Status = ExchangeRequestStatus.ACCEPTED;
            exchangeRequest.RespondedAt = DateTime.UtcNow;

            // Save changes
            await _exchangeRequestRepository.UpdateAsync(exchangeRequest);

            return new ServiceResult
            {
                Success = true,
                Message = "Exchange request accepted successfully."
            };
        }


        public async Task<ServiceResult> CancelRequestAsync(int requestId)
        {
            // Get logged-in user
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Find exchange request
            var exchangeRequest =
                await _exchangeRequestRepository.GetByIdAsync(requestId);

            if (exchangeRequest == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Exchange request not found."
                };
            }

            // Verify sender ownership
            if (!string.Equals(
                userId,
                exchangeRequest.SenderId,
                StringComparison.Ordinal))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only the sender can cancel this request."
                };
            }

            // Check request status
            if (exchangeRequest.Status != ExchangeRequestStatus.PENDING)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only pending requests can be cancelled."
                };
            }

            // Update request status
            exchangeRequest.Status = ExchangeRequestStatus.CANCELLED;
            exchangeRequest.RespondedAt = DateTime.UtcNow;

            // Save changes
            await _exchangeRequestRepository.UpdateAsync(exchangeRequest);

            return new ServiceResult
            {
                Success = true,
                Message = "Exchange request cancelled successfully."
            };
        }


        public async Task<List<ExchangeRequestViewModel>> GetReceivedRequestsAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new List<ExchangeRequestViewModel>();
            }

            var receivedRequest =
                await _exchangeRequestRepository.GetReceivedRequestsAsync(userId);

            var result = receivedRequest
                .Select(request => ConvertToViewModel(request))
                .ToList();

            return result;
        }

        //Get the request that has sended 
        public async Task<List<ExchangeRequestViewModel>> GetSentRequestsAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new List<ExchangeRequestViewModel>();
            }

            var requests = await _exchangeRequestRepository
                .GetSentRequestsAsync(userId);

            var result = requests
                .Select(request => ConvertToViewModel(request))
                .ToList();

            return result;
        }

        //Reject the request
        public async Task<ServiceResult> RejectRequestAsync(int requestId)
        {
            // Get logged-in user
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Find exchange request
            var exchangeRequest =
                await _exchangeRequestRepository.GetByIdAsync(requestId);

            if (exchangeRequest == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Exchange request not found."
                };
            }

            // Verify receiver ownership
            if (!string.Equals(
                userId,
                exchangeRequest.ReceiverId,
                StringComparison.Ordinal))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only the receiver can reject this request."
                };
            }

            // Check request status
            if (exchangeRequest.Status != ExchangeRequestStatus.PENDING)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only pending requests can be rejected."
                };
            }

            // Update request status
            exchangeRequest.Status = ExchangeRequestStatus.REJECTED;
            exchangeRequest.RespondedAt = DateTime.UtcNow;

            // Save changes
            await _exchangeRequestRepository.UpdateAsync(exchangeRequest);

            return new ServiceResult
            {
                Success = true,
                Message = "Exchange request rejected successfully."
            };
        }


        public async Task<ServiceResult> SendRequestAsync(
            CreateExchangeRequestViewModel model)
        {
            // Get logged-in user
            var senderId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(senderId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Find Sender
            var sender = await _userRepository.GetByIdAsync(senderId);

            if (sender == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Sender not found."
                };
            }

            // Check sender active status
            if (!sender.IsActive)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Sender account is not active."
                };
            }

            // Find Receiver
            var receiverId = model.ReceiverId;

            var receiver = await _userRepository.GetByIdAsync(receiverId);

            if (receiver == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Receiver not found."
                };
            }

            // Check receiver active status
            if (!receiver.IsActive)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Receiver account is not active."
                };
            }

            // Avoid self request
            if (string.Equals(senderId, receiverId, StringComparison.Ordinal))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You cannot send an exchange request to yourself."
                };
            }

            // Find Offered Skill
            var offeredSkillId = model.OfferedSkillId;

            var offeredSkill =
                await _skillRepository.GetByIdAsync(offeredSkillId);

            if (offeredSkill == null || !offeredSkill.IsActive)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Offered skill not found or inactive."
                };
            }

            // Find Requested Skill
            var requestedSkillId = model.RequestedSkillId;

            var requestedSkill =
                await _skillRepository.GetByIdAsync(requestedSkillId);

            if (requestedSkill == null || !requestedSkill.IsActive)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Requested skill not found or inactive."
                };
            }

            // Check offered and requested skills are different
            if (offeredSkillId == requestedSkillId)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Offered and requested skills cannot be the same."
                };
            }

            // Check sender has offered skill as TEACH
            var senderHasSkill = await _userSkillRepository.ExistsAsync(
                senderId, offeredSkillId, SkillType.TEACH);

            if (!senderHasSkill)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You must register this skill as a TEACH skill before offering it."
                };
            }

            // Check receiver has requested skill as TEACH
            var receiverHasSkill = await _userSkillRepository.ExistsAsync(
                receiverId, requestedSkillId, SkillType.TEACH);

            if (!receiverHasSkill)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "The receiver does not have this skill registered as a TEACH skill."
                };
            }

            // Check duplicate pending request
            var checkPendingRequest =
                await _exchangeRequestRepository.ExistsPendingRequestAsync(
                    senderId,
                    receiverId,
                    offeredSkillId,
                    requestedSkillId);

            if (checkPendingRequest)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "A pending exchange request already exists for these skills."
                };
            }

            // Create Exchange Request
            var request = new ExchangeRequest
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                OfferedSkillId = offeredSkillId,
                RequestedSkillId = requestedSkillId,
                Message = string.IsNullOrWhiteSpace(model.Message)
                    ? null
                    : model.Message.Trim(),
                Status = ExchangeRequestStatus.PENDING,
                CreatedAt = DateTime.UtcNow
            };

            // Save request
            await _exchangeRequestRepository.AddAsync(request);

            return new ServiceResult
            {
                Success = true,
                Message = "Exchange request sent successfully."
            };
        }


    }
}


using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IUserReportService
    {
        // Submit a report against feedback.
        Task<ServiceResult> SubmitReportAsync(CreateUserReportViewModel model);

        // Get all reports submitted by the currently logged-in user.
        Task<List<UserReportViewModel>> GetMyReportsAsync();

        // Get a particular report by its ID.
        Task<UserReportViewModel?> GetReportByIdAsync(int id);

        // Get all reports for admin moderation.
        Task<List<UserReportViewModel>> GetAllReportsAsync();

        // Update a report after admin reviews it.
        Task<ServiceResult> UpdateReportStatusAsync(
            int reportId,
            ReportStatusUpdateViewModel model);
    }
}

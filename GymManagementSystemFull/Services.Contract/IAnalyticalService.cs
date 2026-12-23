using GymManagementSystemFull.ViewModels.AnalyticsViewModels;

namespace GymManagementSystemFull.Services.Contract
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default);
    }
}

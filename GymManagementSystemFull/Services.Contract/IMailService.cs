using GymManagementSystemFull.Templates;

namespace GymManagementSystemFull.Services.Contract
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}

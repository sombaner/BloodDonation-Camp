using System.Threading.Tasks;

namespace BloodDonation.Business.Interfaces
{
    public interface IPushNotificationService
    {
        Task SendNotificationAsync(string username, string payload);
    }
}

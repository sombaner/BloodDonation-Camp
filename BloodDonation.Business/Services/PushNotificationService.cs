using BloodDonation.Business.Interfaces;
using System;
using System.Threading.Tasks;
using WebPush;

namespace BloodDonation.Business.Services
{
    public class PushNotificationService : IPushNotificationService
    {
        private readonly IPushSubscriptionService _subscriptionService;
        private readonly WebPushClient _webPushClient;

        public PushNotificationService(IPushSubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
            _webPushClient = new WebPushClient();
        }

        public async Task SendNotificationAsync(string username, string payload)
        {
            var subscription = _subscriptionService.GetByUsername(username);
            if (subscription == null)
            {
                return;
            }

            try
            {
                var pushSubscription = new PushSubscription(subscription.Endpoint, subscription.P256DH, subscription.Auth);
                var vapidDetails = new VapidDetails("mailto:example@example.com", "BPEi23k_f5Y-AUuB-32zS_I5-2Gy32S8YjO9nZfJ-9jZ-8YjO9nZfJ-9jZ-8YjO9nZfJ-9jZ-8YjO9nZfJ-9j", "private_key");
                await _webPushClient.SendNotificationAsync(pushSubscription, payload, vapidDetails);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error sending push notification to {username}: {ex.Message}");
            }
        }
    }
}

using BloodDonation.Types.Entity;

namespace BloodDonation.Business.Interfaces
{
    public interface IPushSubscriptionService
    {
        void Add(PushSubscription subscription);
        PushSubscription GetByUsername(string username);
        void Delete(string username);
        IEnumerable<PushSubscription> GetAll();
    }
}

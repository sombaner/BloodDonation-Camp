using BloodDonation.Business.Interfaces;
using BloodDonation.Types.Data;
using BloodDonation.Types.Entity;
using System.Collections.Generic;
using System.Linq;

namespace BloodDonation.Business.Services
{
    public class PushSubscriptionService : IPushSubscriptionService
    {
        private readonly BloodDonationDbContext _dbContext;

        public PushSubscriptionService(BloodDonationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(PushSubscription subscription)
        {
            _dbContext.PushSubscription.Add(subscription);
            _dbContext.SaveChanges();
        }

        public PushSubscription GetByUsername(string username)
        {
            return _dbContext.PushSubscription.FirstOrDefault(s => s.Username == username);
        }

        public void Delete(string username)
        {
            var subscription = GetByUsername(username);
            if (subscription != null)
            {
                _dbContext.PushSubscription.Remove(subscription);
                _dbContext.SaveChanges();
            }
        }

        public IEnumerable<PushSubscription> GetAll()
        {
            return _dbContext.PushSubscription.ToList();
        }
    }
}

using BloodDonation.Business.Interfaces;
using BloodDonation.Types.Data;
using BloodDonation.Types.Entity;
using System.Collections.Generic;
using System.Linq;

namespace BloodDonation.Business.Services
{
    public class NeedForBloodService : INeedForBloodService
    {
        private readonly BloodDonationDbContext _dbContext;
        private readonly IUserService _userService;
        private readonly IPushNotificationService _pushNotificationService;

        public NeedForBloodService(BloodDonationDbContext dbContext, IUserService userService, IPushNotificationService pushNotificationService)
        {
            _dbContext = dbContext;
            _userService = userService;
            _pushNotificationService = pushNotificationService;
        }

        public List<NeedForBlood> GetAll()
        {
            return _dbContext.NeedForBlood.ToList();
        }
        public List<NeedForBlood> GetAllByHospitalId(int hospitalId)
        {
            return _dbContext.NeedForBlood.Where(x => x.HospitalId == hospitalId).ToList();
        }

        public List<NeedForBlood> GetAllByBloodGroup(BloodGroup bloodGroup)
        {
            return _dbContext.NeedForBlood.Where(x => x.BloodGroupId == (int)bloodGroup).ToList();
        }

        public NeedForBlood? GetById(int id)
        {
            return _dbContext.NeedForBlood.FirstOrDefault(x => x.Id == id);
        }

        public NeedForBlood? GetByHospitalIdAndBloodGroup(int hospitalId, BloodGroup bloodGroup)
        {
            return _dbContext.NeedForBlood.FirstOrDefault(x => x.HospitalId == hospitalId && x.BloodGroupId == (int)bloodGroup);
        }

        public int Add(NeedForBlood needForBlood)
        {
            _dbContext.NeedForBlood.Add(needForBlood);
            var result = _dbContext.SaveChanges();
            if (result > 0)
            {
                NotifyDonors(needForBlood);
            }
            return result;
        }

        public int Update(NeedForBlood needForBlood)
        {
            _dbContext.NeedForBlood.Update(needForBlood);
            var result = _dbContext.SaveChanges();
            if (result > 0)
            {
                NotifyDonors(needForBlood);
            }
            return result;
        }

        public int Delete(NeedForBlood needForBlood)
        {
            _dbContext.NeedForBlood.Remove(needForBlood);
            return _dbContext.SaveChanges();
        }

        public List<Hospital> GetHospitalListByBloodId(int bloodId)
        {
            var query = from hospital in _dbContext.Set<Hospital>()
                        join needForBlood in _dbContext.Set<NeedForBlood>()
                        on hospital.Id equals needForBlood.HospitalId
                        where needForBlood.BloodGroupId == bloodId && needForBlood.AmountNeeded > 0
                        select hospital;
            return query.ToList();
        }

        private void NotifyDonors(NeedForBlood needForBlood)
        {
            var compatibleBloodGroups = GetCompatibleBloodGroups(needForBlood.BloodGroup);
            var usersToNotify = _userService.GetAll()
                .Where(u => u.UserType == UserType.Donor && compatibleBloodGroups.Contains(u.BloodGroup))
                .ToList();

            foreach (var user in usersToNotify)
            {
                var payload = $"Urgent need for {needForBlood.BloodGroup.GetName()} blood. Please donate if you can.";
                _pushNotificationService.SendNotificationAsync(user.Username, payload);
            }
        }

        private List<BloodGroup> GetCompatibleBloodGroups(BloodGroup neededGroup)
        {
            var compatibleGroups = new List<BloodGroup>();
            switch (neededGroup)
            {
                case BloodGroup.APositive:
                    compatibleGroups.AddRange(new[] { BloodGroup.APositive, BloodGroup.ANegative, BloodGroup.OPositive, BloodGroup.ONegative });
                    break;
                case BloodGroup.ANegative:
                    compatibleGroups.AddRange(new[] { BloodGroup.ANegative, BloodGroup.ONegative });
                    break;
                case BloodGroup.BPositive:
                    compatibleGroups.AddRange(new[] { BloodGroup.BPositive, BloodGroup.BNegative, BloodG
roup.OPositive, BloodGroup.ONegative });
                    break;
                case BloodGroup.BNegative:
                    compatibleGroups.AddRange(new[] { BloodGroup.BNegative, BloodGroup.ONegative });
                    break;
                case BloodGroup.ABPositive:
                    compatibleGroups.Add(BloodGroup.ABPositive);
                    break;
                case BloodGroup.ABNegative:
                    compatibleGroups.AddRange(new[] { BloodGroup.ABNegative, BloodGroup.ANegative, BloodGroup.BNegative, BloodGroup.ONegative });
                    break;
                case BloodGroup.OPositive:
                    compatibleGroups.AddRange(new[] { BloodGroup.OPositive, BloodGroup.ONegative });
                    break;
                case BloodGroup.ONegative:
                    compatibleGroups.Add(BloodGroup.ONegative);
                    break;
            }
            return compatibleGroups;
        }
    }
}

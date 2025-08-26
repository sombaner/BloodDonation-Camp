using BloodDonation.Business.Interfaces;
using BloodDonation.Types.Entity;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonation.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PushController : ControllerBase
    {
        private readonly IPushSubscriptionService _pushSubscriptionService;
        private readonly IUserService _userService;

        public PushController(IPushSubscriptionService pushSubscriptionService, IUserService userService)
        {
            _pushSubscriptionService = pushSubscriptionService;
            _userService = userService;
        }

        [HttpPost("subscribe")]
        public IActionResult Subscribe([FromBody] PushSubscription subscription)
        {
            var username = HttpContext.Session.GetString("BloodDonation_User_Username");
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized();
            }

            var user = _userService.GetByUsername(username);
            if (user == null)
            {
                return Unauthorized();
            }

            subscription.Username = username;
            _pushSubscriptionService.Add(subscription);

            return Ok();
        }
    }
}

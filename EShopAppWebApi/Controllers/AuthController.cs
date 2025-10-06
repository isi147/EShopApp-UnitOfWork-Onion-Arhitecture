using EShopApp.Application.CQRS.Auth.Command.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShopAppWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginUserCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegistrationUserCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
    }
}

using EShopApp.Application.CQRS.Categories.Command.Request;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShopAppWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> AddCategory(AddCategoryCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
    }
}

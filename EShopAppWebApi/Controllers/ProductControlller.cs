using EShopApp.Application.CQRS.Products.Command.Request;
using EShopApp.Application.CQRS.Products.Query.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShopAppWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductControlller : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> AddProduct(AddProductCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] GetAllProductQueryRequest request)
        {
            return Ok(await Sender.Send(request));
        }
    }
}
